using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CsCheckBook.Tools.Api;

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
