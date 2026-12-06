using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Gates;
using CsCheckBook.Tools.Model;
using CsCheckBook.Tools.Policy;
using CsCheckBook.Tools.Tasks;

namespace CsCheckBook.Tools.Tests;

/// <summary>C#으로 옮긴 게이트 실행기(D-045): 실행 계획(includes, when, for_each, 자리표시자), 기록할 출력, 출력 수집, 스크립트 정책.</summary>
[NotInParallel("Console")]
public sealed class GateRunTests
{
    static GateStep Step(string id, params string[] args) => new() { Id = id, Run = "tool", Args = [.. args] };

    static GatesFile Gates() => new()
    {
        Version = 1,
        Levels =
        [
            new() { Id = "turn", Steps = [Step("validate", "ssot", "validate")] },
            new()
            {
                Id = "chapter",
                Includes = ["turn"],
                Steps = [Step("test", "test", "--chapter", "{target}", "--results-dir", "{results}"), new() { Id = "book", Run = "tool", Args = ["verify-book", "--chapter", "{target}"], When = "promote=written" }],
            },
            new() { Id = "part", Includes = ["turn"], Steps = [new() { Id = "test", Run = "tool", Args = ["test", "--chapter", "{chapter}", "--results-dir", "{results}"], ForEach = "each-chapter" }] },
        ],
    };

    static IReadOnlyList<string> Part(string id) => id == "P1" ? ["C01", "C02"] : [];

    [Test]
    public async Task Included_level_runs_first_and_placeholders_are_filled()
    {
        var plan = GateRunCommand.Plan(Gates(), "chapter", "C14", "verified", "R", Part);
        await Assert.That(plan.Select(p => p.Id).ToList()).IsEquivalentTo(["validate", "test"]);
        await Assert.That(plan[1].Args.ToList()).IsEquivalentTo(["test", "--chapter", "C14", "--results-dir", "R"]);
    }

    [Test]
    public async Task When_promote_adds_the_step_only_for_that_status()
    {
        var plan = GateRunCommand.Plan(Gates(), "chapter", "C14", "written", "R", Part);
        await Assert.That(plan.Select(p => p.Id).ToList()).IsEquivalentTo(["validate", "test", "book"]);
    }

    [Test]
    public async Task Each_chapter_step_expands_per_chapter_with_its_own_results_folder()
    {
        var plan = GateRunCommand.Plan(Gates(), "part", "P1", null, "R", Part);
        await Assert.That(plan.Select(p => p.Id).ToList()).IsEquivalentTo(["validate", "test:C01", "test:C02"]);
        await Assert.That(plan[2].Args.ToList()).IsEquivalentTo(["test", "--chapter", "C02", "--results-dir", Path.Combine("R", "C02")]);
    }

    [Test]
    public async Task Script_step_is_rejected()
    {
        var gates = Gates();
        gates.Levels[0].Steps.Add(new() { Id = "ps1", Run = "script", Args = ["syntax.ps1"] });
        await Assert.That(() => GateRunCommand.Plan(gates, "turn", "", null, "R", Part)).Throws<ToolException>();
    }

    [Test]
    public async Task Unknown_level_is_rejected() =>
        await Assert.That(() => GateRunCommand.Plan(Gates(), "stage-9", "9", null, "R", Part)).Throws<ToolException>();

    /// <summary>저장소 gates.yaml의 모든 수준을 계획으로 펼칠 수 있고, 남은 자리표시자가 없어야 합니다.</summary>
    [Test]
    public async Task Repository_gates_expand_without_leftover_placeholders()
    {
        var s = Ssot.Load();
        List<string> left = [];
        foreach (var level in s.Gates.Levels)
            foreach (var step in GateRunCommand.Plan(s.Gates, level.Id, "P1", "written", "R", _ => ["C01"]))
                left.AddRange(step.Args.Where(x => x.Contains('{', StringComparison.Ordinal)).Select(x => $"{level.Id}/{step.Id}: {x}"));
        await Assert.That(left).IsEmpty();
    }

    [Test]
    public async Task Detail_keeps_the_last_lines_and_the_test_summary()
    {
        List<string> lines = ["total: 10 succeeded: 10 failed: 0 skipped: 0", .. Enumerable.Range(1, 30).Select(i => "줄 " + i)];
        var detail = GateRunCommand.Detail(lines).Split('\n');
        await Assert.That(detail.Length).IsEqualTo(26);
        await Assert.That(detail[0]).IsEqualTo("줄 6");
        await Assert.That(detail[^1]).IsEqualTo("total: 10 succeeded: 10 failed: 0 skipped: 0");
    }

    [Test]
    public async Task Capture_collects_lines_and_restores_the_console()
    {
        var before = Console.Out;
        IReadOnlyList<string> lines;
        using (var capture = new OutputCapture())
        {
            Console.WriteLine("하나");
            Console.Error.WriteLine("둘");
            Console.Write("셋");
            lines = capture.Lines;
            await Assert.That(Proc.Forward).IsTrue();
        }
        await Assert.That(lines.ToList()).IsEquivalentTo(["하나", "둘", "셋"]);
        await Assert.That(Proc.Forward).IsFalse();
        await Assert.That(Console.Out).IsSameReferenceAs(before);
    }

    [Test]
    public async Task Scripts_outside_the_retiring_list_fail()
    {
        var d = ScriptsCommand.Evaluate(["scripts/old.ps1", "tools/deploy.sh"], ["scripts/old.ps1"]);
        await Assert.That(d.Errors.Count).IsEqualTo(1);
        await Assert.That(d.Errors[0]).Contains("tools/deploy.sh");
    }

    [Test]
    public async Task Removed_script_must_leave_the_retiring_list()
    {
        var d = ScriptsCommand.Evaluate([], ["scripts/old.ps1"]);
        await Assert.That(d.Errors.Count).IsEqualTo(1);
        await Assert.That(d.Errors[0]).Contains("Retiring");
    }

    [Test]
    public async Task Repository_passes_the_scripts_policy() =>
        await Assert.That(ScriptsCommand.Check().Errors).IsEmpty();
}
