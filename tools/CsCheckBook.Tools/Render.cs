using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CsCheckBook.Tools;

internal static partial class Blocks
{
    public static string Open(string name, string from) => $"<!-- GENERATED:{name} from {from} — 직접 수정 금지 -->";
    public const string Close = "<!-- /GENERATED -->";

    public static string Wrap(string name, string from, string body) => Open(name, from) + "\n" + body.TrimEnd('\n') + "\n" + Close;

    /// <summary>파일 안 생성 블록의 본문을 바꾼다. resolve가 null을 돌려주면 그 블록은 그대로 둔다.</summary>
    public static string Replace(string text, Func<string, string?> resolve, out List<string> unknown)
    {
        List<string> missing = [];
        var result = Block().Replace(TextFile.Normalize(text), m =>
        {
            var name = m.Groups["name"].Value;
            var body = resolve(name);
            if (body is null) { missing.Add(name); return m.Value; }
            return m.Groups["open"].Value + "\n" + body.TrimEnd('\n') + "\n" + Close;
        });
        unknown = missing;
        return result;
    }

    public static IEnumerable<string> Names(string text) => Block().Matches(text).Select(m => m.Groups["name"].Value);

    [GeneratedRegex(@"(?<open><!-- GENERATED:(?<name>[^\s]+)[^>]*-->)\n?(?<body>.*?)<!-- /GENERATED -->", RegexOptions.Singleline)]
    private static partial Regex Block();
}

internal sealed record BusinessRule(string Id, string Chapter, string Text, string Area);

internal static partial class RenderCommand
{
    public static int Run(Args a)
    {
        var s = Ssot.Load();
        var (outputs, d) = Build(s);
        if (a.Has("verify"))
        {
            foreach (var (path, content) in outputs)
                if (!TextFile.Same(Repo.P(path), content)) d.Error(path, File.Exists(Repo.P(path)) ? "생성물이 SSOT와 다릅니다(직접 수정했거나 render를 돌리지 않음)" : "생성물이 없습니다");
            return d.Report("render --verify", a.Has("quiet"));
        }
        if (d.Errors.Count > 0) return d.Report("render");
        var changed = 0;
        foreach (var (path, content) in outputs)
            if (TextFile.Write(Repo.P(path), content)) { changed++; Console.WriteLine("  ~ " + path); }
        Console.WriteLine($"render: 생성물 {outputs.Count}개 중 {changed}개 갱신");
        return 0;
    }

    public static string ChapterFile(ChapterDef c) => $"book/chapters/{c.Id}-{c.Slug}.md";
    static string Stars(int n) => new string('★', n) + new string('☆', 3 - n);
    static string TypeName(string t) => t switch
    {
        "A" => "A 속성 작성", "B" => "B 버그 사냥", "C" => "C 생성기 설계", "D" => "D 속성 강도", "E" => "E 명세 작성", _ => t,
    };
    static string Esc(string s) => s.Replace("|", "\\|", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal).Trim();
    static string Anchor(string termId) => termId.Replace(':', '-');

    /// <summary>부록 B의 제외 칸입니다. 커버리지 범위가 준 "사유: 설명"을 "제외(사유): 설명"으로 씁니다.</summary>
    internal static string ExcludedCell(string why) => why.Split(": ", 2) is [var reason, var note] ? $"제외({reason}): {note}" : "제외: " + why;

    public static (Dictionary<string, string> Outputs, Diagnostics Diag) Build(Ssot s)
    {
        var d = new Diagnostics();
        Dictionary<string, string> outputs = [with(StringComparer.Ordinal)];
        var files = Inventory.Parse();
        var snippets = Inventory.Snippets(files);
        var tests = Inventory.Tests(files);
        var log = GateLog.Load();
        var releaseNotes = LoadReleaseNotes();
        var rules = LoadBusinessRules();

        foreach (var c in s.Chapters)
        {
            var path = ChapterFile(c);
            var existing = File.Exists(Repo.P(path)) ? File.ReadAllText(Repo.P(path)) : Skeleton(s, c);
            var text = Blocks.Replace(existing, name => ChapterBlock(s, c, name, snippets, releaseNotes), out var unknown);
            foreach (var u in unknown) d.Error(path, "알 수 없는 생성 블록 또는 스니펫: " + u);
            outputs[path] = text;
            if (!c.IsCapstone) outputs[c.Project + "/README.md"] = LabReadme(s, c);
        }
        outputs["book/TOC.md"] = Toc(s);
        outputs["book/README.md"] = Blocks.Replace(File.Exists(Repo.P("book/README.md")) ? File.ReadAllText(Repo.P("book/README.md")) : BookReadmeSkeleton,
            name => name == "toc" ? ReadmeToc(s) : null, out var ru);
        foreach (var u in ru) d.Error("book/README.md", "알 수 없는 생성 블록: " + u);
        if (File.Exists(Repo.P("README.md")))
        {
            var readme = File.ReadAllText(Repo.P("README.md"));
            var present = Blocks.Names(readme).ToHashSet(StringComparer.Ordinal);
            foreach (var required in RootReadmeBlocks.Where(b => !present.Contains(b)))
                d.Error("README.md", $"생성 블록 {required}이(가) 없습니다");
            outputs["README.md"] = Blocks.Replace(readme, name => name switch
            {
                "parts" => PartsTable([.. s.Curriculum.Parts.Select(p => (p.Id, p.Title, (IReadOnlyList<string>)[.. s.Chapters.Where(c => c.Part == p.Id).Select(c => c.Id)]))], d),
                "versions" => RootVersions(Repo.Root, d),
                "upstream" => RootUpstream(s.Sources.Upstream, d),
                _ => null,
            }, out var rootUnknown);
            foreach (var u in rootUnknown) d.Error("README.md", "알 수 없는 생성 블록: " + u);
        }
        else d.Error("README.md", "파일이 없습니다");
        outputs["book/appendix/A-releases.md"] = AppendixA(s, releaseNotes);
        outputs["book/appendix/B-api-coverage.md"] = AppendixB(s);
        outputs["book/appendix/E-glossary.md"] = AppendixE(s);
        outputs["book/appendix/F-faq.md"] = AppendixF(s);
        outputs["book/appendix/G-sources.md"] = AppendixG(s);
        outputs["book/appendix/H-practices.md"] = AppendixH(s);
        foreach (var (file, title) in new[] { ("C-cheatsheet", "부록 C. 치트시트"), ("D-comparison", "부록 D. 라이브러리 비교") })
            if (!File.Exists(Repo.P($"book/appendix/{file}.md")))
                outputs[$"book/appendix/{file}.md"] = $"# {title}\n\n<!-- TODO(작성): {title} -->\n";
        if (File.Exists(Repo.P("book/PROGRESS.md")))
        {
            outputs["book/PROGRESS.md"] = Blocks.Replace(File.ReadAllText(Repo.P("book/PROGRESS.md")), name => name switch
            {
                "status" => ProgressStatus(s, log),
                "gates" => ProgressGates(log),
                _ => null,
            }, out _);
        }
        else d.Error("book/PROGRESS.md", "파일이 없습니다");
        outputs["CsCheckBook.slnx"] = RootSlnx(s);
        if (s.Chapters.Any(c => c.IsCapstone)) outputs["capstone/OrderFlow/OrderFlow.slnx"] = CapstoneSlnx();
        if (rules.Count > 0) outputs["capstone/OrderFlow/docs/test-strategy.md"] = TestStrategy(rules, tests);
        outputs["scripts/chapters.json"] = ChaptersJson(s);
        outputs["scripts/gates.json"] = GatesJson(s);
        return (outputs, d);
    }

    // ───── 장 MD ─────

    static string Skeleton(Ssot s, ChapterDef c)
    {
        var sb = new StringBuilder();
        foreach (var section in s.Curriculum.TemplateSections)
        {
            if (section.StartsWith("gen:", StringComparison.Ordinal))
                sb.Append(Blocks.Open(section[4..], "ssot")).Append('\n').Append(Blocks.Close).Append("\n\n");
            else
                sb.Append("## ").Append(section).Append("\n\n<!-- TODO(작성): ").Append(section).Append(" -->\n\n");
        }
        return sb.ToString().TrimEnd('\n') + "\n";
    }

    static string? ChapterBlock(Ssot s, ChapterDef c, string name, Dictionary<string, (string File, int Line, string Code)> snippets, ReleaseNotesFile? notes)
    {
        if (name.StartsWith("snippet:", StringComparison.Ordinal))
        {
            var id = name["snippet:".Length..];
            return snippets.TryGetValue(id, out var sn) ? $"```csharp\n{sn.Code}\n```\n<sub>{sn.File}:{sn.Line}</sub>" : null;
        }
        return name switch
        {
            "head" => Head(s, c),
            "qa" => QaBlock(s, c),
            "exercises" => ExercisesBlock(s, c),
            "practices" => PracticesBlock(s, c),
            "releases" => ReleasesBlock(s, c, notes),
            "sources" => SourcesBlock(s, c),
            _ => null,
        };
    }

    static string Head(Ssot s, ChapterDef c)
    {
        var part = s.Curriculum.Parts.First(p => p.Id == c.Part);
        var sb = new StringBuilder();
        sb.Append($"# {c.Id}. {c.Title}\n\n");
        var project = c.IsCapstone ? $"[`{c.Project}`](../../{c.Project}/docs/business-rules.md)" : $"[`{c.Project}`](../../{c.Project}/README.md)";
        sb.Append($"> {part.Title}, 상태 `{c.Status}`, 실습 {project}");
        if (c.Prerequisites.Count > 0)
            sb.Append(", 선수 장 ").Append(string.Join(", ", c.Prerequisites.Select(p => s.Chapter(p)!).Select(p => $"[{p.Id}]({p.Id}-{p.Slug}.md)")));
        sb.Append("\n\n## 목적\n\n").Append(c.Purpose.Trim()).Append("\n\n## 학습목표\n\n| ID | 목표 |\n|---|---|\n");
        foreach (var o in c.Objectives) sb.Append($"| {o.Id} | {Esc(o.Text)} |\n");
        sb.Append("\n## 배경\n\n").Append(c.Background.Trim()).Append("\n\n## 새 용어\n\n");
        var terms = c.Terms.Select(t => s.Glossary.Terms.FirstOrDefault(x => x.Id == t)).OfType<TermDef>().ToList();
        if (terms.Count == 0) sb.Append("이 장에서 새로 도입하는 용어는 없습니다.\n");
        else
        {
            sb.Append("| 용어 | 영문 | 정의 |\n|---|---|---|\n");
            foreach (var t in terms) sb.Append($"| [{t.Ko}](../appendix/E-glossary.md#{Anchor(t.Id)}) | {t.En} | {Esc(t.Definition)} |\n");
        }
        return sb.ToString();
    }

    static string QaBlock(Ssot s, ChapterDef c)
    {
        var items = s.Qa.Items.Where(q => q.Chapter == c.Id).ToList();
        var sb = new StringBuilder("## Q&A, FAQ\n\n");
        if (items.Count == 0) return sb.Append("이 장의 문답은 아직 없습니다.\n").ToString();
        foreach (var (kind, title) in new[] { ("qa", "이해 확인"), ("faq", "자주 묻는 질문") })
        {
            var list = items.Where(q => q.Kind == kind).ToList();
            if (list.Count == 0) continue;
            sb.Append("### ").Append(title).Append("\n\n");
            foreach (var q in list)
            {
                sb.Append($"**{q.Id}. {q.Question.Trim()}**\n\n");
                sb.Append(q.Answer.Trim().Length > 0 ? q.Answer.Trim() : "(답은 2단계에서 코드로 확인한 뒤 작성합니다.)");
                if (q.BackedBy is not null) sb.Append($"\n\n<sub>확인 테스트: `{q.BackedBy}`</sub>");
                sb.Append("\n\n");
            }
        }
        return sb.ToString();
    }

    static string ExercisesBlock(Ssot s, ChapterDef c)
    {
        var list = s.Exercises.Exercises.Where(e => e.Chapter == c.Id).ToList();
        var sb = new StringBuilder("## 코드 과제\n\n");
        if (list.Count == 0) return sb.Append("이 장의 과제는 아직 없습니다.\n").ToString();
        sb.Append("| ID | 유형 | 난이도 | 제목 | 실행 |\n|---|---|---|---|---|\n");
        foreach (var e in list) sb.Append($"| {e.Id} | {TypeName(e.Type)} | {Stars(Math.Clamp(e.Difficulty, 1, 3))} | {Esc(e.Title)} | `.\\scripts\\exercise.ps1 {e.Id}` |\n");
        foreach (var e in list)
        {
            sb.Append($"\n### {e.Id}. {e.Title}\n\n{e.Summary.Trim()}\n\n- 목표: {string.Join(", ", e.Objectives)}\n");
            if (e.Hints.Count > 0) sb.Append("- 힌트: ").Append(string.Join(" / ", e.Hints)).Append('\n');
            if (e.Stub is not null) sb.Append($"- 스텁: `{e.Stub}`\n");
        }
        return sb.ToString();
    }

    static string PracticesBlock(Ssot s, ChapterDef c)
    {
        var list = s.Practices.Practices.Where(p => p.Chapter == c.Id).ToList();
        var sb = new StringBuilder("## 모범 사례, 함정\n\n");
        if (list.Count == 0) return sb.Append("이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.\n").ToString();
        foreach (var p in list)
            sb.Append($"- **{p.Id}** {p.Rule.Trim()}\n  - 이유: {p.Why.Trim()}\n");
        return sb.ToString();
    }

    static string ReleasesBlock(Ssot s, ChapterDef c, ReleaseNotesFile? notes)
    {
        var items = s.ReleaseMap.Items.Where(x => x.Chapters.Contains(c.Id)).ToList();
        var sb = new StringBuilder("## 관련 릴리스\n\n");
        if (items.Count == 0) return sb.Append("이 장과 관련된 릴리스 항목은 없습니다.\n").ToString();
        var text = notes?.Versions.SelectMany(v => v.Items).ToDictionary(i => i.Id, i => i.Text) ?? [];
        sb.Append("| 항목 | 종류 | 내용 |\n|---|---|---|\n");
        foreach (var x in items) sb.Append($"| {x.Rel} | {x.Kind} | {Esc(text.GetValueOrDefault(x.Rel, ""))} |\n");
        return sb.ToString();
    }

    static string SourcesBlock(Ssot s, ChapterDef c)
    {
        var sb = new StringBuilder("## 출처, 더 읽을거리\n\n");
        var list = c.Sources.Select(id => s.Sources.Sources.FirstOrDefault(x => x.Id == id)).OfType<SourceDef>().ToList();
        if (list.Count == 0) return sb.Append("이 장에 등록된 출처는 아직 없습니다.\n").ToString();
        foreach (var x in list)
            sb.Append($"- <a id=\"{x.Id.Replace(':', '-')}\"></a>`{x.Id}`: `{x.Path}{(x.Lines is null ? "" : ":" + x.Lines)}` {x.Description.Trim()}\n");
        return sb.ToString();
    }

    // ───── 목차, README ─────

    static string Toc(Ssot s)
    {
        var sb = new StringBuilder("<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->\n# 목차\n\n");
        sb.Append("| 상태 | 장 수 |\n|---|---|\n");
        foreach (var st in Ssot.Statuses) sb.Append($"| {st} | {s.Chapters.Count(c => c.Status == st)} |\n");
        foreach (var p in s.Curriculum.Parts)
        {
            sb.Append($"\n## {p.Title}\n\n{p.Summary.Trim()}\n\n| 장 | 제목 | 목표 | 과제 | 상태 | 실습 |\n|---|---|---|---|---|---|\n");
            foreach (var c in s.Chapters.Where(c => c.Part == p.Id))
                sb.Append($"| {c.Id} | [{c.Title}](chapters/{c.Id}-{c.Slug}.md) | {c.Objectives.Count} | {s.Exercises.Exercises.Count(e => e.Chapter == c.Id)} | {c.Status} | `{c.Project}` |\n");
        }
        sb.Append("\n## 부록\n\n");
        foreach (var (f, t) in Appendices) sb.Append($"- [{t}](appendix/{f}.md)\n");
        return sb.ToString();
    }

    static readonly (string File, string Title)[] Appendices =
    [
        ("A-releases", "부록 A. 버전 역사와 마이그레이션"), ("B-api-coverage", "부록 B. 공개 API 레퍼런스, 커버리지"),
        ("C-cheatsheet", "부록 C. 치트시트"), ("D-comparison", "부록 D. 라이브러리 비교"), ("E-glossary", "부록 E. 용어집"),
        ("F-faq", "부록 F. 통합 FAQ"), ("G-sources", "부록 G. 출처, upstream 예제 색인"), ("H-practices", "부록 H. 모범 사례, 안티패턴 체크리스트"),
    ];

    const string BookReadmeSkeleton = "# CsCheck로 배우는 속성 기반 테스트\n\n<!-- TODO(작성): 표지와 소개 -->\n\n<!-- GENERATED:toc from ssot/curriculum.yaml — 직접 수정 금지 -->\n<!-- /GENERATED -->\n";

    static string ReadmeToc(Ssot s)
    {
        var sb = new StringBuilder("## 목차\n\n");
        foreach (var p in s.Curriculum.Parts)
        {
            sb.Append($"**{p.Title}**\n\n");
            foreach (var c in s.Chapters.Where(c => c.Part == p.Id)) sb.Append($"- [{c.Id}. {c.Title}](chapters/{c.Id}-{c.Slug}.md)\n");
            sb.Append('\n');
        }
        sb.Append("## 학습 경로\n\n");
        foreach (var path in s.Curriculum.Paths) sb.Append($"- **{path.Title}**: {path.Description.Trim()}\n  - {string.Join(" → ", path.Chapters)}\n");
        return sb.ToString();
    }

    /// <summary>루트 README가 반드시 가져야 하는 생성 블록. 블록을 지우면 검증에서 빠지므로 없으면 오류로 봅니다.</summary>
    internal static readonly string[] RootReadmeBlocks = ["parts", "versions", "upstream"];

    /// <summary>루트 README의 Part 표: 번호는 Part ID의 숫자, 주제는 제목에서 "Part n. "을 뺀 부분입니다.</summary>
    internal static string PartsTable(IReadOnlyList<(string Id, string Title, IReadOnlyList<string> Chapters)> parts, Diagnostics d)
    {
        var sb = new StringBuilder("| Part | 주제 | 장 |\n|---|---|---|\n");
        foreach (var (id, title, chapters) in parts)
        {
            var m = PartPrefix().Match(title);
            if (!m.Success || m.Groups["n"].Value != id[1..])
                d.Error("ssot/curriculum.yaml", $"{id} 제목은 \"Part {id[1..]}. \"으로 시작해야 합니다: {title}");
            var topic = m.Success ? title[m.Length..] : title;
            var range = chapters.Count switch
            {
                0 => "-",
                1 => chapters[0],
                _ => $"{chapters[0]}~{chapters[^1]}",
            };
            sb.Append($"| {id[1..]} | {Esc(topic)} | {range} |\n");
        }
        return sb.ToString();
    }

    [GeneratedRegex(@"^Part (?<n>\d+)\.\s*")]
    private static partial Regex PartPrefix();

    /// <summary>패키지 참조를 찾는 폴더. git이 추적하는 프로젝트가 있는 곳만 봅니다(작업 트리의 다른 파일이 표를 바꾸지 않게).</summary>
    internal static readonly string[] ProjectRoots = ["labs", "capstone", "tools"];

    /// <summary>root 아래의 프로젝트, 빌드 파일을 (상대 경로, 전체 경로)로 돌려줍니다. bin, obj, TestResults는 상대 경로 기준으로 뺍니다.</summary>
    internal static IEnumerable<(string Rel, string Full)> ProjectFiles(string root)
    {
        static bool Build(string name) => name.EndsWith("proj", StringComparison.OrdinalIgnoreCase)
            || name is "Directory.Build.props" or "Directory.Build.targets";
        foreach (var name in new[] { "Directory.Build.props", "Directory.Build.targets" })
            if (File.Exists(Path.Combine(root, name))) yield return (name, Path.Combine(root, name));
        foreach (var top in ProjectRoots)
        {
            var dir = Path.Combine(root, top);
            if (!Directory.Exists(dir)) continue;
            foreach (var full in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories).Where(f => Build(Path.GetFileName(f))).Order(StringComparer.Ordinal))
            {
                var rel = Path.GetRelativePath(root, full).Replace('\\', '/');
                if (rel.Split('/').Any(seg => seg is "bin" or "obj" or "TestResults")) continue;
                yield return (rel, full);
            }
        }
    }

    /// <summary>루트 README의 준비물 버전: global.json의 SDK와 Directory.Packages.props의 패키지 중 실제로 참조하는 것.</summary>
    internal static string RootVersions(string root, Diagnostics d)
    {
        string? sdkLine = null;
        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "global.json")));
            if (!json.RootElement.TryGetProperty("sdk", out var sdk) || !sdk.TryGetProperty("version", out var ver) || ver.ValueKind != JsonValueKind.String)
                d.Error("global.json", "sdk.version이 없습니다");
            else
            {
                var rollForward = sdk.TryGetProperty("rollForward", out var rf) && rf.ValueKind == JsonValueKind.String ? rf.GetString() : null;
                var roll = rollForward switch
                {
                    null => "rollForward를 정하지 않아 SDK 기본 규칙을 따릅니다",
                    "latestFeature" => "같은 메이저, 마이너 버전에서 기능 대역이나 패치가 더 높은 SDK가 설치돼 있으면 그 SDK를 씁니다",
                    "latestPatch" or "patch" => "같은 기능 대역에서 패치가 더 높은 SDK가 설치돼 있으면 그 SDK를 씁니다",
                    _ => $"rollForward는 `{rollForward}`입니다",
                };
                var pre = sdk.TryGetProperty("allowPrerelease", out var ap) ? ap.ValueKind switch
                {
                    JsonValueKind.True => " 프리릴리스도 씁니다.",
                    JsonValueKind.False => " 프리릴리스는 쓰지 않습니다.",
                    _ => " allowPrerelease 값은 SDK가 해석합니다.",
                } : " 프리릴리스 허용 여부는 SDK 기본값을 따릅니다.";
                sdkLine = $"- **.NET SDK `{ver.GetString()}`**: [global.json](global.json)이 정합니다. {roll}.{pre}\n";
            }
        }
        catch (Exception e) when (e is JsonException or IOException)
        {
            d.Error("global.json", "읽지 못했습니다: " + e.Message);
        }

        System.Xml.Linq.XDocument props;
        try
        {
            props = System.Xml.Linq.XDocument.Load(Path.Combine(root, "Directory.Packages.props"));
        }
        catch (Exception e) when (e is System.Xml.XmlException or IOException)
        {
            d.Error("Directory.Packages.props", "읽지 못했습니다: " + e.Message);
            return "";
        }
        var properties = props.Descendants().Where(e => e.Parent?.Name.LocalName == "PropertyGroup")
            .GroupBy(e => e.Name.LocalName, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Last().Value, StringComparer.Ordinal);

        // 패키지 이름 → 참조하는 최상위 폴더(labs, capstone, tools; 루트 파일은 "공통").
        Dictionary<string, SortedSet<string>> usedIn = [with(StringComparer.Ordinal)];
        foreach (var (rel, full) in ProjectFiles(root))
        {
            System.Xml.Linq.XDocument doc;
            try
            {
                doc = System.Xml.Linq.XDocument.Load(full);
            }
            catch (Exception e) when (e is System.Xml.XmlException or IOException)
            {
                d.Error(rel, "프로젝트 파일을 읽지 못했습니다: " + e.Message);
                continue;
            }
            var area = rel.Contains('/') ? rel[..rel.IndexOf('/')] : "공통";
            foreach (var r in doc.Descendants().Where(e => e.Name.LocalName is "PackageReference" or "GlobalPackageReference"))
            {
                if ((string?)r.Attribute("Include") is not { } name) continue;
                if (!usedIn.TryGetValue(name, out var set)) usedIn[name] = set = [with(StringComparer.Ordinal)];
                set.Add(area);
            }
        }

        var sb = new StringBuilder(sdkLine ?? "");
        sb.Append("- **NuGet 패키지**: [Directory.Packages.props](Directory.Packages.props)에서 버전을 한꺼번에 관리합니다.\n\n");
        sb.Append("| 패키지 | 버전 | 참조하는 곳 |\n|---|---|---|\n");
        var versions = props.Descendants().Where(e => e.Name.LocalName == "PackageVersion")
            .Select(e => ((string?)e.Attribute("Include") ?? "", PropertyRef().Replace((string?)e.Attribute("Version") ?? "", m => properties.GetValueOrDefault(m.Groups[1].Value, m.Value))))
            .GroupBy(x => x.Item1, StringComparer.Ordinal);
        foreach (var g in versions)
        {
            if (!usedIn.TryGetValue(g.Key, out var areas)) continue;
            sb.Append($"| {g.Key} | {string.Join(", ", g.Select(x => x.Item2).Distinct(StringComparer.Ordinal))} | {string.Join(", ", areas)} |\n");
        }
        return sb.ToString();
    }

    [GeneratedRegex(@"\$\((\w+)\)")]
    private static partial Regex PropertyRef();

    static readonly (string Folder, string What)[] LabFolders =
    [
        ("Sut", "테스트 대상(정상 구현, 버그 변형, 뮤턴트). CsCheck, TUnit을 참조하지 않습니다"),
        ("Common", "공통 헬퍼(scaffold가 만든 생성물, 수정 금지)"),
        ("Examples", "예제(모두 통과)"),
        ("Facts", "Q&A, FAQ의 사실 주장을 확인하는 테스트"),
        ("Exercises", "과제 스텁(`[Explicit]`, 구현 전에는 실패)"),
        ("Solutions", "정답(스포일러 주의)"),
        ("Specs", "명세(Spec)와 그 테스트"),
    ];

    static string LabReadme(Ssot s, ChapterDef c)
    {
        var sb = new StringBuilder("<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->\n");
        sb.Append($"# {c.Id} 실습 프로젝트: {c.Title}\n\n{c.Purpose.Trim()}\n\n교재: [book/chapters/{c.Id}-{c.Slug}.md](../../book/chapters/{c.Id}-{c.Slug}.md)\n\n## 학습목표\n\n");
        foreach (var o in c.Objectives) sb.Append($"- **{o.Id}** {o.Text.Trim()}\n");
        sb.Append("\n## 실행\n\n```powershell\n");
        sb.Append($".\\scripts\\build.ps1 -Chapter {c.Id}\n.\\scripts\\test.ps1 -Chapter {c.Id}\n.\\scripts\\test.ps1 -Chapter {c.Id} -Kind Examples\n");
        foreach (var e in s.Exercises.Exercises.Where(e => e.Chapter == c.Id)) sb.Append($".\\scripts\\exercise.ps1 {e.Id}\n");
        sb.Append("```\n\n## 폴더\n\n| 폴더 | 내용 |\n|---|---|\n");
        // 이 lab에 코드가 있는 폴더만 적습니다. 빈 폴더는 git에 올라가지 않아 CI의 render --verify와 어긋나므로 .cs 파일로 판단합니다.
        foreach (var (folder, what) in LabFolders)
            if (Directory.Exists(Repo.P(c.Project, folder)) && Directory.EnumerateFiles(Repo.P(c.Project, folder), "*.cs", SearchOption.AllDirectories).Any())
                sb.Append($"| `{folder}/` | {what} |\n");
        return sb.ToString();
    }

    // ───── 부록 ─────

    static string AppendixA(Ssot s, ReleaseNotesFile? notes)
    {
        var sb = new StringBuilder("<!-- GENERATED from api/<버전>/release-notes.json + ssot/release-map.yaml — 직접 수정 금지 -->\n# 부록 A. 버전 역사와 마이그레이션\n\n");
        if (notes is null) return sb.Append("release-notes.json이 없습니다. `.\\scripts\\api.ps1 -Refresh`를 실행하세요.\n").ToString();
        var map = s.ReleaseMap.Items.ToDictionary(x => x.Rel, StringComparer.Ordinal);
        var breaking = s.ReleaseMap.Items.Where(x => x.Kind is "breaking" or "removed").ToList();
        var text = notes.Versions.SelectMany(v => v.Items).ToDictionary(i => i.Id, i => i.Text);
        sb.Append("## 4.x → 5.0 마이그레이션\n\n| 항목 | 종류 | 내용 | 다루는 장 |\n|---|---|---|---|\n");
        foreach (var x in breaking) sb.Append($"| {x.Rel} | {x.Kind} | {Esc(text.GetValueOrDefault(x.Rel, ""))} | {string.Join(", ", x.Chapters)} |\n");
        sb.Append("\n## 버전별 릴리스 노트\n\nNuGet 패키지의 nuspec releaseNotes에서 수집했습니다. 매핑된 항목에는 다루는 장을 적었습니다.\n");
        foreach (var v in Enumerable.Reverse(notes.Versions))
        {
            if (v.Items.Count == 0) continue;
            sb.Append($"\n### {v.Version}{(v.Published is null ? "" : " (" + v.Published + ")")}\n\n");
            foreach (var i in v.Items)
            {
                sb.Append("- ").Append(i.Text.Trim());
                if (map.TryGetValue(i.Id, out var m) && m.Chapters.Count > 0) sb.Append(" (다루는 장: ").Append(string.Join(", ", m.Chapters)).Append(')');
                sb.Append('\n');
            }
        }
        return sb.ToString();
    }

    static string AppendixB(Ssot s)
    {
        var sb = new StringBuilder("<!-- GENERATED from api/<버전>/manifest.json + coverage.json + ssot/curriculum.yaml — 직접 수정 금지 -->\n# 부록 B. 공개 API 레퍼런스, 커버리지\n\n");
        var manifestPath = System.IO.Path.Combine(Repo.ApiDir(), "manifest.json");
        if (!File.Exists(manifestPath)) return sb.Append("manifest.json이 없습니다.\n").ToString();
        var manifest = Json.Load<ApiManifest>(manifestPath);
        var scope = Scope.Build(s, manifest);
        var coveragePath = System.IO.Path.Combine(Repo.ApiDir(), "coverage.json");
        var coverage = File.Exists(coveragePath) ? Json.Load<CoverageReport>(coveragePath) : null;
        var planned = Scope.Planned(s);
        sb.Append($"CsCheck {manifest.Version} ({string.Join(", ", manifest.Tfms)}), 타입 {manifest.Members.Select(m => m.Type).Distinct().Count()}개, 패밀리 {manifest.Families.Count}개, 멤버 {manifest.Members.Count}개\n\n");
        if (coverage is not null)
            sb.Append($"범위 안 패밀리 {coverage.InScope}개, 계획 매핑 {coverage.Planned}개, 코드 사용 {coverage.Used}개 ({coverage.UsedPercent.ToString("0.0", CultureInfo.InvariantCulture)}%)\n\n");
        foreach (var cat in manifest.Families.GroupBy(f => f.Category).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            sb.Append($"## {cat.Key}\n\n| 패밀리 | 종류 | 오버로드 | 다루는 장 | 코드 사용 | 요약 |\n|---|---|---|---|---|---|\n");
            foreach (var f in cat.OrderBy(f => f.Key, StringComparer.Ordinal))
            {
                var chapters = planned.TryGetValue(f.Key, out var cs) ? string.Join(", ", cs) : scope.Excluded.TryGetValue(f.Key, out var why) ? ExcludedCell(why) : "";
                var used = coverage is null ? "" : coverage.UsedFamilies.Contains(f.Key) ? "✓" : scope.Excluded.ContainsKey(f.Key) ? "" : "✗";
                sb.Append($"| `{f.Key[4..]}` | {f.Kind} | {f.Overloads} | {chapters} | {used} | {Esc(f.Summary ?? "")} |\n");
            }
            sb.Append('\n');
        }
        return sb.ToString();
    }

    static string AppendixE(Ssot s)
    {
        var sb = new StringBuilder("<!-- GENERATED from ssot/glossary.yaml — 직접 수정 금지 -->\n# 부록 E. 용어집\n\n");
        var terms = s.Glossary.Terms.OrderBy(t => t.Ko, StringComparer.Ordinal).ToList();
        sb.Append($"용어 {terms.Count}개입니다. 본문은 이 표기를 쓰고, 금지 표기는 `tool terms`가 오류로 잡습니다.\n\n## 가나다순\n");
        foreach (var t in terms)
        {
            sb.Append($"\n### <a id=\"{Anchor(t.Id)}\"></a>{t.Ko} ({t.En})\n\n{t.Definition.Trim()}\n");
            if (!string.IsNullOrWhiteSpace(t.Description)) sb.Append('\n').Append(t.Description.Trim()).Append('\n');
            sb.Append('\n');
            if (t.Code.Count > 0) sb.Append("- 코드 표기: ").Append(string.Join(", ", t.Code.Select(x => "`" + x + "`"))).Append('\n');
            if (t.Allowed.Count > 0) sb.Append("- 허용 표기: ").Append(string.Join(", ", t.Allowed)).Append('\n');
            if (t.Forbidden.Count > 0) sb.Append("- 쓰지 않는 표기: ").Append(string.Join(", ", t.Forbidden)).Append('\n');
            if (t.IntroducedIn.Length > 0 && s.Chapter(t.IntroducedIn) is { } ch) sb.Append($"- 도입 장: [{ch.Id}. {ch.Title}](../chapters/{ch.Id}-{ch.Slug}.md)\n");
            if (t.Related.Count > 0) sb.Append("- 관련 용어: ").Append(string.Join(", ", t.Related.Select(r => s.Glossary.Terms.FirstOrDefault(x => x.Id == r) is { } rt ? $"[{rt.Ko}](#{Anchor(rt.Id)})" : r))).Append('\n');
        }
        sb.Append("\n## 영문 색인\n\n| 영문 | 한글 |\n|---|---|\n");
        foreach (var t in s.Glossary.Terms.OrderBy(t => t.En, StringComparer.OrdinalIgnoreCase)) sb.Append($"| {t.En} | [{t.Ko}](#{Anchor(t.Id)}) |\n");
        return sb.ToString();
    }

    static string AppendixF(Ssot s)
    {
        var sb = new StringBuilder("<!-- GENERATED from ssot/qa.yaml — 직접 수정 금지 -->\n# 부록 F. 통합 FAQ\n\n장별 FAQ를 주제별로 모았습니다.\n");
        foreach (var g in s.Qa.Items.Where(q => q.Kind == "faq").GroupBy(q => q.Topic).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            sb.Append($"\n## {g.Key}\n");
            foreach (var q in g)
            {
                var ch = s.Chapter(q.Chapter);
                sb.Append($"\n**{q.Question.Trim()}** <sub>({q.Id}{(ch is null ? "" : $", [{ch.Id}](../chapters/{ch.Id}-{ch.Slug}.md)")})</sub>\n\n");
                sb.Append(q.Answer.Trim().Length > 0 ? q.Answer.Trim() : "(답은 2단계에서 코드로 확인한 뒤 작성합니다.)").Append('\n');
            }
        }
        return sb.ToString();
    }

    static string AppendixG(Ssot s)
    {
        var sb = new StringBuilder("<!-- GENERATED from ssot/sources.yaml — 직접 수정 금지 -->\n# 부록 G. 출처, upstream 예제 색인\n\n");
        sb.Append(s.Sources.Upstream is { } u
            ? $"출처는 모두 {UpstreamLink(u)}({u.Date[..Math.Min(10, u.Date.Length)]}, CsCheck {u.Release} 릴리스)에서 가져왔습니다. 위치는 그 소스를 받아 둔 `reference/CsCheck/` 안의 경로입니다.\n\n"
            : "위치는 `reference/CsCheck/` 안의 경로입니다.\n\n");
        sb.Append("| 출처 | 위치 | 설명 | 인용한 장 |\n|---|---|---|---|\n");
        foreach (var x in s.Sources.Sources.OrderBy(x => x.Path, StringComparer.Ordinal).ThenBy(x => x.Id, StringComparer.Ordinal))
        {
            var chapters = s.Chapters.Where(c => c.Sources.Contains(x.Id)).Select(c => c.Id);
            sb.Append($"| <a id=\"{x.Id.Replace(':', '-')}\"></a>`{x.Id}` | `{x.Path}{(x.Lines is null ? "" : ":" + x.Lines)}` | {Esc(x.Description)} | {string.Join(", ", chapters)} |\n");
        }
        return sb.ToString();
    }

    /// <summary>upstream 커밋의 GitHub 트리 링크입니다(예: [AnthonyLloyd/CsCheck@d32f571](…/tree/전체 해시)).</summary>
    internal static string UpstreamLink(UpstreamDef u)
    {
        var repo = u.Repo.TrimEnd('/');
        var name = repo.StartsWith("https://github.com/", StringComparison.Ordinal) ? repo["https://github.com/".Length..] : repo;
        return $"[{name}@{u.Commit[..Math.Min(7, u.Commit.Length)]}]({repo}/tree/{u.Commit})";
    }

    /// <summary>루트 README 준비물의 upstream 원본 줄입니다.</summary>
    internal static string RootUpstream(UpstreamDef? u, Diagnostics d)
    {
        if (u is null) { d.Error("ssot/sources.yaml", "upstream이 없어 README의 upstream 블록을 만들 수 없습니다"); return ""; }
        return $"- **upstream 원본**: CsCheck {u.Release} 릴리스 커밋 {UpstreamLink(u)}({u.Date[..Math.Min(10, u.Date.Length)]}). "
            + $"`.\\scripts\\upstream.ps1 -Version {u.Release}`로 `reference/CsCheck/`에 받습니다. 읽기 전용이고 git에 올리지 않습니다.\n";
    }

    static string AppendixH(Ssot s)
    {
        var sb = new StringBuilder("<!-- GENERATED from ssot/practices.yaml — 직접 수정 금지 -->\n# 부록 H. 모범 사례, 안티패턴 체크리스트\n");
        foreach (var g in s.Practices.Practices.GroupBy(p => p.Area))
        {
            sb.Append($"\n## {g.Key}\n\n| ID | 규칙 | 이유 | 장 | 검증 |\n|---|---|---|---|---|\n");
            foreach (var p in g) sb.Append($"| {p.Id} | {Esc(p.Rule)} | {Esc(p.Why)} | {p.Chapter} | {(p.Verify == "test" ? "시연 테스트" : "절차")} |\n");
        }
        return sb.ToString();
    }

    // ───── PROGRESS ─────

    public static string CurrentStage(IEnumerable<GateRecord> log)
    {
        var passed = log.Where(r => r.Level == "stage" && r.Result == "PASS").Select(r => r.Target).ToHashSet(StringComparer.Ordinal);
        return passed.Contains("4") ? "완료" : passed.Contains("3") ? "4단계" : passed.Contains("2") ? "3단계" : passed.Contains("1") ? "2단계" : "1단계";
    }

    internal static string ProgressStatus(Ssot s, List<GateRecord> log)
    {
        var sb = new StringBuilder();
        sb.Append($"- 현재 단계: **{CurrentStage(log)}**\n");
        sb.Append("- 장 상태: ").Append(string.Join(", ", Ssot.Statuses.Select(st => $"{st} {s.Chapters.Count(c => c.Status == st)}"))).Append($" (전체 {s.Chapters.Count()})\n");
        var last = log.LastOrDefault();
        sb.Append(last is null ? "- 마지막 게이트: 없음\n" : $"- 마지막 게이트: {last.Id} {last.Level} {last.Target} **{last.Result}** ({last.Time})\n");
        return sb.ToString();
    }

    internal static string ProgressGates(List<GateRecord> log)
    {
        if (log.Count == 0) return "아직 게이트 기록이 없습니다.\n";
        var sb = new StringBuilder("| 게이트 | 수준 | 대상 | 결과 | 시각 | 커밋 | 상태 변경 |\n|---|---|---|---|---|---|---|\n");
        foreach (var r in log.TakeLast(10).Reverse())
        {
            var change = r.Promote is { } p ? $"{p.Chapter} {p.From}→{p.To}" : "";
            if (r.Demote.Count > 0) change += string.Join(" ", r.Demote.Select(x => $"{x.Chapter} {x.From}→{x.To}"));
            sb.Append($"| {r.Id} | {r.Level} | {r.Target} | {r.Result} | {r.Time} | {r.Commit}{(r.Dirty ? "+" : "")} | {change} |\n");
        }
        return sb.ToString();
    }

    // ───── 솔루션, 스크립트 데이터 ─────

    static string RootSlnx(Ssot s)
    {
        var sb = new StringBuilder("<Solution>\n");
        foreach (var p in s.Curriculum.Parts)
        {
            List<string> projects = [];
            foreach (var c in s.Chapters.Where(c => c.Part == p.Id))
            {
                if (c.IsCapstone) continue;
                var csproj = $"{c.Project}/{c.Id}-{c.Slug}.csproj";
                if (File.Exists(Repo.P(csproj))) projects.Add(csproj);
            }
            if (s.Chapters.Any(c => c.Part == p.Id && c.IsCapstone)) projects.AddRange(CapstoneProjects());
            if (projects.Count == 0) continue;
            sb.Append($"  <Folder Name=\"/{p.Id}-{p.Slug}/\">\n");
            foreach (var proj in projects.Distinct()) sb.Append($"    <Project Path=\"{proj}\" />\n");
            sb.Append("  </Folder>\n");
        }
        sb.Append("  <Folder Name=\"/tools/\">\n");
        foreach (var proj in new[] { "tools/CsCheckBook.Tools/CsCheckBook.Tools.csproj", "tools/CsCheckBook.Tools.Tests/CsCheckBook.Tools.Tests.csproj" })
            if (File.Exists(Repo.P(proj))) sb.Append($"    <Project Path=\"{proj}\" />\n");
        sb.Append("  </Folder>\n</Solution>\n");
        return sb.ToString();
    }

    public static IEnumerable<string> CapstoneProjects()
    {
        var dir = Repo.P("capstone", "OrderFlow");
        if (!Directory.Exists(dir)) yield break;
        foreach (var sub in new[] { "src", "tests" })
        {
            var d = System.IO.Path.Combine(dir, sub);
            if (!Directory.Exists(d)) continue;
            foreach (var p in Directory.GetDirectories(d).Order(StringComparer.Ordinal))
            {
                var csproj = Directory.GetFiles(p, "*.csproj").FirstOrDefault();
                if (csproj is not null) yield return Repo.Rel(csproj);
            }
        }
    }

    static string CapstoneSlnx()
    {
        var sb = new StringBuilder("<Solution>\n");
        foreach (var group in CapstoneProjects().GroupBy(p => p.Split('/')[2]))
        {
            sb.Append($"  <Folder Name=\"/{group.Key}/\">\n");
            foreach (var p in group) sb.Append($"    <Project Path=\"{p["capstone/OrderFlow/".Length..]}\" />\n");
            sb.Append("  </Folder>\n");
        }
        return sb.Append("</Solution>\n").ToString();
    }

    sealed record TestRun(string Project, string? Filter, bool AllowEmpty);

    static string ChaptersJson(Ssot s)
    {
        const string capTests = "capstone/OrderFlow/tests/OrderFlow.Tests/OrderFlow.Tests.csproj";
        const string capLearning = "capstone/OrderFlow/tests/OrderFlow.Learning/OrderFlow.Learning.csproj";
        List<object> chapters = [];
        foreach (var c in s.Chapters)
        {
            Dictionary<string, TestRun> kinds;
            List<TestRun> defaults;
            string project;
            if (c.IsCapstone)
            {
                project = capTests;
                defaults = [new TestRun(capTests, $"/*/*/*/*[Chapter={c.Id}]", false), new TestRun(capLearning, $"/*/OrderFlow.Learning.Solutions/*/*[Chapter={c.Id}]", true)];
                kinds = new()
                {
                    ["Examples"] = new TestRun(capTests, $"/*/*/*/*[Chapter={c.Id}]", false),
                    ["Specs"] = new TestRun(capTests, $"/*/OrderFlow.Tests.Specs/*/*[Chapter={c.Id}]", false),
                    ["Solutions"] = new TestRun(capLearning, $"/*/OrderFlow.Learning.Solutions/*/*[Chapter={c.Id}]", false),
                    ["Exercises"] = new TestRun(capLearning, $"/*/OrderFlow.Learning.Exercises/*/*[Chapter={c.Id}]", false),
                    ["Slow"] = new TestRun(capTests, $"/*/*/*/*[(Chapter={c.Id})&(Category=Slow)]", false),
                };
            }
            else
            {
                project = $"{c.Project}/{c.Id}-{c.Slug}.csproj";
                defaults = [new TestRun(project, null, false)];
                kinds = new[] { "Examples", "Facts", "Specs", "Solutions", "Exercises" }.ToDictionary(k => k, k => new TestRun(project, $"/*/{c.Namespace}.{k}/*/*", false));
                kinds["Slow"] = new TestRun(project, "/*/*/*/*[Category=Slow]", false);
            }
            var exercises = s.Exercises.Exercises.Where(e => e.Chapter == c.Id).Select(e => new
            {
                id = e.Id,
                type = e.Type,
                title = e.Title,
                stub = new TestRun(c.IsCapstone ? capLearning : project, c.IsCapstone ? $"/*/OrderFlow.Learning.Exercises/*/*[Exercise={e.Id}]" : $"/*/{c.Namespace}.Exercises/*/*[Exercise={e.Id}]", false),
                solution = new TestRun(c.IsCapstone ? capLearning : project, c.IsCapstone ? $"/*/OrderFlow.Learning.Solutions/*/*[Exercise={e.Id}]" : $"/*/{c.Namespace}.Solutions/*/*[Exercise={e.Id}]", false),
            }).ToList();
            chapters.Add(new
            {
                id = c.Id,
                part = c.Part,
                title = c.Title,
                slug = c.Slug,
                status = c.Status,
                kind = c.IsCapstone ? "capstone" : "lab",
                dir = c.Project,
                project,
                runs = defaults,
                kinds,
                exercises,
            });
        }
        var doc = new
        {
            generatedFrom = "ssot/curriculum.yaml + ssot/exercises.yaml (tool render) — 직접 수정 금지",
            solution = "CsCheckBook.slnx",
            capstone = new { dir = "capstone/OrderFlow", solution = "capstone/OrderFlow/OrderFlow.slnx", tests = capTests, learning = capLearning },
            tools = new { project = "tools/CsCheckBook.Tools/CsCheckBook.Tools.csproj", tests = "tools/CsCheckBook.Tools.Tests/CsCheckBook.Tools.Tests.csproj", dll = "tools/CsCheckBook.Tools/bin/Release/net11.0/CsCheckBook.Tools.dll" },
            parts = s.Curriculum.Parts.Select(p => new { id = p.Id, title = p.Title, chapters = s.Chapters.Where(c => c.Part == p.Id).Select(c => c.Id).ToList() }).ToList(),
            chapters,
        };
        return Json.Serialize(doc);
    }

    static string GatesJson(Ssot s)
    {
        var levels = s.Gates.Levels.ToDictionary(l => l.Id, StringComparer.Ordinal);
        List<GateStep> Expand(GateLevel l, HashSet<string> seen)
        {
            if (!seen.Add(l.Id)) throw new ToolException("gates.yaml includes 순환: " + l.Id);
            List<GateStep> steps = [];
            foreach (var inc in l.Includes) if (levels.TryGetValue(inc, out var il)) steps.AddRange(Expand(il, seen));
            steps.AddRange(l.Steps);
            return steps;
        }
        var doc = new
        {
            generatedFrom = "ssot/gates.yaml (tool render) — 직접 수정 금지",
            version = s.Gates.Version,
            levels = s.Gates.Levels.ToDictionary(l => l.Id, l => new
            {
                description = l.Description,
                steps = Expand(l, []).Select(x => new { id = x.Id, description = x.Description, run = x.Run, args = x.Args, when = x.When, forEach = x.ForEach }).ToList(),
            }),
        };
        return Json.Serialize(doc);
    }

    // ───── 실무 예제 ─────

    public static List<BusinessRule> LoadBusinessRules()
    {
        var path = Repo.P("capstone", "OrderFlow", "docs", "business-rules.md");
        return File.Exists(path) ? ParseBusinessRules(File.ReadAllLines(path)) : [];
    }

    /// <summary>규칙서 줄: "## 영역" 머리 아래 "- **BR-###** [Cnn] 문장". 형식이 다른 줄은 규칙이 아닙니다.</summary>
    internal static List<BusinessRule> ParseBusinessRules(IEnumerable<string> lines)
    {
        List<BusinessRule> list = [];
        var area = "";
        foreach (var line in lines)
        {
            if (line.StartsWith("## ", StringComparison.Ordinal)) { area = line[3..].Trim(); continue; }
            var m = RulePattern().Match(line);
            if (m.Success) list.Add(new BusinessRule(m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value.Trim(), area));
        }
        return list;
    }

    internal static string TestStrategy(List<BusinessRule> rules, List<TestEntry> tests)
    {
        var sb = new StringBuilder("<!-- GENERATED from capstone/OrderFlow/docs/business-rules.md + 테스트 태그 — 직접 수정 금지 -->\n# OrderFlow 테스트 전략: 규칙 → 테스트\n\n| 규칙 | 장 | 내용 | 테스트 |\n|---|---|---|---|\n");
        foreach (var r in rules)
        {
            var ts = tests.Where(t => t.Prop("Rule").Contains(r.Id)).Select(t => "`" + t.Fqn[(t.Fqn.LastIndexOf('.', t.Fqn.LastIndexOf('.') - 1) + 1)..] + "`").ToList();
            sb.Append($"| {r.Id} | {r.Chapter} | {Esc(r.Text)} | {(ts.Count == 0 ? "(없음)" : string.Join("<br>", ts))} |\n");
        }
        return sb.ToString();
    }

    static ReleaseNotesFile? LoadReleaseNotes()
    {
        var path = System.IO.Path.Combine(Repo.ApiDir(), "release-notes.json");
        return File.Exists(path) ? Json.Load<ReleaseNotesFile>(path) : null;
    }

    [GeneratedRegex(@"^-\s+\*\*(BR-\d{3})\*\*\s*\[(C\d{2})\]\s*(.+)$")]
    private static partial Regex RulePattern();
}
