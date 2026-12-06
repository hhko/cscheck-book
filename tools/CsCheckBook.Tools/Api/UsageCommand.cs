using System.Text;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CsCheckBook.Tools.Api;

internal sealed class UsageFile
{
    public string Version { get; set; } = "";
    /// <summary>프로젝트 폴더별로 usage가 분석한 원본(.cs)의 해시입니다. usage --verify가 지금 코드와 대조합니다(D-044).</summary>
    public SortedDictionary<string, string> Sources { get; set; } = [with(StringComparer.Ordinal)];
    public SortedDictionary<string, ChapterUsage> Chapters { get; set; } = [with(StringComparer.Ordinal)];
}

internal sealed class ChapterUsage
{
    public List<string> Projects { get; set; } = [];
    public SortedDictionary<string, int> Families { get; set; } = [with(StringComparer.Ordinal)];
}

/// <summary>빌드가 남긴 obj/.../cscheckbook.compile.txt로 Roslyn Compilation을 만들어 CsCheck 공개 API 사용을 장별로 모은다.</summary>
internal static class UsageCommand
{
    static readonly string[] ExcludedFolders = ["/Exercises/", "/Sut/", "/Common/", "/Generated/"];

    public static int Run(Args a)
    {
        var s = Ssot.Load();
        var config = a.Get("config") ?? "Release";
        var only = a.Get("chapter");
        var path = System.IO.Path.Combine(Repo.ApiDir(), "usage.json");
        if (a.Has("verify")) return Verify(s).Report("usage --verify", a.Has("quiet"));
        var usage = File.Exists(path) && only is not null ? Ordinal(Json.Load<UsageFile>(path)) : new UsageFile();
        usage.Version = Repo.CsCheckVersion;
        var inputs = CompileInputs(s, config, only).ToList();
        if (only is not null) usage.Chapters.Remove(only);
        if (only is not null && inputs.Count == 0) throw new ToolException($"{only}의 컴파일 입력이 없습니다. 먼저 dotnet tasks.cs -- build --chapter {only} 를 실행하세요");
        // 실무 예제 프로젝트는 여러 장(C30~C34)이 나눠 쓰므로, 장 하나만 모을 때는 그 프로젝트의 해시를 갱신하지 않습니다. 전체 usage가 갱신합니다.
        var partial = only is not null && s.Chapter(only)?.IsCapstone == true;
        foreach (var input in inputs)
        {
            var tree = AnalyzedSources(input.Project).ToList();
            var compiled = input.Files.Select(f => Repo.Rel(Path.GetFullPath(f))).ToHashSet(StringComparer.Ordinal);
            var missing = tree.Where(f => !compiled.Contains(f)).ToList();
            if (missing.Count > 0)
                throw new ToolException($"{input.Project}의 빌드가 소스보다 오래되었습니다(빌드에 없는 파일: {string.Join(", ", missing.Take(3))}). 먼저 dotnet tasks.cs -- build 를 실행하세요");
            if (!partial) usage.Sources[input.Project] = SourceHash(tree);
            foreach (var (chapter, family) in Analyze(input))
            {
                if (only is not null && chapter != only) continue;
                if (!usage.Chapters.TryGetValue(chapter, out var cu)) usage.Chapters[chapter] = cu = new ChapterUsage();
                if (!cu.Projects.Contains(input.Project)) cu.Projects.Add(input.Project);
                cu.Families[family] = cu.Families.GetValueOrDefault(family) + 1;
            }
        }
        TextFile.Write(path, Json.Serialize(usage));
        Console.WriteLine($"usage: 프로젝트 {inputs.Count}개, 장 {usage.Chapters.Count}개, 사용 패밀리 {usage.Chapters.Values.SelectMany(c => c.Families.Keys).Distinct().Count()}개 → {Repo.Rel(path)}");
        return 0;
    }

    /// <summary>
    /// JSON에서 읽은 사전은 기본 비교자(문화권 순서)로 만들어집니다. 그대로 다시 쓰면 장 하나만 모아도 파일 전체의 키 순서가 바뀌므로 Ordinal로 옮겨 담습니다.
    /// </summary>
    internal static UsageFile Ordinal(UsageFile u)
    {
        var o = new UsageFile { Version = u.Version };
        foreach (var (k, v) in u.Sources) o.Sources[k] = v;
        foreach (var (id, cu) in u.Chapters)
        {
            var c = new ChapterUsage { Projects = cu.Projects };
            foreach (var (f, n) in cu.Families) c.Families[f] = n;
            o.Chapters[id] = c;
        }
        return o;
    }

    /// <summary>usage가 분석하는 파일인지: bin, obj와 분석 제외 폴더(Exercises, Sut, Common, Generated) 밖의 .cs입니다.</summary>
    internal static bool IsAnalyzed(string rel) =>
        !ExcludedFolders.Any(x => rel.Contains(x, StringComparison.Ordinal))
        && !rel.Contains("/bin/", StringComparison.Ordinal) && !rel.Contains("/obj/", StringComparison.Ordinal);

    /// <summary>프로젝트 폴더 아래에서 usage가 분석하는 원본 파일(저장소 기준 상대 경로)입니다.</summary>
    internal static IEnumerable<string> AnalyzedSources(string dir) =>
        Inventory.SourceFiles(dir).Select(Repo.Rel).Where(IsAnalyzed).Order(StringComparer.Ordinal);

    /// <summary>경로와 내용(줄 끝 LF)을 경로 순서로 이어 붙인 해시입니다. 체크아웃의 줄 끝 설정과 관계없이 같습니다.</summary>
    internal static string SourceHash(IEnumerable<string> relFiles)
    {
        var sb = new StringBuilder();
        foreach (var rel in relFiles.Order(StringComparer.Ordinal))
            sb.Append(rel).Append('\n').Append(TextFile.Normalize(File.ReadAllText(Repo.P(rel)))).Append('\n');
        return Hashing.Sha256(sb.ToString())[..16];
    }

    /// <summary>usage가 읽는 프로젝트 폴더와 그 폴더가 담는 장입니다. lab은 장 하나, 실무 예제 테스트 프로젝트는 실무 예제 장 전부입니다.</summary>
    internal static List<(string Dir, string Chapters)> InputDirs(Ssot s, string? chapter = null)
    {
        List<(string Dir, string Chapters)> dirs = [];
        foreach (var c in s.Chapters.Where(c => !c.IsCapstone && (chapter is null || c.Id == chapter))) dirs.Add((c.Project, c.Id));
        if (chapter is null || s.Chapter(chapter)?.IsCapstone == true)
        {
            var ids = s.Chapters.Where(c => c.IsCapstone).Select(c => c.Id).ToList();
            var label = ids.Count == 0 ? "" : ids.Count == 1 ? ids[0] : $"{ids[0]}~{ids[^1]}";
            foreach (var p in s.Layout.Capstone.TestProjects) dirs.Add((LayoutFile.Dir(p), label));
        }
        return dirs;
    }

    /// <summary>usage.json이 지금 코드에서 모은 것인지 봅니다. 저장소 파일을 읽어 <see cref="Freshness"/>에 넘깁니다.</summary>
    internal static Diagnostics Verify(Ssot s)
    {
        var path = System.IO.Path.Combine(Repo.ApiDir(), "usage.json");
        if (!File.Exists(path))
        {
            var d = new Diagnostics();
            d.Error(Repo.Rel(path), "usage.json이 없습니다. " + Fix);
            return d;
        }
        return Freshness(Json.Load<UsageFile>(path), Repo.CsCheckVersion, InputDirs(s),
            dir => Directory.Exists(Repo.P(dir)) ? SourceHash(AnalyzedSources(dir)) : null);
    }

    /// <summary>usage --refresh가 다시 모을 곳입니다. 해시가 다르거나 없는 프로젝트 폴더와, 버전 차이나 남은 기록 때문에 전체를 다시 모아야 하는지입니다.</summary>
    internal static (List<(string Dir, string Chapters)> Stale, bool Full) Stale(Ssot s)
    {
        var path = System.IO.Path.Combine(Repo.ApiDir(), "usage.json");
        var dirs = InputDirs(s);
        if (!File.Exists(path)) return (dirs, true);
        var usage = Json.Load<UsageFile>(path);
        List<(string Dir, string Chapters)> stale = [];
        foreach (var (dir, chapters) in dirs)
            if (Directory.Exists(Repo.P(dir)) && (!usage.Sources.TryGetValue(dir, out var recorded) || recorded != SourceHash(AnalyzedSources(dir))))
                stale.Add((dir, chapters));
        var full = usage.Version != Repo.CsCheckVersion || usage.Sources.Keys.Any(k => !dirs.Any(x => x.Dir == k));
        return (stale, full);
    }

    /// <summary>
    /// 신선도 판정입니다. 있는 프로젝트 폴더마다 기록된 해시가 지금 원본의 해시와 같아야 하고, 없는 폴더의 기록은 남아 있으면 안 됩니다.
    /// CsCheck 버전도 같아야 합니다. hashOf는 폴더가 없으면 null을 돌려줍니다. 파일과 떼어 테스트합니다.
    /// </summary>
    /// <summary>신선도 검사가 실패하면 안내하는 명령입니다. 바뀐 프로젝트만 빌드하고 usage, coverage를 다시 모읍니다.</summary>
    internal const string Fix = "dotnet tasks.cs -- usage --refresh 를 실행하세요(바뀐 프로젝트만 빌드하고 usage, coverage를 다시 모읍니다)";

    internal static Diagnostics Freshness(UsageFile usage, string version, IReadOnlyList<(string Dir, string Chapters)> dirs, Func<string, string?> hashOf)
    {
        var d = new Diagnostics();
        const string file = "api/<버전>/usage.json";
        if (usage.Version != version) d.Error(file, $"usage.json의 CsCheck 버전({usage.Version})이 지금 버전({version})과 다릅니다. {Fix}");
        HashSet<string> known = [with(StringComparer.Ordinal)];
        foreach (var (dir, chapters) in dirs)
        {
            known.Add(dir);
            var now = hashOf(dir);
            if (now is null) continue;
            if (!usage.Sources.TryGetValue(dir, out var recorded))
                d.Error(file, $"{dir}({chapters})의 원본 해시가 없습니다. {Fix}");
            else if (recorded != now)
                d.Error(file, $"{dir}({chapters})의 코드가 usage를 모은 뒤 바뀌었습니다(기록 {recorded}, 지금 {now}). {Fix}");
        }
        foreach (var dir in usage.Sources.Keys.Where(k => !known.Contains(k)))
            d.Error(file, $"{dir}는 usage를 모으는 프로젝트가 아닌데 기록이 남아 있습니다. {Fix}");
        return d;
    }

    public sealed record Input(string Project, string DefaultChapter, string Assembly, string LangVersion, string[] Defines, List<string> Files, List<string> References);

    public static IEnumerable<Input> CompileInputs(Ssot s, string config, string? chapter)
    {
        foreach (var (dir, chapters) in InputDirs(s, chapter))
        {
            // 실무 예제 코드는 태그([Property("Chapter", …)])로 장을 정하고, 태그가 없으면 첫 장으로 셉니다.
            var ch = chapters.Split('~')[0];
            var obj = Repo.P(dir, "obj", config);
            if (!Directory.Exists(obj)) continue;
            var file = Directory.EnumerateFiles(obj, "cscheckbook.compile.txt", SearchOption.AllDirectories).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
            if (file is null) continue;
            var lines = File.ReadAllLines(file);
            string Get(string k) => lines.FirstOrDefault(l => l.StartsWith(k + "|", StringComparison.Ordinal))?[2..] ?? "";
            yield return new Input(dir, ch, Get("A"), Get("L"), Get("D").Split(',', StringSplitOptions.RemoveEmptyEntries),
                [.. lines.Where(l => l.StartsWith("C|", StringComparison.Ordinal)).Select(l => l[2..])],
                [.. lines.Where(l => l.StartsWith("R|", StringComparison.Ordinal)).Select(l => l[2..])]);
        }
    }

    public static IEnumerable<(string Chapter, string Family)> Analyze(Input input)
    {
        var parse = new CSharpParseOptions(LanguageVersion.CSharp15, preprocessorSymbols: input.Defines);
        var trees = input.Files.Where(File.Exists).Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), parse, path: f)).ToList();
        var refs = input.References.Where(File.Exists).Select(r => MetadataReference.CreateFromFile(r)).ToList();
        var compilation = CSharpCompilation.Create(input.Assembly, trees, refs, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
        foreach (var tree in trees)
        {
            var rel = Repo.Rel(tree.FilePath);
            if (ExcludedFolders.Any(x => rel.Contains(x, StringComparison.Ordinal))) continue;
            var model = compilation.GetSemanticModel(tree);
            foreach (var node in tree.GetRoot().DescendantNodes())
            {
                foreach (var symbol in Symbols(model, node))
                {
                    var family = FamilyOf(symbol);
                    if (family is null) continue;
                    yield return (ChapterOf(node, input.DefaultChapter), family);
                }
            }
        }
    }

    static IEnumerable<ISymbol> Symbols(SemanticModel model, SyntaxNode node)
    {
        switch (node)
        {
            case IdentifierNameSyntax or GenericNameSyntax or ElementAccessExpressionSyntax or BaseObjectCreationExpressionSyntax or BinaryExpressionSyntax or AssignmentExpressionSyntax or PrefixUnaryExpressionSyntax or SelectOrGroupClauseSyntax:
                var info = model.GetSymbolInfo(node);
                if (info.Symbol is not null) yield return info.Symbol;
                else if (info.CandidateSymbols.Length > 0) yield return info.CandidateSymbols[0];
                break;
            case QueryClauseSyntax clause:
                var q = model.GetQueryClauseInfo(clause);
                if (q.OperationInfo.Symbol is not null) yield return q.OperationInfo.Symbol;
                if (q.CastInfo.Symbol is not null) yield return q.CastInfo.Symbol;
                break;
        }
        if (node is ExpressionSyntax expr and not (IdentifierNameSyntax or GenericNameSyntax))
        {
            var conversion = model.GetConversion(expr);
            if (conversion.IsUserDefined && conversion.MethodSymbol is not null) yield return conversion.MethodSymbol;
        }
    }

    public static string? FamilyOf(ISymbol symbol)
    {
        if (symbol is IMethodSymbol m)
        {
            if (m.ReducedFrom is not null) symbol = m.ReducedFrom;
            if (m.MethodKind is MethodKind.PropertyGet or MethodKind.PropertySet && m.AssociatedSymbol is not null) symbol = m.AssociatedSymbol;
        }
        symbol = symbol.OriginalDefinition;
        if (symbol.ContainingAssembly?.Name != "CsCheck") return null;
        if (symbol is INamedTypeSymbol t)
            return RoslynApi.IsExtensionBlock(t) ? null : "api:" + RoslynApi.TypeName(t.OriginalDefinition);
        var containing = symbol.ContainingType;
        if (containing is null) return null;
        var owner = RoslynApi.IsExtensionBlock(containing) ? containing.ContainingType! : containing;
        return "api:" + RoslynApi.TypeName(owner.OriginalDefinition) + "." + RoslynApi.MemberName(symbol);
    }

    static string ChapterOf(SyntaxNode node, string fallback)
    {
        foreach (var type in node.Ancestors().OfType<TypeDeclarationSyntax>())
            foreach (var attr in Inventory.Attributes(type.AttributeLists))
                if (attr.Name == "Property" && attr.Args.Count >= 2 && attr.Args[0] == "Chapter") return attr.Args[1];
        return fallback;
    }
}
