using System.Text.RegularExpressions;
using CsCheckBook.Tools.Api;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Gates;
using CsCheckBook.Tools.Sources;

namespace CsCheckBook.Tools.Model;

internal static partial class ValidateCommand
{
    public static int Run(Args a)
    {
        if (a.Sub() == "schema") return SchemaCommand.Run();
        if (a.Sub() != "validate") throw new ToolException("사용법: ssot validate | ssot schema");
        var d = Validate(Ssot.Load());
        return d.Report("ssot validate", a.Has("quiet"));
    }

    static readonly string[] ExerciseTypes = ["A", "B", "C", "D", "E"];
    static readonly string[] TermCategories = ["pbt-core", "cscheck", "generators", "stats", "stateful", "concurrency", "performance", "regression", "spec", "dotnet", "testing", "book"];
    static readonly string[] ReleaseKinds = ["added", "improved", "fixed", "breaking", "removed", "docs", "internal"];
    static readonly string[] ScopeReasons = ["obsolete-error", "compiler-generated", "object-member", "net11-only", "mechanical", "internal-detail"];
    static readonly string[] SutKinds = ["correct", "bug", "mutant"];

    public static Diagnostics Validate(Ssot s)
    {
        var d = new Diagnostics();
        var manifest = LoadManifest(d);
        var families = manifest?.Families.Select(f => f.Key).ToHashSet(StringComparer.Ordinal) ?? [];
        var releaseIds = LoadReleaseIds();
        // 장 ID가 중복되어도 멈추지 않고 아래 Unique가 "ID 중복"으로 보고하도록 첫 항목만 씁니다.
        var chapters = s.Chapters.GroupBy(c => c.Id, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var chapterIndex = s.Curriculum.Chapters.Select((c, i) => (c.Id, i)).GroupBy(x => x.Id, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().i, StringComparer.Ordinal);
        var terms = s.Glossary.Terms.Select(t => t.Id).ToHashSet(StringComparer.Ordinal);
        var sources = s.Sources.Sources.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        var objectives = s.Chapters.SelectMany(c => c.Objectives.Select(o => (o.Id, c.Id))).ToList();
        var objectiveSet = objectives.Select(o => o.Item1).ToHashSet(StringComparer.Ordinal);
        var suts = s.Suts.Suts.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);

        void Unique(string file, IEnumerable<string> ids)
        {
            foreach (var g in ids.GroupBy(x => x).Where(g => g.Count() > 1)) d.Error(file, "ID 중복: " + g.Key);
        }
        void Api(string where, IEnumerable<string> keys)
        {
            if (manifest is null) return;
            foreach (var k in keys) if (!families.Contains(k)) d.Error(where, "manifest에 없는 API 패밀리: " + k);
        }
        void Terms(string where, IEnumerable<string> ids) { foreach (var t in ids) if (!terms.Contains(t)) d.Error(where, "용어집에 없는 용어: " + t); }
        void Sources(string where, IEnumerable<string> ids) { foreach (var x in ids) if (!sources.Contains(x)) d.Error(where, "sources에 없는 출처: " + x); }
        void ChapterRef(string where, string id) { if (!chapters.ContainsKey(id)) d.Error(where, "목차에 없는 장: " + id); }

        // curriculum
        const string cf = "ssot/curriculum.yaml";
        Unique(cf, s.Curriculum.Parts.Select(p => p.Id));
        Unique(cf, s.Chapters.Select(c => c.Id));
        Unique(cf, objectives.Select(o => o.Item1));
        var parts = s.Curriculum.Parts.Select(p => p.Id).ToHashSet(StringComparer.Ordinal);
        var expected = 0;
        var gateStatus = GateLog.StatusByGates(GateLog.Load());
        foreach (var c in s.Chapters)
        {
            var w = cf + " " + c.Id;
            if (c.Id != "C" + expected.ToString("00", System.Globalization.CultureInfo.InvariantCulture)) d.Error(w, $"장 ID는 C00부터 차례대로여야 합니다(기대 C{expected:00})");
            expected++;
            if (!parts.Contains(c.Part)) d.Error(w, "없는 Part: " + c.Part);
            if (!SlugPattern().IsMatch(c.Slug)) d.Error(w, "slug 형식(kebab-case) 위반: " + c.Slug);
            if (c.Title.Length == 0 || c.Purpose.Length == 0 || c.Background.Length == 0) d.Error(w, "title, purpose, background는 비울 수 없습니다");
            var expectedProject = c.IsCapstone ? s.Layout.Capstone.Dir : s.Layout.Lab.Root + "/" + c.Id + "-" + c.Slug;
            if (c.Project != expectedProject) d.Error(w, $"project 경로는 {expectedProject} 이어야 합니다");
            if (!c.IsCapstone && Ssot.Rank(c.Status) >= 1 && !Directory.Exists(Repo.P(c.Project))) d.Error(w, "project 폴더가 없습니다(scaffold 필요): " + c.Project);
            foreach (var h in c.Helpers) if (!File.Exists(Repo.P("ssot", "templates", "lab", "Common", h + ".cs"))) d.Error(w, "템플릿에 없는 헬퍼: " + h);
            foreach (var p in c.Prerequisites)
                if (!chapterIndex.TryGetValue(p, out var pi)) d.Error(w, "없는 선수 장: " + p);
                else if (pi >= chapterIndex[c.Id]) d.Error(w, "선수 장은 앞 장이어야 합니다: " + p);
            if (c.Objectives.Count == 0) d.Error(w, "학습목표가 없습니다");
            var oi = 1;
            foreach (var o in c.Objectives)
            {
                if (o.Id != c.Id + "-O" + oi) d.Error(w, $"목표 ID는 {c.Id}-O1부터 차례대로여야 합니다: {o.Id}");
                oi++;
                if (o.Text.Length == 0) d.Error(w + " " + o.Id, "목표 문장이 비었습니다");
                Api(w + " " + o.Id, o.Api);
            }
            Terms(w, c.Terms);
            Sources(w, c.Sources);
            foreach (var r in c.Releases) if (releaseIds is not null && !releaseIds.Contains(r)) d.Error(w, "release-notes에 없는 항목: " + r);
            if (Ssot.Rank(c.Status) < 0) d.Error(w, "알 수 없는 status: " + c.Status);
            gateStatus.TryGetValue(c.Id, out var gs);
            if (gs is not null && gs != c.Status) d.Error(w, $"status({c.Status})가 게이트 기록({gs})과 다릅니다. 상태는 dotnet tasks.cs -- gate만 바꿉니다");
            if (gs is null && Ssot.Rank(c.Status) >= 2) d.Error(w, $"status {c.Status}를 뒷받침하는 게이트 기록이 없습니다. 상태는 dotnet tasks.cs -- gate --chapter {c.Id} --promote 로만 올립니다");
        }
        foreach (var p in s.Curriculum.Paths) foreach (var c in p.Chapters) ChapterRef(cf + " path " + p.Id, c);
        if (s.Curriculum.TemplateSections.Count == 0) d.Error(cf, "template_sections가 비었습니다");

        // glossary
        const string gf = "ssot/glossary.yaml";
        Unique(gf, s.Glossary.Terms.Select(t => t.Id));
        Dictionary<string, string> allForms = [with(StringComparer.Ordinal)];
        foreach (var t in s.Glossary.Terms)
        {
            var w = gf + " " + t.Id;
            if (!TermPattern().IsMatch(t.Id)) d.Error(w, "용어 ID 형식은 t:kebab-case");
            if (t.Ko.Length == 0 || t.En.Length == 0 || t.Definition.Length == 0) d.Error(w, "ko, en, definition은 비울 수 없습니다");
            if (!TermCategories.Contains(t.Category)) d.Error(w, "알 수 없는 category: " + t.Category);
            if (t.IntroducedIn.Length > 0) ChapterRef(w, t.IntroducedIn);
            if (t.FirstUse.Length > 0 && !t.FirstUse.Contains(t.Ko, StringComparison.Ordinal)) d.Error(w, "first_use에 ko 표기가 들어 있어야 합니다");
            foreach (var f in t.Forbidden)
            {
                if (f == t.Ko || t.Allowed.Contains(f)) d.Error(w, "금지 이형이 선호, 허용 표기와 같습니다: " + f);
                if (allForms.TryGetValue(f, out var other) && other != t.Id) d.Warn(w, $"금지 이형 '{f}'이 {other}에도 있습니다");
                allForms[f] = t.Id;
            }
            Terms(w, t.Related);
            Api(w, t.Api);
            Sources(w, t.Sources);
        }
        foreach (var c in s.Chapters)
            foreach (var t in c.Terms)
            {
                var def = s.Glossary.Terms.FirstOrDefault(x => x.Id == t);
                if (def is not null && def.IntroducedIn.Length > 0 && def.IntroducedIn != c.Id)
                    d.Error(cf + " " + c.Id, $"{t}의 도입 장은 {def.IntroducedIn}입니다(장 terms는 그 장에서 처음 도입하는 용어만)");
            }
        foreach (var t in s.Glossary.Terms.Where(t => t.IntroducedIn.Length > 0))
            if (chapters.TryGetValue(t.IntroducedIn, out var intro) && !intro.Terms.Contains(t.Id))
                d.Error(gf + " " + t.Id, $"도입 장 {t.IntroducedIn}의 terms에 이 용어가 없습니다");

        // exercises
        const string ef = "ssot/exercises.yaml";
        Unique(ef, s.Exercises.Exercises.Select(e => e.Id));
        foreach (var e in s.Exercises.Exercises)
        {
            var w = ef + " " + e.Id;
            if (!ExercisePattern().IsMatch(e.Id) || !e.Id.StartsWith(e.Chapter + "-", StringComparison.Ordinal)) d.Error(w, "과제 ID 형식은 Cnn-Ek 이고 장과 일치해야 합니다");
            ChapterRef(w, e.Chapter);
            if (!ExerciseTypes.Contains(e.Type)) d.Error(w, "유형은 A~E: " + e.Type);
            if (e.Difficulty is < 1 or > 3) d.Error(w, "난이도는 1~3");
            foreach (var o in e.Objectives) if (!o.StartsWith(e.Chapter + "-", StringComparison.Ordinal) || !objectiveSet.Contains(o)) d.Error(w, "그 장에 없는 목표: " + o);
            if (e.Sut is not null && !suts.Contains(e.Sut)) d.Error(w, "sut-catalog에 없는 SUT: " + e.Sut);
            var ch = chapters.GetValueOrDefault(e.Chapter);
            if (ch is not null && Ssot.Rank(ch.Status) >= 2 && (e.Stub is null || e.Solution is null)) d.Error(w, "verified 장의 과제는 stub, solution FQN이 있어야 합니다");
            if (e.Stub is not null && ch is not null && !ch.IsCapstone && !e.Stub.StartsWith(ch.Namespace + ".Exercises.", StringComparison.Ordinal)) d.Error(w, "stub은 " + ch.Namespace + ".Exercises 네임스페이스여야 합니다");
            if (e.Solution is not null && ch is not null && !ch.IsCapstone && !e.Solution.StartsWith(ch.Namespace + ".Solutions.", StringComparison.Ordinal)) d.Error(w, "solution은 " + ch.Namespace + ".Solutions 네임스페이스여야 합니다");
            if (e.Type == "B" && ch is not null && Ssot.Rank(ch.Status) >= 2 && string.IsNullOrEmpty(e.ExpectedCounterexample)) d.Error(w, "B 유형은 expected_counterexample이 필요합니다");
            if (e.Type == "D" && ch is not null && Ssot.Rank(ch.Status) >= 2 && e.Mutants.Count == 0) d.Error(w, "D 유형은 mutants 목록이 필요합니다");
        }

        // qa
        const string qf = "ssot/qa.yaml";
        Unique(qf, s.Qa.Items.Select(q => q.Id));
        foreach (var q in s.Qa.Items)
        {
            var w = qf + " " + q.Id;
            ChapterRef(w, q.Chapter);
            var kindLetter = q.Kind switch { "qa" => "Q", "faq" => "F", _ => "?" };
            if (kindLetter == "?") d.Error(w, "kind는 qa 또는 faq");
            if (!q.Id.StartsWith(q.Chapter + "-" + kindLetter, StringComparison.Ordinal)) d.Error(w, $"ID는 {q.Chapter}-{kindLetter}n 형식이어야 합니다");
            if (q.Question.Length == 0) d.Error(w, "question이 비었습니다");
            var ch = chapters.GetValueOrDefault(q.Chapter);
            if (ch is not null && Ssot.Rank(ch.Status) >= 2)
            {
                if (q.Answer.Length == 0) d.Error(w, "verified 장의 문답은 answer가 있어야 합니다");
                if (q.Claim && q.BackedBy is null) d.Error(w, "claim: true 이면 backed_by(Fact 테스트 FQN)가 필요합니다");
            }
            Terms(w, q.Terms);
            Api(w, q.Api);
        }

        // sut-catalog
        const string sf = "ssot/sut-catalog.yaml";
        Unique(sf, s.Suts.Suts.Select(x => x.Id));
        foreach (var x in s.Suts.Suts)
        {
            var w = sf + " " + x.Id;
            if (!x.Id.StartsWith("sut:", StringComparison.Ordinal)) d.Error(w, "SUT ID는 sut:kebab");
            ChapterRef(w, x.Chapter);
            foreach (var v in x.Variants) if (!SutKinds.Contains(v.Kind)) d.Error(w, "variant kind는 correct|bug|mutant: " + v.Kind);
            var ch = chapters.GetValueOrDefault(x.Chapter);
            if (ch is not null && Ssot.Rank(ch.Status) >= 2)
                foreach (var v in x.Variants.Where(v => v.Kind == "bug" && v.CaughtBy is null)) d.Error(w, "verified 장의 버그 변형은 caught_by(정답 테스트 FQN)가 필요합니다: " + v.Name);
        }

        // sources
        const string srf = "ssot/sources.yaml";
        var packageVersion = SourcesCommand.PackageVersion(Repo.P("Directory.Packages.props"));
        SourcesCommand.UpstreamRules(s.Sources.Upstream, packageVersion, SourcesCommand.ZipComment(Repo.P("reference", Repo.UpstreamZip)), d,
            SourcesCommand.NuspecCommit(NuGet.GlobalPackagesRoot, packageVersion));
        Unique(srf, s.Sources.Sources.Select(x => x.Id));
        foreach (var x in s.Sources.Sources)
        {
            var w = srf + " " + x.Id;
            if (!x.Id.StartsWith("src:", StringComparison.Ordinal)) d.Error(w, "출처 ID는 src:kebab");
            var path = Repo.P("reference", Repo.UpstreamFolder, x.Path);
            if (!File.Exists(path)) { d.Error(w, "reference에 없는 파일: " + x.Path); continue; }
            if (x.Sha256 is null) d.Error(w, "sha256이 없습니다(tool sources rehash)");
            else if (SourcesCommand.Hash(x) is { } h && h != x.Sha256) d.Error(w, "내용 해시가 다릅니다(upstream 드리프트 또는 줄 범위 변경). tool sources drift로 확인하세요");
        }

        // release-map
        const string rf = "ssot/release-map.yaml";
        Unique(rf, s.ReleaseMap.Items.Select(x => x.Rel));
        foreach (var x in s.ReleaseMap.Items)
        {
            var w = rf + " " + x.Rel;
            if (releaseIds is not null && !releaseIds.Contains(x.Rel)) d.Error(w, "release-notes에 없는 항목");
            if (!ReleaseKinds.Contains(x.Kind)) d.Error(w, "알 수 없는 kind: " + x.Kind);
            foreach (var c in x.Chapters) ChapterRef(w, c);
            Api(w, x.Api);
            if (x.Kind is "breaking" or "removed" && x.Chapters.Count == 0) d.Error(w, "브레이킹, 제거 항목은 장에 매핑되어야 합니다");
        }
        if (releaseIds is not null)
        {
            var mapped = s.ReleaseMap.Items.Select(x => x.Rel).ToHashSet(StringComparer.Ordinal);
            foreach (var r in releaseIds.Where(r => r.StartsWith("rel:5.0.", StringComparison.Ordinal) && !r[..r.IndexOf('#')].Contains('-') && !mapped.Contains(r)))
                d.Error(rf, "5.0.x 릴리스 항목이 매핑되지 않았습니다: " + r);
        }

        // practices
        const string pf = "ssot/practices.yaml";
        Unique(pf, s.Practices.Practices.Select(x => x.Id));
        foreach (var x in s.Practices.Practices)
        {
            var w = pf + " " + x.Id;
            if (!PracticePattern().IsMatch(x.Id)) d.Error(w, "ID 형식은 BP-### 또는 AP-###");
            ChapterRef(w, x.Chapter);
            if (x.Verify is not ("test" or "process")) d.Error(w, "verify는 test 또는 process");
            if (x.Verify == "process" && x.Sources.Count == 0) d.Error(w, "process 항목은 출처가 있어야 합니다");
            var ch = chapters.GetValueOrDefault(x.Chapter);
            if (x.Verify == "test" && ch is not null && Ssot.Rank(ch.Status) >= 2 && x.Demos.Count == 0) d.Error(w, "verified 장의 test 항목은 demos(시연 테스트 FQN)가 필요합니다");
            if (x.Id.StartsWith("AP-", StringComparison.Ordinal) && x.Verify == "test" && ch is not null && Ssot.Rank(ch.Status) >= 2 && x.Demos.Count < 2) d.Error(w, "안티패턴 시연은 문제 재현과 고친 버전 2개 이상이어야 합니다");
            Sources(w, x.Sources);
            Terms(w, x.Terms);
        }

        // api-scope
        const string af = "ssot/api-scope.yaml";
        foreach (var r in s.ApiScope.Rules)
        {
            var w = af + " rule " + r.Id;
            if (!ScopeReasons.Contains(r.Reason)) d.Error(w, "알 수 없는 reason: " + r.Reason);
            try { _ = new Regex(r.Pattern); } catch (ArgumentException e) { d.Error(w, "잘못된 정규식: " + e.Message); }
            Api(w, r.Except);
            foreach (var k in r.Kinds)
                if (manifest is not null && !manifest.Families.Any(f => f.Kind == k)) d.Error(w, "알 수 없는 kind: " + k);
            if (manifest is not null && r.Pattern.Length > 0)
            {
                Regex re;
                try { re = new Regex(r.Pattern); } catch (ArgumentException) { continue; }
                foreach (var f in manifest.Families.Where(f => re.IsMatch(f.Key) && (r.Kinds.Count == 0 || r.Kinds.Contains(f.Kind)) && !r.Except.Contains(f.Key)))
                    if (s.Chapters.Any(c => c.Objectives.Any(o => o.Api.Contains(f.Key)))) d.Error(w, "규칙이 목차 목표의 패밀리를 제외합니다: " + f.Key);
            }
        }
        foreach (var f in s.ApiScope.Families)
        {
            var w = af + " " + f.Key;
            if (!ScopeReasons.Contains(f.Reason)) d.Error(w, "알 수 없는 reason: " + f.Reason);
            if (f.Note.Length == 0) d.Error(w, "제외 사유 note가 필요합니다");
            Api(w, [f.Key]);
        }
        var planned = s.Chapters.SelectMany(c => c.Objectives.SelectMany(o => o.Api)).ToHashSet(StringComparer.Ordinal);
        foreach (var f in s.ApiScope.Families.Where(f => planned.Contains(f.Key))) d.Error(af + " " + f.Key, "제외한 패밀리가 목차 목표에도 있습니다");

        LayoutRules(d, s);

        // gates
        const string gtf = "ssot/gates.yaml";
        Unique(gtf, s.Gates.Levels.Select(l => l.Id));
        var levelIds = s.Gates.Levels.Select(l => l.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var l in s.Gates.Levels)
        {
            foreach (var inc in l.Includes) if (!levelIds.Contains(inc)) d.Error(gtf + " " + l.Id, "없는 수준을 포함: " + inc);
            Unique(gtf + " " + l.Id, l.Steps.Select(x => x.Id));
            foreach (var st in l.Steps) if (st.Run != "tool") d.Error(gtf + " " + l.Id + "." + st.Id, "run은 tool만 씁니다(D-045)");
        }

        // decisions
        Unique("ssot/decisions.md", s.Decisions.Select(x => x.Id));
        for (var i = 0; i < s.Decisions.Count; i++)
            if (s.Decisions[i].Id != "D-" + (i + 1).ToString("000", System.Globalization.CultureInfo.InvariantCulture)) d.Error("ssot/decisions.md", "결정 ID는 D-001부터 차례대로여야 합니다: " + s.Decisions[i].Id);

        ClaudeMd(d);
        return d;
    }

    /// <summary>
    /// layout.yaml(D-043): 값이 비지 않았는지, 경로 형식, 실무 예제 경로가 capstone.dir 아래인지, 파일이 실제로 있는지, lab 폴더 구성이 맞는지 봅니다.
    /// 실무 예제 경로는 실무 예제 장이 하나라도 coded 이상일 때만 존재를 요구합니다. test_strategy는 render가 만드는 파일이라 존재를 보지 않습니다.
    /// </summary>
    internal static void LayoutRules(Diagnostics d, Ssot s)
    {
        const string lf = "ssot/layout.yaml";
        var l = s.Layout;
        var cap = l.Capstone;
        List<(string Key, string Path, bool MustExist)> paths =
        [
            ("solution", l.Solution, true),
            ("lab.root", l.Lab.Root, false),
            ("tools.project", l.Tools.Project, true),
            ("tools.tests", l.Tools.Tests, true),
        ];
        var capstoneUsed = s.Chapters.Any(c => c.IsCapstone && Ssot.Rank(c.Status) >= 1);
        foreach (var (key, path) in new[] { ("capstone.solution", cap.Solution), ("capstone.tests", cap.Tests), ("capstone.learning", cap.Learning),
                     ("capstone.testing", cap.Testing), ("capstone.business_rules", cap.BusinessRules), ("capstone.test_strategy", cap.TestStrategy) })
        {
            paths.Add((key, path, capstoneUsed && key != "capstone.test_strategy"));
            if (path.Length > 0 && !path.StartsWith(cap.Dir + "/", StringComparison.Ordinal)) d.Error(lf + " " + key, $"capstone.dir({cap.Dir}) 아래 경로여야 합니다: {path}");
        }
        paths.Add(("capstone.dir", cap.Dir, false));
        foreach (var (key, path, mustExist) in paths)
        {
            if (path.Length == 0) { d.Error(lf + " " + key, "값이 비어 있습니다"); continue; }
            if (path.Contains('\\') || path.StartsWith('/') || path.EndsWith('/') || path.Split('/').Any(x => x is "" or "." or ".."))
                d.Error(lf + " " + key, "저장소 루트 기준 상대 경로를 /로 씁니다(앞뒤 /, ., .. 금지): " + path);
            else if (mustExist && !File.Exists(Repo.P(path))) d.Error(lf + " " + key, "파일이 없습니다: " + path);
        }
        if (l.Lab.Root.Length > 0 && !Directory.Exists(Repo.P(l.Lab.Root)) && s.Chapters.Any(c => !c.IsCapstone && Ssot.Rank(c.Status) >= 1))
            d.Error(lf + " lab.root", "폴더가 없습니다: " + l.Lab.Root);
        if (cap.Dir.Length > 0 && capstoneUsed && !Directory.Exists(Repo.P(cap.Dir))) d.Error(lf + " capstone.dir", "폴더가 없습니다: " + cap.Dir);
        if (l.Lab.Folders.Count == 0) d.Error(lf + " lab.folders", "값이 비어 있습니다");
        if (l.Lab.TestKinds.Count == 0) d.Error(lf + " lab.test_kinds", "값이 비어 있습니다");
        foreach (var g in l.Lab.Folders.Concat(l.Lab.TestKinds.Select(k => "test_kinds:" + k)).GroupBy(x => x, StringComparer.Ordinal).Where(g => g.Count() > 1))
            d.Error(lf + " lab", "중복: " + g.Key);
        foreach (var k in l.Lab.TestKinds.Where(k => !l.Lab.Folders.Contains(k))) d.Error(lf + " lab.test_kinds", "lab.folders에 없는 폴더: " + k);
    }

    static ApiManifest? LoadManifest(Diagnostics d)
    {
        var path = System.IO.Path.Combine(Repo.ApiDir(), "manifest.json");
        if (File.Exists(path)) return Json.Load<ApiManifest>(path);
        d.Error("api", "manifest.json이 없습니다(.\\scripts\\api.ps1 -Refresh)");
        return null;
    }

    static HashSet<string>? LoadReleaseIds()
    {
        var path = System.IO.Path.Combine(Repo.ApiDir(), "release-notes.json");
        if (!File.Exists(path)) return null;
        return Json.Load<ReleaseNotesFile>(path).Versions.SelectMany(v => v.Items.Select(i => i.Id)).ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>CLAUDE.md에 백틱으로 적힌 저장소 경로가 실제로 있는지 확인한다.</summary>
    static void ClaudeMd(Diagnostics d)
    {
        var path = Repo.P("CLAUDE.md");
        if (!File.Exists(path)) { d.Error("CLAUDE.md", "파일이 없습니다"); return; }
        var lines = File.ReadAllLines(path);
        if (lines.Length > 150) d.Error("CLAUDE.md", $"150줄 이하로 유지합니다(현재 {lines.Length}줄)");
        for (var i = 0; i < lines.Length; i++)
            foreach (Match m in CodeSpan().Matches(lines[i]))
            {
                var token = m.Groups[1].Value.Trim();
                var candidate = token.Split(' ')[0].Replace('\\', '/');
                if (candidate.StartsWith(".\\", StringComparison.Ordinal) || candidate.StartsWith("./", StringComparison.Ordinal)) candidate = candidate[2..];
                if (!PathLike().IsMatch(candidate) || candidate.Contains('<') || candidate.Contains('*') || candidate.Contains("Cnn", StringComparison.Ordinal) || candidate.Contains("{", StringComparison.Ordinal)) continue;
                if (!File.Exists(Repo.P(candidate)) && !Directory.Exists(Repo.P(candidate.TrimEnd('/'))))
                    d.Error($"CLAUDE.md:{i + 1}", "없는 경로: " + candidate);
            }
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex SlugPattern();
    [GeneratedRegex("^t:[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex TermPattern();
    [GeneratedRegex("^C\\d{2}-E\\d+$")]
    private static partial Regex ExercisePattern();
    [GeneratedRegex("^(BP|AP)-\\d{3}$")]
    private static partial Regex PracticePattern();
    [GeneratedRegex("`([^`]+)`")]
    private static partial Regex CodeSpan();
    [GeneratedRegex(@"^(ssot|book|labs|capstone|scripts|tools|api)(/[A-Za-z0-9._-]+)*/?$|^(CLAUDE\.md|global\.json|Directory\.(Build|Packages)\.props|CsCheckBook\.slnx|\.editorconfig)$")]
    private static partial Regex PathLike();
}
