using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CsCheckBook.Tools.Api;

internal sealed class UsageFile
{
    public string Version { get; set; } = "";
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
        var usage = File.Exists(path) && only is not null ? Json.Load<UsageFile>(path) : new UsageFile();
        usage.Version = Repo.CsCheckVersion;
        var inputs = CompileInputs(s, config, only).ToList();
        if (only is not null) usage.Chapters.Remove(only);
        if (only is not null && inputs.Count == 0) throw new ToolException($"{only}의 컴파일 입력이 없습니다. 먼저 .\\scripts\\build.ps1 -Chapter {only} 를 실행하세요");
        foreach (var input in inputs)
        {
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

    public sealed record Input(string Project, string DefaultChapter, string Assembly, string LangVersion, string[] Defines, List<string> Files, List<string> References);

    public static IEnumerable<Input> CompileInputs(Ssot s, string config, string? chapter)
    {
        List<(string Dir, string Chapter)> dirs = [];
        foreach (var c in s.Chapters.Where(c => !c.IsCapstone && (chapter is null || c.Id == chapter))) dirs.Add((c.Project, c.Id));
        if (chapter is null || s.Chapter(chapter)?.IsCapstone == true)
            foreach (var p in new[] { "OrderFlow.Testing", "OrderFlow.Tests", "OrderFlow.Learning" }) dirs.Add(("capstone/OrderFlow/tests/" + p, "C30"));
        foreach (var (dir, ch) in dirs)
        {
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
