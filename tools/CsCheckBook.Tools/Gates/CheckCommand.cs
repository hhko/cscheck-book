using System.Diagnostics;
using CsCheckBook.Tools.Api;
using CsCheckBook.Tools.Content;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Generation;
using CsCheckBook.Tools.Model;
using CsCheckBook.Tools.Policy;
using CsCheckBook.Tools.Sources;

namespace CsCheckBook.Tools.Gates;

/// <summary>검사 묶음. --summary는 표와 지표만, --all은 최종 판정용 전체 검사.</summary>
internal static class CheckCommand
{
    public static int Run(Args a)
    {
        var s = Ssot.Load();
        var log = GateLog.Load();
        var stage = RenderCommand.CurrentStage(log);
        List<(string Name, Func<Diagnostics> Run)> checks =
        [
            ("ssot validate", () => ValidateCommand.Validate(s)),
            ("scaffold --verify", () => ScaffoldCommand.Verify(s)),
            ("render --verify", () => RenderVerify(s)),
            ("terms", () => TermsCommand.Lint(s, null, null, false)),
            ("sources drift", () => SourcesCommand.Drift(s)),
            ("ledger", () => GateCommands.LedgerCheck(s)),
            ("reference", GateCommands.ReferenceCheck),
            ("gates hash", () => GateCommands.GatesHashCheck(s)),
            ("progress", () => GateCommands.ProgressCheck(a.Has("all") && stage == "완료")),
            ("rules", BookCommands.RulesCheck),
            ("csharp", () => CSharpLintCommand.Check(CSharpLintCommand.AllFiles())),
            ("encoding", EncodingCommand.Check),
            ("scripts", ScriptsCommand.Check),
            ("usage --verify", () => UsageCommand.Verify(s)),
            ("coverage --verify", () => CoverageCommand.Verify(s)),
        ];
        var plannedOnly = stage is "1단계" || !a.Has("all");
        checks.Add((plannedOnly ? "coverage --planned" : "coverage", () => CoverageCommand.Compute(s, plannedOnly, true).Item2));
        if (a.Has("all"))
        {
            checks.Add(("terms --strict(written)", () => TermsCommand.Lint(s, null, [.. s.Chapters.Where(c => c.Status == "written").Select(c => c.Id)], true)));
            checks.Add(("verify-book", () => BookCommands.Verify(s, [.. s.Chapters.Where(c => c.Status == "written")], appendix: stage is "4단계" or "완료")));
        }
        Console.WriteLine($"| 검사 | 결과 | 오류 | 경고 | 시간(초) |\n|---|---|---|---|---|");
        var failed = 0;
        List<string> details = [];
        foreach (var (name, run) in checks)
        {
            var sw = Stopwatch.StartNew();
            Diagnostics d;
            try { d = run(); }
            catch (ToolException e) { d = new Diagnostics(); d.Error(name, e.Message); }
            sw.Stop();
            if (d.Errors.Count > 0) { failed++; details.AddRange(d.Errors.Take(10).Select(e => $"  [{name}] {e}")); }
            Console.WriteLine($"| {name} | {(d.Errors.Count == 0 ? "PASS" : "FAIL")} | {d.Errors.Count} | {d.Warnings.Count} | {sw.Elapsed.TotalSeconds:0.0} |");
        }
        foreach (var line in details) Console.WriteLine(line);
        if (a.Has("summary"))
        {
            var (cov, _) = CoverageCommand.Compute(s, true, false);
            var tests = Inventory.Tests(Inventory.Parse());
            Console.WriteLine();
            Console.WriteLine($"단계: {stage}, 장 상태: {string.Join(", ", Ssot.Statuses.Select(st => $"{st} {s.Chapters.Count(c => c.Status == st)}"))}");
            Console.WriteLine($"API: 범위 {cov.InScope}, 계획 {cov.Planned} ({cov.PlannedPercent:0.0}%), 사용 {cov.Used} ({cov.UsedPercent:0.0}%)");
            Console.WriteLine($"SSOT: 용어 {s.Glossary.Terms.Count}, 과제 {s.Exercises.Exercises.Count}, 문답 {s.Qa.Items.Count}, 모범 사례 {s.Practices.Practices.Count}, 출처 {s.Sources.Sources.Count}, 결정 {s.Decisions.Count}");
            Console.WriteLine($"테스트: {tests.Count}개 (과제 스텁 {tests.Count(t => t.Fqn.Contains(".Exercises.", StringComparison.Ordinal))}, Slow {tests.Count(t => t.Categories.Contains("Slow"))})");
            if (log.LastOrDefault() is { } last) Console.WriteLine($"마지막 게이트: {last.Id} {last.Level} {last.Target} {last.Result} ({last.Time})");
        }
        Console.WriteLine(failed == 0 ? "check: PASS" : $"check: FAIL ({failed}개 검사 실패)");
        return failed == 0 ? 0 : 1;
    }

    public static Diagnostics RenderVerify(Ssot s)
    {
        var (outputs, d) = RenderCommand.Build(s);
        foreach (var (path, content) in outputs)
            if (!TextFile.Same(Repo.P(path), content)) d.Error(path, "생성물이 SSOT와 다릅니다");
        return d;
    }
}
