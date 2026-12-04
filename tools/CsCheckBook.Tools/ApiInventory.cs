using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using PublicApiGenerator;

namespace CsCheckBook.Tools;

internal static class SnapshotCommand
{
    public static async Task<int> RunAsync(Args a)
    {
        var version = a.Get("version") ?? Repo.CsCheckVersion;
        var pkg = await NuGet.PackageDirAsync("CsCheck", version);
        var outDir = Repo.ApiDir(version);
        Directory.CreateDirectory(outDir);
        var tfms = Directory.GetDirectories(Path.Combine(pkg, "lib")).Select(d => Path.GetFileName(d)).Order(StringComparer.Ordinal).ToList();
        Dictionary<string, ApiMember> members = [with(StringComparer.Ordinal)];
        foreach (var tfm in tfms)
        {
            var dll = Path.Combine(pkg, "lib", tfm, "CsCheck.dll");
            if (!File.Exists(dll)) continue;
            if (tfm == Repo.PrimaryTfm)
                TextFile.Write(Path.Combine(outDir, "CsCheck." + tfm + ".api.txt"), PublicApi(dll));
            foreach (var m in RoslynApi.Members(dll))
            {
                if (members.TryGetValue(m.Id, out var existing)) existing.Tfms.Add(tfm);
                else { m.Tfms.Add(tfm); members[m.Id] = m; }
            }
        }
        var ordered = members.Values.OrderBy(m => m.Family, StringComparer.Ordinal).ThenBy(m => m.Id, StringComparer.Ordinal).ToList();
        var manifest = new ApiManifest
        {
            Package = "CsCheck",
            Version = version,
            Tfms = tfms,
            Members = ordered,
            Families = [.. ordered.GroupBy(m => m.Family).Select(g => new ApiFamily
            {
                Key = g.Key,
                Type = g.First().Type,
                Name = g.First().Name,
                Kind = g.First().Kind,
                Category = g.First().Category,
                Overloads = g.Count(),
                Obsolete = g.All(x => x.Obsolete is not null),
                ObsoleteError = g.All(x => x.Obsolete?.IsError == true),
                Extension = g.Any(x => x.Extension),
                Tfms = [.. g.SelectMany(x => x.Tfms).Distinct().Order(StringComparer.Ordinal)],
                Summary = g.Select(x => x.Summary).FirstOrDefault(s => !string.IsNullOrEmpty(s)),
            })],
        };
        TextFile.Write(Path.Combine(outDir, "manifest.json"), Json.Serialize(manifest));
        var types = manifest.Members.Select(m => m.Type).Distinct().Count();
        Console.WriteLine($"snapshot {version}: 타입 {types}개, 패밀리 {manifest.Families.Count}개, 멤버 {manifest.Members.Count}개 → {Repo.Rel(outDir)}");
        return 0;
    }

    static string PublicApi(string dll)
    {
        var alc = new AssemblyLoadContext("snapshot", isCollectible: true);
        try
        {
            var assembly = alc.LoadFromAssemblyPath(Path.GetFullPath(dll));
            return assembly.GeneratePublicApi();
        }
        finally
        {
            alc.Unload();
        }
    }
}

internal static class RoslynApi
{
    static readonly Lazy<List<MetadataReference>> Framework = new(() =>
    {
        var dir = RuntimeEnvironment.GetRuntimeDirectory();
        return [.. Directory.GetFiles(dir, "*.dll").Where(IsManaged).Select(p => (MetadataReference)MetadataReference.CreateFromFile(p))];
    });

    static bool IsManaged(string path)
    {
        try { AssemblyName.GetAssemblyName(path); return true; }
        catch (BadImageFormatException) { return false; }
    }

    static readonly SymbolDisplayFormat TypeFormat = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters);

    public static readonly SymbolDisplayFormat SignatureFormat = new(
        globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
        memberOptions: SymbolDisplayMemberOptions.IncludeParameters | SymbolDisplayMemberOptions.IncludeType | SymbolDisplayMemberOptions.IncludeContainingType | SymbolDisplayMemberOptions.IncludeRef,
        parameterOptions: SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeName | SymbolDisplayParameterOptions.IncludeDefaultValue | SymbolDisplayParameterOptions.IncludeParamsRefOut | SymbolDisplayParameterOptions.IncludeExtensionThis,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static IEnumerable<ApiMember> Members(string dll)
    {
        var xml = Path.ChangeExtension(dll, ".xml");
        Docs = LoadDocs(xml);
        var reference = MetadataReference.CreateFromFile(dll);
        var compilation = CSharpCompilation.Create("manifest", references: [.. Framework.Value, reference]);
        var assembly = (IAssemblySymbol)compilation.GetAssemblyOrModuleSymbol(reference)!;
        foreach (var type in AllTypes(assembly.GlobalNamespace))
        {
            if (!IsVisible(type)) continue;
            var extensionBlock = IsExtensionBlock(type);
            var owner = extensionBlock ? type.ContainingType! : type;
            var typeName = TypeName(owner);
            if (!extensionBlock)
                yield return new ApiMember
                {
                    Id = type.GetDocumentationCommentId() ?? typeName,
                    Family = "api:" + typeName,
                    Kind = "type",
                    Type = typeName,
                    Name = typeName,
                    Signature = type.ToDisplayString(SignatureFormat),
                    Static = type.IsStatic,
                    Obsolete = Obsolete(type),
                    Summary = Summary(type),
                    Category = Category(typeName),
                };
            var blockMemberNames = extensionBlock ? [] : ExtensionBlockMemberNames(type);
            foreach (var member in type.GetMembers())
            {
                if (member is INamedTypeSymbol || member.IsImplicitlyDeclared || !IsVisible(member)) continue;
                if (member is IMethodSymbol { MethodKind: MethodKind.PropertyGet or MethodKind.PropertySet or MethodKind.EventAdd or MethodKind.EventRemove or MethodKind.EventRaise }) continue;
                if (!extensionBlock && member is IMethodSymbol { IsStatic: true, MethodKind: MethodKind.Ordinary } impl && IsExtensionImplementation(impl, blockMemberNames)) continue;
                var name = MemberName(member);
                yield return new ApiMember
                {
                    Id = member.GetDocumentationCommentId() ?? (typeName + "." + name),
                    Family = "api:" + typeName + "." + name,
                    Kind = Kind(member),
                    Type = typeName,
                    Name = name,
                    Signature = member.ToDisplayString(SignatureFormat),
                    Static = member.IsStatic,
                    Extension = extensionBlock || member is IMethodSymbol { IsExtensionMethod: true },
                    Receiver = extensionBlock ? Receiver(type) : member is IMethodSymbol { IsExtensionMethod: true } em ? em.Parameters[0].Type.ToDisplayString(TypeFormat) : null,
                    Obsolete = Obsolete(member),
                    Summary = Summary(member),
                    Category = Category(typeName),
                };
            }
        }
    }

    static IEnumerable<INamedTypeSymbol> AllTypes(INamespaceSymbol ns)
    {
        foreach (var t in ns.GetTypeMembers())
            foreach (var x in WithNested(t)) yield return x;
        foreach (var n in ns.GetNamespaceMembers())
            foreach (var x in AllTypes(n)) yield return x;
    }

    static IEnumerable<INamedTypeSymbol> WithNested(INamedTypeSymbol t)
    {
        yield return t;
        foreach (var n in t.GetTypeMembers())
            foreach (var x in WithNested(n)) yield return x;
    }

    public static bool IsVisible(ISymbol s)
    {
        for (var x = s; x is not (null or INamespaceSymbol); x = x.ContainingSymbol)
            if (x.DeclaredAccessibility is not (Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal))
                return x is INamedTypeSymbol nt && IsExtensionBlock(nt) && !SymbolEqualityComparer.Default.Equals(x, s);
        return true;
    }

    /// <summary>C# 14 extension 블록: 이름으로 참조할 수 없는, 정적 클래스 안의 중첩 형식.</summary>
    public static bool IsExtensionBlock(INamedTypeSymbol t) =>
        !t.CanBeReferencedByName && t.ContainingType is { IsStatic: true } && t.GetMembers().Any(m => !m.IsImplicitlyDeclared && m is IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Ordinary });

    static HashSet<string> ExtensionBlockMemberNames(INamedTypeSymbol type)
    {
        HashSet<string> names = [with(StringComparer.Ordinal)];
        foreach (var block in type.GetTypeMembers().Where(IsExtensionBlock))
            foreach (var m in block.GetMembers())
            {
                if (m is IPropertySymbol p) { names.Add("get_" + p.Name); names.Add("set_" + p.Name); }
                else if (m is IMethodSymbol { MethodKind: MethodKind.Ordinary } mm) names.Add(mm.Name);
            }
        return names;
    }

    static bool IsExtensionImplementation(IMethodSymbol m, HashSet<string> blockMemberNames) =>
        blockMemberNames.Contains(m.Name) && !m.IsExtensionMethod;

    static string? Receiver(INamedTypeSymbol block)
    {
        var p = block.GetType().GetProperty("ExtensionParameter")?.GetValue(block) as IParameterSymbol;
        return p?.Type.ToDisplayString(TypeFormat);
    }

    public static string TypeName(INamedTypeSymbol t) => t.ToDisplayString(TypeFormat);

    public static string MemberName(ISymbol m) => m switch
    {
        IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor } => ".ctor",
        IPropertySymbol { IsIndexer: true } => "this[]",
        _ => m.Name,
    };

    static string Kind(ISymbol m) => m switch
    {
        IMethodSymbol { MethodKind: MethodKind.Constructor } => "constructor",
        IMethodSymbol { MethodKind: MethodKind.UserDefinedOperator or MethodKind.Conversion } => "operator",
        IMethodSymbol => "method",
        IPropertySymbol { IsIndexer: true } => "indexer",
        IPropertySymbol => "property",
        IFieldSymbol => "field",
        IEventSymbol => "event",
        _ => m.Kind.ToString().ToLowerInvariant(),
    };

    static ObsoleteInfo? Obsolete(ISymbol s)
    {
        var attr = s.GetAttributes().FirstOrDefault(a => a.AttributeClass?.Name == "ObsoleteAttribute");
        if (attr is null) return null;
        var args = attr.ConstructorArguments;
        return new ObsoleteInfo
        {
            Message = args.Length > 0 ? args[0].Value as string : null,
            IsError = args.Length > 1 && args[1].Value is true,
        };
    }

    static Dictionary<string, string> Docs = [with(StringComparer.Ordinal)];

    /// <summary>패키지의 XML 문서 파일에서 문서 ID → summary 텍스트 사전을 만든다.</summary>
    static Dictionary<string, string> LoadDocs(string xmlPath)
    {
        Dictionary<string, string> docs = [with(StringComparer.Ordinal)];
        if (!File.Exists(xmlPath)) return docs;
        foreach (var member in XDocument.Load(xmlPath).Descendants("member"))
        {
            var name = member.Attribute("name")?.Value;
            var summary = member.Element("summary");
            if (name is null || summary is null) continue;
            var text = string.Concat(summary.Nodes().Select(n => n is XElement e ? (e.Attribute("cref")?.Value.Split(':').Last() ?? e.Value) : n.ToString()));
            docs[name] = Regex.Replace(text, @"\s+", " ").Trim();
        }
        return docs;
    }

    static string? Summary(ISymbol s)
    {
        var id = s.GetDocumentationCommentId();
        return id is not null && Docs.TryGetValue(id, out var text) && text.Length > 0 ? text : null;
    }

    public static string Category(string typeName)
    {
        var t = typeName.Split('<', '.')[0];
        return t switch
        {
            "Check" when typeName.Contains('.', StringComparison.Ordinal) => "check",
            "Check" => "check",
            "Causal" => "causal",
            "PCG" or "Size" or "SeedString" => "engine",
            "Hash" or "HashStream" => "regression",
            "ISampleLogger" or "Tyche" or "Logging" or "LogExtensions" => "logging",
            "IInvoke" or "IRegression" or "MedianEstimate" or "Timer" => "performance",
            _ when t.StartsWith("Spec", StringComparison.Ordinal) || t is "Trace" or "Transition" or "FaultOutcome" or "SpecViolation" => "spec",
            _ when t.StartsWith("Equality", StringComparison.Ordinal) => "equality",
            _ when t.StartsWith("Gen", StringComparison.Ordinal) => "generators",
            _ => "misc",
        };
    }
}

internal static class ReleaseNotesCommand
{
    public static async Task<int> RunAsync(Args a)
    {
        var version = a.Get("version") ?? Repo.CsCheckVersion;
        var versions = await NuGet.VersionsAsync("CsCheck");
        var published = await NuGet.PublishedAsync("CsCheck");
        using var gate = new SemaphoreSlim(8);
        var fetched = await Task.WhenAll(versions.Select(async v =>
        {
            await gate.WaitAsync();
            try { return (Version: v, Nuspec: await NuGet.NuspecAsync("CsCheck", v)); }
            finally { gate.Release(); }
        }));
        List<ReleaseVersion> list = [];
        foreach (var (v, nuspec) in fetched)
        {
            var notes = XDocument.Parse(nuspec).Descendants().FirstOrDefault(e => e.Name.LocalName == "releaseNotes")?.Value ?? "";
            var items = notes.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n')
                .Select(l => l.Trim().TrimStart('-', '*', '•').Trim())
                .Where(l => l.Length > 0)
                .Select((text, i) => new ReleaseItem { Id = "rel:" + v + "#" + (i + 1), Text = text })
                .ToList();
            list.Add(new ReleaseVersion { Version = v, Published = published.GetValueOrDefault(v), Items = items });
        }
        list.Sort((x, y) => Versions.Compare(x.Version, y.Version));
        var file = new ReleaseNotesFile { Package = "CsCheck", Source = "NuGet nuspec <releaseNotes>", Versions = list };
        var path = Path.Combine(Repo.ApiDir(version), "release-notes.json");
        TextFile.Write(path, Json.Serialize(file));
        Console.WriteLine($"release-notes: 버전 {list.Count}개, 항목 {list.Sum(v => v.Items.Count)}개 → {Repo.Rel(path)}");
        return 0;
    }
}

internal static partial class ReleaseMapCommand
{
    public static int Run(Args a)
    {
        if (a.Sub() != "suggest") throw new ToolException("사용법: release-map suggest");
        var dir = Repo.ApiDir();
        var notes = Json.Load<ReleaseNotesFile>(Path.Combine(dir, "release-notes.json"));
        var manifest = Json.Load<ApiManifest>(Path.Combine(dir, "manifest.json"));
        var byName = manifest.Families
            .Where(f => f.Name.Length >= 3 && f.Kind != "constructor")
            .SelectMany(f => new[] { (Token: f.Name.Split('<')[0], f.Key), (Token: f.Type.Split('<', '.')[0], f.Key) })
            .GroupBy(x => x.Token, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Key).Distinct().ToList(), StringComparer.Ordinal);
        List<ReleaseSuggestion> suggestions = [];
        foreach (var item in notes.Versions.SelectMany(v => v.Items))
        {
            var families = Identifier().Matches(item.Text).Select(m => m.Value)
                .Where(byName.ContainsKey)
                .SelectMany(t => byName[t].Where(k => k.EndsWith("." + t, StringComparison.Ordinal) || k == "api:" + t || k.StartsWith("api:" + t + "<", StringComparison.Ordinal)))
                .Distinct().Order(StringComparer.Ordinal).ToList();
            suggestions.Add(new ReleaseSuggestion { Id = item.Id, Text = item.Text, Families = families });
        }
        var path = Path.Combine(dir, "release-map.suggest.json");
        TextFile.Write(path, Json.Serialize(suggestions));
        Console.WriteLine($"release-map suggest: 항목 {suggestions.Count}개 중 {suggestions.Count(s => s.Families.Count > 0)}개에 API 후보 → {Repo.Rel(path)}");
        return 0;
    }

    [GeneratedRegex(@"[A-Za-z_][A-Za-z0-9_]*")]
    private static partial Regex Identifier();
}

internal static class DiffCommand
{
    public static int Run(Args a)
    {
        var from = a.Get("from") ?? throw new ToolException("--from 버전이 필요합니다");
        var to = a.Get("to") ?? Repo.CsCheckVersion;
        var oldM = Json.Load<ApiManifest>(System.IO.Path.Combine(Repo.ApiDir(from), "manifest.json"));
        var newM = Json.Load<ApiManifest>(System.IO.Path.Combine(Repo.ApiDir(to), "manifest.json"));
        var oldMembers = oldM.Members.ToDictionary(m => m.Id, StringComparer.Ordinal);
        var newMembers = newM.Members.ToDictionary(m => m.Id, StringComparer.Ordinal);
        var sb = new System.Text.StringBuilder($"# CsCheck 공개 API 변경: {from} → {to}\n\n");
        void Section(string title, IEnumerable<string> lines)
        {
            var list = lines.ToList();
            sb.Append($"## {title} ({list.Count})\n\n");
            foreach (var l in list) sb.Append("- ").Append(l).Append('\n');
            sb.Append('\n');
        }
        Section("추가된 패밀리", newM.Families.Where(f => oldM.Families.All(o => o.Key != f.Key)).Select(f => "`" + f.Key + "`"));
        Section("제거된 패밀리", oldM.Families.Where(f => newM.Families.All(n => n.Key != f.Key)).Select(f => "`" + f.Key + "`"));
        Section("추가된 멤버", newMembers.Keys.Except(oldMembers.Keys).Order(StringComparer.Ordinal).Select(k => "`" + newMembers[k].Signature + "`"));
        Section("제거된 멤버", oldMembers.Keys.Except(newMembers.Keys).Order(StringComparer.Ordinal).Select(k => "`" + oldMembers[k].Signature + "`"));
        Section("Obsolete가 바뀐 멤버", newMembers.Keys.Intersect(oldMembers.Keys)
            .Where(k => (oldMembers[k].Obsolete is null) != (newMembers[k].Obsolete is null) || oldMembers[k].Obsolete?.IsError != newMembers[k].Obsolete?.IsError)
            .Select(k => "`" + newMembers[k].Signature + "`"));
        var path = Repo.P("api", "diff-" + from + "-" + to + ".md");
        TextFile.Write(path, sb.ToString());
        Console.WriteLine("diff → " + Repo.Rel(path));
        return 0;
    }
}
