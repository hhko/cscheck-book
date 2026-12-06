using System.Text.RegularExpressions;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Generation;
using CsCheckBook.Tools.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CsCheckBook.Tools.Content;

internal static partial class BookCommands
{
    public static int VerifyBook(Args a)
    {
        var s = Ssot.Load();
        List<ChapterDef> chapters = a.Get("chapter") is { } id ? [.. s.Chapters.Where(c => c.Id == id)] : [.. s.Chapters.Where(c => c.Status == "written")];
        return Verify(s, chapters, a.Has("appendix")).Report("verify-book", a.Has("quiet"));
    }

    public static Diagnostics Verify(Ssot s, List<ChapterDef> chapters, bool appendix)
    {
        var d = new Diagnostics();
        var authored = s.Curriculum.TemplateSections.Where(x => !x.StartsWith("gen:", StringComparison.Ordinal)).ToList();
        var files = chapters.Select(RenderCommand.ChapterFile).ToList();
        if (appendix) files.AddRange(["book/appendix/C-cheatsheet.md", "book/appendix/D-comparison.md", "book/README.md"]);
        foreach (var path in files)
        {
            var full = Repo.P(path);
            if (!File.Exists(full)) { d.Error(path, "파일이 없습니다"); continue; }
            var text = TextFile.Normalize(File.ReadAllText(full));
            if (text.Contains("TODO(작성)", StringComparison.Ordinal)) d.Error(path, "작성 자리표시자(TODO(작성))가 남아 있습니다");
            if (path.StartsWith("book/chapters/", StringComparison.Ordinal))
                foreach (var section in authored)
                {
                    var m = Regex.Match(text, "^## " + Regex.Escape(section) + "\\s*\n(?<body>.*?)(?=^## |<!-- GENERATED|\\z)", RegexOptions.Multiline | RegexOptions.Singleline);
                    if (!m.Success) d.Error(path, "필수 섹션이 없습니다: " + section);
                    else if (TermsCommand.StripMarkdownCode(m.Groups["body"].Value).Trim().Length < 200 && !m.Groups["body"].Value.Contains("GENERATED:snippet", StringComparison.Ordinal))
                        d.Error(path, $"섹션 '{section}'의 본문이 너무 짧습니다(200자 미만)");
                }
            foreach (Match link in Link().Matches(text))
            {
                var target = link.Groups[1].Value;
                if (target.StartsWith("http", StringComparison.Ordinal) || target.StartsWith('#')) continue;
                var resolved = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(full)!, target.Split('#')[0]));
                if (!File.Exists(resolved) && !Directory.Exists(resolved)) d.Error(path, "깨진 링크: " + target);
            }
        }
        return d;
    }

    [GeneratedRegex(@"\]\(([^)\s]+)\)")]
    private static partial Regex Link();

    public static int Rules(Args a) => RulesCheck().Report("rules", a.Has("quiet"));

    public static Diagnostics RulesCheck()
    {
        var d = new Diagnostics();
        var rules = RenderCommand.LoadBusinessRules();
        if (rules.Count == 0) { d.Warn("business-rules.md", "규칙이 아직 없습니다"); return d; }
        var byId = rules.ToDictionary(r => r.Id, StringComparer.Ordinal);
        foreach (var g in rules.GroupBy(r => r.Id).Where(g => g.Count() > 1)) d.Error("business-rules.md", "BR 중복: " + g.Key);
        var files = Inventory.Parse(Ssot.LoadLayout().Capstone.Dir);
        var tests = Inventory.Tests(files);
        foreach (var t in tests)
            foreach (var r in t.Prop("Rule"))
                if (!byId.ContainsKey(r)) d.Error(t.Fqn, "규칙서에 없는 BR: " + r);
        foreach (var file in files.Where(f => f.Path.Contains("/Specs/", StringComparison.Ordinal)))
            foreach (var inv in file.Tree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                var args = inv.ArgumentList.Arguments;
                if (args.Count < 2 || args[0].Expression is not LiteralExpressionSyntax id || !id.Token.ValueText.StartsWith("BR-", StringComparison.Ordinal)) continue;
                if (!byId.TryGetValue(id.Token.ValueText, out var rule)) { d.Error(file.Path, "규칙서에 없는 BR: " + id.Token.ValueText); continue; }
                if (args[1].Expression is LiteralExpressionSyntax quote && quote.IsKind(SyntaxKind.StringLiteralExpression) && quote.Token.ValueText != rule.Text)
                    d.Error(file.Path, $"{rule.Id} 인용문이 규칙서 문장과 다릅니다");
            }
        var status = Ssot.Load().Chapters.ToDictionary(c => c.Id, c => c.Status);
        foreach (var r in rules.Where(r => Ssot.Rank(status.GetValueOrDefault(r.Chapter, "planned")) >= 2))
            if (!tests.Any(t => t.Prop("Rule").Contains(r.Id))) d.Error(r.Id, "검증하는 테스트가 없습니다");
        return d;
    }
}
