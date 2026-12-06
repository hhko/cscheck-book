using System.Text.RegularExpressions;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Content;

/// <summary>용어 린트: 금지 이형, 미등록 [[t:id]], [[src:id]] 참조, (strict) 도입 장 첫 등장 형식.</summary>
internal static partial class TermsCommand
{
    public static int Run(Args a)
    {
        var s = Ssot.Load();
        IEnumerable<string>? only = null;
        if (a.Has("changed"))
        {
            var changed = Git.ChangedFiles();
            only = changed ?? null;
        }
        var chapters = a.Get("chapter") is { } c ? new[] { c } : a.Get("part") is { } p ? s.Chapters.Where(x => x.Part == p).Select(x => x.Id).ToArray() : null;
        return Lint(s, only, chapters, a.Has("strict")).Report("terms");
    }

    public static IEnumerable<string> Files(Ssot s)
    {
        foreach (var f in Directory.EnumerateFiles(Repo.P("book"), "*.md", SearchOption.AllDirectories))
            // PLAN.md는 계획 원문, 부록 E는 glossary.yaml에서 생성한 용어집이라 금지 표기 목록을 그대로 담습니다.
            if (!f.EndsWith("PLAN.md", StringComparison.Ordinal) && !Path.GetFileName(f).StartsWith("E-glossary", StringComparison.Ordinal)) yield return Repo.Rel(f);
        foreach (var f in Inventory.SourceFiles()) yield return Repo.Rel(f);
        foreach (var f in Directory.EnumerateFiles(Repo.P("ssot", "templates"), "*.cs", SearchOption.AllDirectories)) yield return Repo.Rel(f);
        if (File.Exists(Repo.P("capstone", "OrderFlow", "docs", "business-rules.md"))) yield return "capstone/OrderFlow/docs/business-rules.md";
    }

    public static Diagnostics Lint(Ssot s, IEnumerable<string>? only, string[]? chapters, bool strict)
    {
        var d = new Diagnostics();
        var terms = s.Glossary.Terms.ToDictionary(t => t.Id, StringComparer.Ordinal);
        var sources = s.Sources.Sources.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        var forbidden = s.Glossary.Terms.SelectMany(t => t.Forbidden.Select(f => (Form: f, Term: t))).ToList();
        var onlySet = only?.Select(x => x.Replace('\\', '/')).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var files = Files(s).Where(f => onlySet is null || onlySet.Contains(f)).ToList();
        if (chapters is not null)
            files = [.. files.Where(f => chapters.Any(c => f.Contains("/" + c + "-", StringComparison.Ordinal)))];
        foreach (var file in files)
        {
            var full = Repo.P(file);
            if (!File.Exists(full)) continue;
            var raw = File.ReadAllText(full);
            var prose = file.EndsWith(".md", StringComparison.Ordinal) ? StripMarkdownCode(raw) : Comments(raw);
            var lines = prose.Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                foreach (var (form, term) in forbidden)
                    if (line.Contains(form, StringComparison.Ordinal))
                        d.Error($"{file}:{i + 1}", $"금지 표기 '{form}' → '{term.Ko}' ({term.Id})");
                foreach (Match m in TermRef().Matches(line))
                    if (!terms.ContainsKey(m.Groups[1].Value)) d.Error($"{file}:{i + 1}", "용어집에 없는 용어 참조: " + m.Groups[1].Value + " (먼저 ssot/glossary.yaml에 등록)");
                foreach (Match m in SourceRef().Matches(line))
                    if (!sources.Contains(m.Groups[1].Value)) d.Error($"{file}:{i + 1}", "sources에 없는 출처 참조: " + m.Groups[1].Value + " (먼저 ssot/sources.yaml에 등록)");
            }
        }
        if (strict)
            foreach (var c in s.Chapters.Where(c => chapters is null || chapters.Contains(c.Id)))
            {
                var md = Repo.P("book", "chapters", c.Id + "-" + c.Slug + ".md");
                if (!File.Exists(md)) continue;
                var prose = StripGenerated(StripMarkdownCode(File.ReadAllText(md)));
                foreach (var t in c.Terms.Where(terms.ContainsKey).Select(id => terms[id]))
                {
                    var form = t.FirstUse.Length > 0 ? t.FirstUse : t.Ko;
                    if (!prose.Contains(form, StringComparison.Ordinal)) d.Error(Repo.Rel(md), $"도입 용어 {t.Id}의 첫 등장 형식 '{form}'이 본문에 없습니다");
                    if (!prose.Contains("[[" + t.Id + "]]", StringComparison.Ordinal)) d.Error(Repo.Rel(md), $"도입 용어 {t.Id}의 용어집 링크 [[{t.Id}]]가 본문에 없습니다");
                    var firstKo = prose.IndexOf(t.Ko, StringComparison.Ordinal);
                    var firstForm = prose.IndexOf(form, StringComparison.Ordinal);
                    if (firstKo >= 0 && firstForm >= 0 && firstKo < firstForm && !form.StartsWith(t.Ko, StringComparison.Ordinal)) d.Error(Repo.Rel(md), $"{t.Id}가 첫 등장 형식보다 먼저 쓰였습니다");
                }
            }
        return d;
    }

    public static string StripMarkdownCode(string text)
    {
        text = TextFile.Normalize(text);
        var lines = text.Split('\n');
        var inFence = false;
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].TrimStart().StartsWith("```", StringComparison.Ordinal)) { inFence = !inFence; lines[i] = ""; continue; }
            if (inFence) { lines[i] = ""; continue; }
            lines[i] = InlineCode().Replace(lines[i], "");
        }
        return string.Join('\n', lines);
    }

    static string StripGenerated(string text) => GeneratedBlock().Replace(text, m => new string('\n', m.Value.Count(ch => ch == '\n')));

    /// <summary>// 와 /// 주석만 남기고 나머지는 빈 줄로(줄 번호 보존).</summary>
    static string Comments(string code)
    {
        var lines = TextFile.Normalize(code).Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            var idx = lines[i].IndexOf("//", StringComparison.Ordinal);
            lines[i] = idx >= 0 && !lines[i][..idx].Contains('"') ? lines[i][idx..] : "";
        }
        return string.Join('\n', lines);
    }

    [GeneratedRegex(@"\[\[(t:[^\]]+)\]\]")]
    private static partial Regex TermRef();
    [GeneratedRegex(@"\[\[(src:[^\]]+)\]\]")]
    private static partial Regex SourceRef();
    [GeneratedRegex("`[^`]*`")]
    private static partial Regex InlineCode();
    [GeneratedRegex(@"<!-- GENERATED:.*?<!-- /GENERATED -->", RegexOptions.Singleline)]
    private static partial Regex GeneratedBlock();
}
