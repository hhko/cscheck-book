using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using CsCheckBook.Tools.Api;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Generation;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Gates;

internal sealed class LedgerFile
{
    public string? Gate { get; set; }
    public List<TestEntry> Tests { get; set; } = [];
}

internal static partial class GateCommands
{
    // ───── gate record ─────
    public static int Record(Args a)
    {
        if (a.Sub() != "record") throw new ToolException("사용법: gate record --level L --target T --results file [--promote status]");
        var level = a.Get("level") ?? throw new ToolException("--level이 필요합니다");
        var target = a.Get("target") ?? "";
        var resultsPath = a.Get("results") ?? throw new ToolException("--results가 필요합니다");
        var promote = a.Get("promote");
        return Record(level, target, promote, Json.Load<List<GateStepResult>>(resultsPath));
    }

    /// <summary>단계 결과로 판정하고, 기록, 승격(또는 회귀 강등), 원장, 생성물 갱신을 합니다. gate 실행기(GateRunCommand)가 같은 프로세스에서 부릅니다.</summary>
    internal static int Record(string level, string target, string? promote, List<GateStepResult> steps)
    {
        var s = Ssot.Load();
        var record = Decide(level, target, promote, steps, id => s.Chapter(id)?.Status, GateLog.Load());
        record.Time = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        record.Commit = Git.Head();
        record.Dirty = Git.Dirty();
        record.GatesSha256 = GatesHash();
        record.ReferenceSha256 = ReferenceHash();
        GateLog.Append(record);
        foreach (var change in record.Demote.Concat(record.Promote is null ? [] : [record.Promote]))
            SetStatus(change.Chapter, change.To);
        if (record.Result == "PASS") WriteLedger(record.Id);
        WriteLastCheck(record);
        var reloaded = Ssot.Load();
        var (outputs, _) = RenderCommand.Build(reloaded);
        foreach (var (path, content) in outputs) TextFile.Write(Repo.P(path), content);
        Console.WriteLine($"{record.Id} {level} {target} → {record.Result}" + (record.Promote is { } p ? $" ({p.Chapter} {p.From} → {p.To})" : "") + string.Concat(record.Demote.Select(x => $" (강등 {x.Chapter} {x.From} → {x.To})")));
        return record.Result == "PASS" ? 0 : 1;
    }

    /// <summary>
    /// 게이트 기록의 판정 부분입니다: 결과(단계가 모두 PASS 또는 SKIP), 승격(장 게이트, 한 단계씩), 회귀 강등, 테스트 합계, 다음 ID.
    /// statusOf는 장 ID의 현재 상태(없는 장이면 null)입니다. 파일, git과 떼어 테스트합니다.
    /// </summary>
    internal static GateRecord Decide(string level, string target, string? promote, List<GateStepResult> steps, Func<string, string?> statusOf, IEnumerable<GateRecord> log)
    {
        var pass = steps.Count > 0 && steps.All(x => x.Result is "PASS" or "SKIP");
        var record = new GateRecord
        {
            Id = GateLog.NextId(log),
            Level = level,
            Target = target,
            Result = pass ? "PASS" : "FAIL",
            Steps = steps,
            Baseline = pass && level == "stage" && target == "1",
        };
        var testCounts = steps.Where(x => x.Detail is not null).Select(x => TestSummary().Match(x.Detail!)).Where(m => m.Success).ToList();
        if (testCounts.Count > 0)
            record.Tests = new TestCounts
            {
                Total = testCounts.Sum(m => int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)),
                Passed = testCounts.Sum(m => int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)),
                Failed = testCounts.Sum(m => int.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture)),
                Skipped = testCounts.Sum(m => int.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture)),
            };
        if (pass && promote is not null && level == "chapter")
        {
            var status = statusOf(target) ?? throw new ToolException("없는 장: " + target);
            if (Ssot.Rank(promote) < 2) throw new ToolException("--promote는 verified 또는 written");
            if (Ssot.Rank(status) < Ssot.Rank(promote) - 1) { record.Result = "FAIL"; record.Steps.Add(new GateStepResult { Id = "promote", Result = "FAIL", Detail = $"{status}에서 {promote}로 건너뛸 수 없습니다" }); }
            else if (status != promote) record.Promote = new StatusChange { Chapter = target, From = status, To = promote };
        }
        // 회귀 강등: Part, 단계 게이트에서 장 단위 단계가 실패하면 verified 이상인 장을 coded로 내린다.
        foreach (var failed in steps.Where(x => x.Result == "FAIL" && x.Id.Contains(':', StringComparison.Ordinal)).ToList())
        {
            var chapterId = failed.Id[(failed.Id.IndexOf(':', StringComparison.Ordinal) + 1)..];
            if (statusOf(chapterId) is { } status && Ssot.Rank(status) >= 2 && record.Demote.All(x => x.Chapter != chapterId))
                record.Demote.Add(new StatusChange { Chapter = chapterId, From = status, To = "coded" });
        }
        return record;
    }

    internal static void SetStatus(string chapter, string status)
    {
        var path = Repo.P("ssot", "curriculum.yaml");
        TextFile.Write(path, string.Join("\n", WithStatus(File.ReadAllLines(path), chapter, status)) + "\n");
    }

    /// <summary>curriculum.yaml 줄에서 그 장 블록의 첫 status 값만 바꿉니다(뒤 주석은 둡니다). 다른 장은 건드리지 않습니다.</summary>
    internal static List<string> WithStatus(IReadOnlyList<string> source, string chapter, string status)
    {
        List<string> lines = [.. source];
        var start = lines.FindIndex(l => Regex.IsMatch(l, @"^\s*-\s*id:\s*" + Regex.Escape(chapter) + @"\s*$"));
        if (start < 0) throw new ToolException("curriculum.yaml에서 장을 찾지 못했습니다: " + chapter);
        for (var i = start + 1; i < lines.Count && !Regex.IsMatch(lines[i], @"^\s*-\s*id:\s*C\d{2}\s*$"); i++)
        {
            var m = Regex.Match(lines[i], @"^(\s*status:\s*)\S+(.*)$");
            if (!m.Success) continue;
            lines[i] = m.Groups[1].Value + status + m.Groups[2].Value;
            return lines;
        }
        throw new ToolException("curriculum.yaml의 " + chapter + "에 status 줄이 없습니다");
    }

    static void WriteLastCheck(GateRecord r)
    {
        var path = Repo.P("book", "PROGRESS.md");
        if (!File.Exists(path)) return;
        var body = new System.Text.StringBuilder($"{r.Id} {r.Level} {r.Target} **{r.Result}** ({r.Time})\n\n| 단계 | 결과 | 시간(초) |\n|---|---|---|\n");
        foreach (var x in r.Steps) body.Append($"| {x.Id} | {x.Result} | {x.Ms / 1000.0:0.0} |\n");
        if (r.Tests is { } t) body.Append($"\n테스트: 전체 {t.Total}, 통과 {t.Passed}, 실패 {t.Failed}, 건너뜀 {t.Skipped}\n");
        var text = Blocks.Replace(File.ReadAllText(path), name => name == "last-check" ? body.ToString() : null, out _);
        TextFile.Write(path, text);
    }

    [GeneratedRegex(@"total:\s*(\d+).*?succeeded:\s*(\d+).*?failed:\s*(\d+).*?skipped:\s*(\d+)", RegexOptions.Singleline)]
    private static partial Regex TestSummary();

    // ───── 테스트 원장 ─────
    public static string LedgerPath => Repo.P("book", "test-ledger.json");

    static void WriteLedger(string gateId)
    {
        var tests = Inventory.Tests(Inventory.Parse());
        TextFile.Write(LedgerPath, Json.Serialize(new LedgerFile { Gate = gateId, Tests = tests }));
    }

    public static int Ledger(Args a) => LedgerCheck(Ssot.Load()).Report("ledger", a.Has("quiet"));

    public static Diagnostics LedgerCheck(Ssot s)
    {
        var removes = s.Decisions.SelectMany(x => x.Removes).ToHashSet(StringComparer.Ordinal);
        var skips = s.Decisions.SelectMany(x => x.Skips).ToHashSet(StringComparer.Ordinal);
        var status = s.Chapters.ToDictionary(c => c.Id, c => c.Status, StringComparer.Ordinal);
        var ledger = File.Exists(LedgerPath) ? Json.Load<LedgerFile>(LedgerPath).Tests : null;
        return LedgerDiff(Inventory.Tests(Inventory.Parse()), ledger, id => status.GetValueOrDefault(id, "planned"), removes, skips);
    }

    /// <summary>
    /// 원장 비교입니다. 결정 없는 [Skip]은 늘 오류이고, verified 이상인 장에서는 결정(removes:) 없이 사라진 테스트와 새 [Explicit]가 오류,
    /// 본문 변경은 경고입니다. ledger가 null이면 원장이 아직 없다는 경고만 냅니다. 파일과 떼어 테스트합니다.
    /// </summary>
    internal static Diagnostics LedgerDiff(IReadOnlyList<TestEntry> current, IReadOnlyList<TestEntry>? ledger, Func<string, string> statusOf, IReadOnlySet<string> removes, IReadOnlySet<string> skips)
    {
        var d = new Diagnostics();
        foreach (var t in current.Where(t => t.Skip && !skips.Contains(t.Fqn)))
            d.Error(t.Fqn, "[Skip]으로 테스트를 끄려면 그 테스트를 명시한 결정(D-###의 skips:)이 필요합니다");
        if (ledger is null) { d.Warn("book/test-ledger.json", "원장이 아직 없습니다(첫 PASS 게이트가 만듭니다)"); return d; }
        // 공통 헬퍼 복사본(CsCheckBook.Common.*)은 lab마다 같은 FQN을 가지므로 프로젝트와 FQN을 함께 키로 씁니다.
        static string Key(TestEntry t) => t.Project + "|" + t.Fqn;
        var now = current.ToDictionary(Key, StringComparer.Ordinal);
        foreach (var old in ledger)
        {
            var guarded = Ssot.Rank(statusOf(old.Chapter)) >= 2;
            if (!now.TryGetValue(Key(old), out var cur))
            {
                if (guarded && !removes.Contains(old.Fqn)) d.Error(old.Fqn, $"승격된 장({old.Chapter})의 테스트가 사라졌습니다. 삭제, 이름 변경은 결정(D-###의 removes:)이 필요합니다");
                continue;
            }
            if (guarded && cur.BodySha256 != old.BodySha256) d.Warn(old.Fqn, "승격된 장의 테스트 본문이 바뀌었습니다(속성 약화가 아닌지 확인)");
            if (guarded && !old.Explicit && cur.Explicit) d.Error(old.Fqn, "승격된 장의 테스트에 [Explicit]를 새로 달아 기본 실행에서 뺐습니다");
        }
        return d;
    }

    // ───── 해시 기준선 ─────
    public static string GatesHash() => Hashing.FileSha256(Repo.P("ssot", "gates.yaml"))[..16];

    /// <summary>
    /// reference/의 upstream 소스 트리 해시입니다(D-038). 같은 커밋을 다시 받으면 같은 값이 나오도록 트리 안의 상대 경로와 내용만 씁니다.
    /// 받은 zip은 받을 때마다 바이트가 달라 넣지 않고, 어느 커밋인지는 ssot validate가 zip 주석으로 대조합니다.
    /// </summary>
    public static string? ReferenceHash() => TreeHash(Repo.P("reference", Repo.UpstreamFolder));

    internal static string? TreeHash(string dir)
    {
        if (!Directory.Exists(dir)) return null;
        var sb = new System.Text.StringBuilder();
        foreach (var f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories).Select(f => Path.GetRelativePath(dir, f).Replace('\\', '/')).Order(StringComparer.Ordinal))
            sb.Append(f).Append(' ').Append(Hashing.Sha256(File.ReadAllBytes(Path.Combine(dir, f)))).Append('\n');
        return Hashing.Sha256(sb.ToString())[..16];
    }

    public static int Reference(Args a)
    {
        if (a.Sub() == "hash") { Console.WriteLine(ReferenceHash() ?? "(reference 없음)"); return 0; }
        return ReferenceCheck().Report("reference", a.Has("quiet"));
    }

    public static Diagnostics ReferenceCheck() =>
        ReferenceVerdict(GateLog.Baseline(GateLog.Load())?.ReferenceSha256, ReferenceHash(), Ssot.LoadDecisions());

    /// <summary>
    /// reference/ 트리 해시를 1단계 기준선과 대조합니다. 다르면 upstream 갱신(scripts/upstream.ps1)을 설명하는 결정에
    /// "- reference-sha256: 현재 해시" 줄이 있을 때만 받아들입니다(D-037).
    /// </summary>
    internal static Diagnostics ReferenceVerdict(string? baseline, string? now, IEnumerable<Decision> decisions)
    {
        var d = new Diagnostics();
        if (baseline is null) d.Warn("reference", "기준선이 아직 없습니다(dotnet tasks.cs -- gate --stage 1이 기록)");
        else if (now != baseline && !(now is not null && decisions.Any(x => x.ReferenceSha256.Contains(now))))
            d.Error("reference/", $"원본이 바뀌었습니다(기준선 {baseline}, 현재 {now}). reference/는 읽기 전용입니다. upstream을 올렸다면 scripts/upstream.ps1이 출력한 '- reference-sha256: {now}' 줄을 그 결정에 적습니다");
        return d;
    }

    public static int GatesDef(Args a) => GatesHashCheck(Ssot.Load()).Report("gates hash", a.Has("quiet"));

    public static Diagnostics GatesHashCheck(Ssot s)
    {
        var d = new Diagnostics();
        var baseline = GateLog.Baseline(GateLog.Load());
        var now = GatesHash();
        if (baseline is null) { d.Warn("ssot/gates.yaml", "기준선이 아직 없습니다(dotnet tasks.cs -- gate --stage 1이 기록)"); return d; }
        if (now == baseline.GatesSha256) return d;
        if (s.Decisions.Any(x => x.GatesSha256.Contains(now))) return d;
        d.Error("ssot/gates.yaml", $"게이트 정의가 기준선({baseline.GatesSha256})과 다릅니다(현재 {now}). 변경을 설명하는 결정에 '- gates-sha256: {now}' 줄이 있어야 합니다");
        return d;
    }

    // ───── PROGRESS ─────
    public static int Progress(Args a) => ProgressCheck(a.Has("complete")).Report("progress", a.Has("quiet"));

    public static Diagnostics ProgressCheck(bool complete)
    {
        var path = Repo.P("book", "PROGRESS.md");
        if (!File.Exists(path))
        {
            var missing = new Diagnostics();
            missing.Error("book/PROGRESS.md", "파일이 없습니다");
            return missing;
        }
        var log = GateLog.Load().ToDictionary(r => r.Id, r => r.Result, StringComparer.Ordinal);
        return ProgressLines(File.ReadAllLines(path), log, Git.InHistory, complete);
    }

    /// <summary>PROGRESS 체크리스트 줄 검사: 완료 표시마다 PASS 게이트가 있고, 적힌 커밋이 HEAD 히스토리에 있는지 봅니다. 파일과 git에서 떼어 테스트합니다.</summary>
    internal static Diagnostics ProgressLines(string[] lines, IReadOnlyDictionary<string, string> gateResults, Func<string, bool> inHistory, bool complete)
    {
        var d = new Diagnostics();
        HashSet<string> ids = [with(StringComparer.Ordinal)];
        var open = 0;
        for (var i = 0; i < lines.Length; i++)
        {
            var m = TaskLine().Match(lines[i]);
            if (!m.Success) continue;
            var w = $"book/PROGRESS.md:{i + 1}";
            var id = m.Groups[2].Value;
            if (!ids.Add(id)) d.Error(w, "작업 ID 중복: " + id);
            if (m.Groups[1].Value == " ") { open++; continue; }
            var gates = GateRef().Matches(lines[i]).Select(x => x.Value).ToList();
            if (gates.Count == 0) d.Error(w, $"{id} 완료 표시에 게이트 ID(G-####)가 없습니다");
            foreach (var g in gates)
                if (!gateResults.TryGetValue(g, out var r)) d.Error(w, "gate-log에 없는 게이트: " + g);
                else if (r != "PASS") d.Error(w, $"{g}는 PASS가 아닙니다");
            foreach (Match c in CommitRef().Matches(lines[i]))
                if (!inHistory(c.Groups[1].Value)) d.Error(w, "HEAD 히스토리에 없는 커밋: " + c.Groups[1].Value);
        }
        if (complete && open > 0) d.Error("book/PROGRESS.md", $"미완료 작업 {open}개");
        return d;
    }

    // 작업 ID: 단계 번호와 두 자리 순번(S1-01) 또는 Part 번호(S2-P6).
    [GeneratedRegex(@"^\s*-\s*\[( |x)\]\s*(S\d-(?:\d{2}|P\d))\b")]
    private static partial Regex TaskLine();
    [GeneratedRegex(@"\bG-\d{4}\b")]
    private static partial Regex GateRef();
    // 커밋: "commit abc1234" 또는 괄호 첫머리 "(abc1234, G-0003)".
    [GeneratedRegex(@"(?:\bcommit\s+|\()([0-9a-f]{7,40})\b")]
    private static partial Regex CommitRef();

    // ───── 상태 하한 ─────
    public static int Status(Args a)
    {
        var s = Ssot.Load();
        var min = a.Get("min") ?? throw new ToolException("--min이 필요합니다");
        var d = new Diagnostics();
        foreach (var c in s.Chapters.Where(c => a.Get("part") is not { } p || c.Part == p))
            if (Ssot.Rank(c.Status) < Ssot.Rank(min)) d.Error(c.Id, $"상태가 {c.Status}입니다(필요: {min} 이상)");
        return d.Report($"status --min {min}");
    }

    // ───── 장 계약 ─────
    public sealed record TrxTest(string Fqn, string Outcome, Dictionary<string, List<string>> Properties);

    public static List<TrxTest> ReadTrx(string dir)
    {
        List<TrxTest> list = [];
        if (!Directory.Exists(dir)) return list;
        foreach (var file in Directory.EnumerateFiles(dir, "*.trx", SearchOption.AllDirectories))
        {
            var doc = XDocument.Load(file);
            XNamespace ns = doc.Root!.Name.Namespace;
            var outcomes = doc.Descendants(ns + "UnitTestResult").GroupBy(x => (string?)x.Attribute("testId") ?? "").ToDictionary(g => g.Key, g => g.Select(x => (string?)x.Attribute("outcome") ?? "").ToList());
            foreach (var def in doc.Descendants(ns + "UnitTest"))
            {
                var method = def.Element(ns + "TestMethod");
                if (method is null) continue;
                var name = ((string?)method.Attribute("name") ?? "").Split('(')[0];
                var fqn = (string?)method.Attribute("className") + "." + name;
                Dictionary<string, List<string>> props = [with(StringComparer.Ordinal)];
                foreach (var p in def.Descendants(ns + "Property"))
                {
                    var key = (string?)p.Element(ns + "Key") ?? "";
                    if (!props.TryGetValue(key, out var v)) props[key] = v = [];
                    v.Add((string?)p.Element(ns + "Value") ?? "");
                }
                foreach (var outcome in outcomes.GetValueOrDefault((string?)def.Attribute("id") ?? "", []))
                    list.Add(new TrxTest(fqn, outcome, props));
            }
        }
        return list;
    }

    public static int Contract(Args a)
    {
        var chapter = a.Sub();
        var trx = a.Get("trx") ?? throw new ToolException("--trx 폴더가 필요합니다");
        return ContractCheck(Ssot.Load(), chapter, trx).Report("contract " + chapter, a.Has("quiet"));
    }

    public static Diagnostics ContractCheck(Ssot s, string chapterId, string trxDir)
    {
        var d = new Diagnostics();
        var c = s.Chapter(chapterId) ?? throw new ToolException("없는 장: " + chapterId);
        var results = ReadTrx(trxDir);
        if (results.Count == 0) { d.Error(chapterId, "TRX 결과가 없습니다: " + trxDir); return d; }
        var passed = PassedResults(d, results);
        bool Passed(string fqn) => passed.Any(p => p.Fqn == fqn);
        var inventory = Inventory.Tests(Inventory.Parse(c.Project)).Where(t => t.Chapter == c.Id).ToList();

        foreach (var o in c.Objectives)
            RequireTagged(d, passed, "Objective", o.Id, "이 목표 태그([Property(\"Objective\", \"" + o.Id + "\")])가 달린 통과 테스트가 없습니다");

        foreach (var e in s.Exercises.Exercises.Where(e => e.Chapter == c.Id))
        {
            if (e.Stub is null || e.Solution is null) { d.Error(e.Id, "stub, solution FQN이 exercises.yaml에 없습니다"); continue; }
            var stub = inventory.FirstOrDefault(t => t.Fqn == e.Stub);
            if (stub is null || !stub.Explicit) d.Error(e.Id, "[Explicit] 스텁이 없습니다: " + e.Stub);
            if (!Passed(e.Solution)) d.Error(e.Id, "정답이 통과하지 않았습니다: " + e.Solution);
            var solution = inventory.FirstOrDefault(t => t.Fqn == e.Solution);
            var body = solution is null ? "" : File.ReadAllText(Repo.P(solution.File));
            var rule = e.Type switch { "B" => "ShouldFail", "D" => "MutantAssert", "E" => "SpecAssert", _ => null };
            if (rule is not null && !body.Contains(rule, StringComparison.Ordinal)) d.Error(e.Id, $"{e.Type} 유형 정답은 {rule}로 검증해야 합니다");
            if (e.Type == "B" && string.IsNullOrEmpty(e.ExpectedCounterexample)) d.Error(e.Id, "B 유형은 expected_counterexample이 필요합니다");
        }

        foreach (var q in s.Qa.Items.Where(q => q.Chapter == c.Id && q.Claim))
        {
            if (q.BackedBy is null) { d.Error(q.Id, "사실 주장(claim)에 backed_by가 없습니다"); continue; }
            RequireBacked(d, passed, "Qa", q.Id, q.BackedBy, "뒷받침 테스트가 통과하지 않았습니다: " + q.BackedBy, $"뒷받침 테스트에 [Property(\"Qa\", \"{q.Id}\")]가 없습니다");
        }

        var code = string.Join("\n", Inventory.SourceFiles(c.Project).Select(File.ReadAllText));
        foreach (var x in s.Suts.Suts.Where(x => x.Chapter == c.Id))
        {
            var typeName = x.Type[(x.Type.LastIndexOf('.') + 1)..].Split('<')[0];
            if (!Regex.IsMatch(code, @"\b(class|record|struct|interface)\s+" + Regex.Escape(typeName) + @"\b")) d.Error(x.Id, "SUT 타입이 없습니다: " + x.Type);
            foreach (var v in x.Variants.Where(v => v.Kind == "bug"))
                if (v.CaughtBy is null || !Passed(v.CaughtBy)) d.Error(x.Id, $"버그 변형 {v.Name}을 잡는 통과 테스트가 없습니다: {v.CaughtBy}");
        }

        foreach (var p in s.Practices.Practices.Where(p => p.Chapter == c.Id && p.Verify == "test"))
        {
            if (p.Demos.Count == 0) d.Error(p.Id, "시연 테스트가 없습니다");
            foreach (var demo in p.Demos)
                RequireBacked(d, passed, "Practice", p.Id, demo, "시연 테스트가 통과하지 않았습니다: " + demo, $"시연 테스트에 [Property(\"Practice\", \"{p.Id}\")]가 없습니다: {demo}");
        }

        var (coverage, _) = CoverageCommand.Compute(s, false, false);
        if (coverage.ByChapter.TryGetValue(c.Id, out var st))
            foreach (var k in st.MissingClaims) d.Error(c.Id, "목표가 주장한 API를 장 코드가 쓰지 않습니다(usage 갱신 필요?): " + k);

        if (c.IsCapstone)
            foreach (var r in RenderCommand.LoadBusinessRules().Where(r => r.Chapter == c.Id))
                RequireTagged(d, passed, "Rule", r.Id, "이 규칙을 검증하는 통과 테스트([Property(\"Rule\", \"" + r.Id + "\")])가 없습니다");

        Console.WriteLine($"  {c.Id}: 통과 테스트 {passed.Count}개, 목표 {c.Objectives.Count}개, 과제 {s.Exercises.Exercises.Count(e => e.Chapter == c.Id)}개");
        return d;
    }

    /// <summary>TRX 결과 중 통과(Passed)만 돌려주고, 통과도 미실행(NotExecuted, [Explicit])도 아닌 결과는 오류로 남깁니다.</summary>
    internal static List<TrxTest> PassedResults(Diagnostics d, IReadOnlyList<TrxTest> results)
    {
        foreach (var f in results.Where(r => r.Outcome is not ("Passed" or "NotExecuted"))) d.Error(f.Fqn, "테스트 결과: " + f.Outcome);
        return [.. results.Where(r => r.Outcome == "Passed")];
    }

    /// <summary>key 속성에 id가 달린 통과 테스트가 하나 이상 있어야 합니다(목표, 업무 규칙).</summary>
    internal static void RequireTagged(Diagnostics d, IReadOnlyList<TrxTest> passed, string key, string id, string missing)
    {
        if (!passed.Any(p => p.Properties.GetValueOrDefault(key, []).Contains(id))) d.Error(id, missing);
    }

    /// <summary>지목한 테스트(fqn)가 통과했고 key 속성에 id가 달려 있어야 합니다(문답의 Fact 테스트, 모범 사례 시연).</summary>
    internal static void RequireBacked(Diagnostics d, IReadOnlyList<TrxTest> passed, string key, string id, string fqn, string notPassed, string untagged)
    {
        var t = passed.FirstOrDefault(p => p.Fqn == fqn);
        if (t is null) d.Error(id, notPassed);
        else if (!t.Properties.GetValueOrDefault(key, []).Contains(id)) d.Error(id, untagged);
    }
}
