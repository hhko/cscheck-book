using System.Text;
using CsCheckBook.Tools.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CsCheckBook.Tools.Model;

/// <summary>테스트 목록(구문 분석만): FQN, 태그, Explicit/Skip, 본문 해시. 턴 게이트에서 빠르게 돈다.</summary>
internal sealed class TestEntry
{
    public string Fqn { get; set; } = "";
    public string File { get; set; } = "";
    public int Line { get; set; }
    public string Project { get; set; } = "";
    public string Chapter { get; set; } = "";
    public Dictionary<string, List<string>> Properties { get; set; } = [];
    public List<string> Categories { get; set; } = [];
    public bool Explicit { get; set; }
    public bool Skip { get; set; }
    public string BodySha256 { get; set; } = "";

    public string Namespace => Fqn[..Fqn.LastIndexOf('.', Fqn.LastIndexOf('.') - 1)];
    public string Kind
    {
        get
        {
            var ns = Namespace;
            var last = ns[(ns.LastIndexOf('.') + 1)..];
            return last;
        }
    }
    public IEnumerable<string> Prop(string key) => Properties.TryGetValue(key, out var v) ? v : [];
}

internal sealed class CodeFile
{
    public string Path { get; set; } = "";
    public string Project { get; set; } = "";
    public string Chapter { get; set; } = "";
    public SyntaxTree Tree { get; set; } = null!;
}

internal static class Inventory
{

    /// <summary>테스트 코드가 있는 곳: lab 루트와 실무 예제 폴더(layout.yaml)입니다.</summary>
    static string[] Roots()
    {
        var layout = Ssot.LoadLayout();
        return [layout.Lab.Root, layout.Capstone.Dir];
    }

    public static IEnumerable<string> SourceFiles(string? under = null)
    {
        foreach (var root in under is null ? Roots() : [under])
        {
            var dir = Repo.P(root);
            if (!Directory.Exists(dir)) continue;
            foreach (var f in Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories))
            {
                var rel = Repo.Rel(f);
                if (rel.Contains("/bin/", StringComparison.Ordinal) || rel.Contains("/obj/", StringComparison.Ordinal)) continue;
                yield return f;
            }
        }
    }

    /// <summary>파일이 속한 프로젝트(가장 가까운 csproj 폴더)와 장 ID.</summary>
    public static (string Project, string Chapter) Owner(string file)
    {
        for (var d = new DirectoryInfo(System.IO.Path.GetDirectoryName(file)!); d is not null && d.FullName.Length >= Repo.Root.Length; d = d.Parent)
        {
            var csproj = d.GetFiles("*.csproj").FirstOrDefault();
            if (csproj is null) continue;
            var text = File.ReadAllText(csproj.FullName);
            var m = System.Text.RegularExpressions.Regex.Match(text, "<ChapterId>([^<]+)</ChapterId>");
            return (Repo.Rel(csproj.FullName), m.Success ? m.Groups[1].Value : "");
        }
        return ("", "");
    }

    public static List<CodeFile> Parse(string? under = null)
    {
        Dictionary<string, (string, string)> owners = [with(StringComparer.OrdinalIgnoreCase)];
        List<CodeFile> list = [];
        foreach (var f in SourceFiles(under))
        {
            var dir = System.IO.Path.GetDirectoryName(f)!;
            if (!owners.TryGetValue(dir, out var owner)) owners[dir] = owner = Owner(f);
            list.Add(new CodeFile
            {
                Path = Repo.Rel(f),
                Project = owner.Item1,
                Chapter = owner.Item2,
                Tree = CSharpSyntaxTree.ParseText(File.ReadAllText(f), new CSharpParseOptions(LanguageVersion.CSharp15), path: f),
            });
        }
        return list;
    }

    public static List<TestEntry> Tests(IEnumerable<CodeFile> files)
    {
        List<TestEntry> tests = [];
        foreach (var file in files)
        {
            var root = file.Tree.GetRoot();
            foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
            {
                var attrs = Attributes(method.AttributeLists);
                if (!attrs.Any(a => a.Name is "Test")) continue;
                var type = method.Parent as TypeDeclarationSyntax;
                List<string> typeNames = [];
                for (SyntaxNode? n = type; n is TypeDeclarationSyntax t; n = n.Parent) typeNames.Insert(0, t.Identifier.ValueText);
                var ns = method.Ancestors().OfType<BaseNamespaceDeclarationSyntax>().Select(n => n.Name.ToString()).Reverse().ToList();
                var classAttrs = method.Ancestors().OfType<TypeDeclarationSyntax>().SelectMany(t => Attributes(t.AttributeLists)).ToList();
                var all = classAttrs.Concat(attrs).ToList();
                var entry = new TestEntry
                {
                    Fqn = string.Join('.', ns.Concat(typeNames).Append(method.Identifier.ValueText)),
                    File = file.Path,
                    Line = method.GetLocation().GetLineSpan().StartLinePosition.Line + 1,
                    Project = file.Project,
                    Chapter = file.Chapter,
                    Explicit = all.Any(a => a.Name == "Explicit"),
                    Skip = all.Any(a => a.Name == "Skip"),
                    BodySha256 = Hashing.Sha256(Normalize(method)),
                };
                foreach (var a in all)
                {
                    if (a.Name == "Property" && a.Args.Count >= 2)
                    {
                        if (!entry.Properties.TryGetValue(a.Args[0], out var values)) entry.Properties[a.Args[0]] = values = [];
                        values.Add(a.Args[1]);
                    }
                    else if (a.Name == "Category" && a.Args.Count >= 1) entry.Categories.Add(a.Args[0]);
                }
                if (entry.Chapter.Length == 0) entry.Chapter = entry.Prop("Chapter").FirstOrDefault() ?? "";
                tests.Add(entry);
            }
        }
        return [.. tests.OrderBy(t => t.Fqn, StringComparer.Ordinal)];
    }

    static string Normalize(MethodDeclarationSyntax m)
    {
        var sb = new StringBuilder();
        foreach (var token in m.DescendantTokens()) sb.Append(token.Text).Append(' ');
        return sb.ToString();
    }

    public sealed record Attr(string Name, List<string> Args);

    public static IEnumerable<Attr> Attributes(SyntaxList<AttributeListSyntax> lists)
    {
        foreach (var list in lists)
            foreach (var a in list.Attributes)
            {
                var name = a.Name.ToString();
                var dot = name.LastIndexOf('.');
                if (dot >= 0) name = name[(dot + 1)..];
                if (name.EndsWith("Attribute", StringComparison.Ordinal)) name = name[..^9];
                var args = a.ArgumentList?.Arguments.Select(x => x.Expression switch
                {
                    LiteralExpressionSyntax l => l.Token.ValueText,
                    _ => x.Expression.ToString(),
                }).ToList() ?? [];
                yield return new Attr(name, args);
            }
    }

    /// <summary>// &lt;snippet id="x"&gt; … // &lt;/snippet&gt; 영역.</summary>
    public static Dictionary<string, (string File, int Line, string Code)> Snippets(IEnumerable<CodeFile> files)
    {
        Dictionary<string, (string, int, string)> result = [with(StringComparer.Ordinal)];
        foreach (var file in files)
        {
            var lines = file.Tree.GetText().Lines.Select(l => l.ToString()).ToList();
            for (var i = 0; i < lines.Count; i++)
            {
                var m = System.Text.RegularExpressions.Regex.Match(lines[i], "//\\s*<snippet id=\"([^\"]+)\">");
                if (!m.Success) continue;
                var end = lines.FindIndex(i + 1, l => l.Contains("// </snippet>", StringComparison.Ordinal));
                if (end < 0) continue;
                var body = lines.Skip(i + 1).Take(end - i - 1).ToList();
                var indent = body.Where(l => l.Trim().Length > 0).Select(l => l.Length - l.TrimStart().Length).DefaultIfEmpty(0).Min();
                result[m.Groups[1].Value] = (file.Path, i + 2, string.Join('\n', body.Select(l => l.Length >= indent ? l[indent..] : l.TrimStart())));
            }
        }
        return result;
    }
}
