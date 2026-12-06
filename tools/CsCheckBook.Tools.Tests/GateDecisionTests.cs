using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Gates;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Tests;

/// <summary>gate record의 판정: 결과, 승격(한 단계씩), 회귀 강등, 테스트 합계, 다음 ID, 기준선, 게이트 기록으로 정해지는 장 상태.</summary>
public sealed class GateDecisionTests
{
    static GateStepResult Step(string id, string result, string? detail = null) => new() { Id = id, Result = result, Detail = detail };

    static Dictionary<string, string> Status(params (string Chapter, string Status)[] map) =>
        map.ToDictionary(x => x.Chapter, x => x.Status, StringComparer.Ordinal);

    static GateRecord Decide(string level, string target, string? promote, Dictionary<string, string> status, params GateStepResult[] steps) =>
        GateCommands.Decide(level, target, promote, [.. steps], id => status.GetValueOrDefault(id), []);

    [Test]
    public async Task Pass_needs_steps_and_every_step_pass_or_skip()
    {
        await Assert.That(Decide("turn", "", null, Status(), Step("a", "PASS"), Step("b", "SKIP")).Result).IsEqualTo("PASS");
        await Assert.That(Decide("turn", "", null, Status(), Step("a", "PASS"), Step("b", "FAIL")).Result).IsEqualTo("FAIL");
        await Assert.That(Decide("turn", "", null, Status()).Result).IsEqualTo("FAIL");
    }

    [Test]
    public async Task Test_counts_are_summed_from_step_details()
    {
        var r = Decide("part", "P1", null, Status(),
            Step("test:C01", "PASS", "total: 10 succeeded: 9 failed: 0 skipped: 1"),
            Step("test:C02", "PASS", "로그\ntotal: 5 succeeded: 5 failed: 0 skipped: 0"),
            Step("build", "PASS", "경고 0개"));
        await Assert.That(r.Tests).IsNotNull();
        await Assert.That((r.Tests!.Total, r.Tests.Passed, r.Tests.Failed, r.Tests.Skipped)).IsEqualTo((15, 14, 0, 1));
        await Assert.That(Decide("turn", "", null, Status(), Step("a", "PASS")).Tests).IsNull();
    }

    [Test]
    public async Task Next_id_follows_the_largest_and_baseline_is_only_a_passing_stage_one()
    {
        GateRecord[] log = [new() { Id = "G-0007" }, new() { Id = "G-0012" }, new() { Id = "broken" }];
        await Assert.That(GateLog.NextId(log)).IsEqualTo("G-0013");
        await Assert.That(GateLog.NextId([])).IsEqualTo("G-0001");
        await Assert.That(Decide("stage", "1", null, Status(), Step("a", "PASS")).Baseline).IsTrue();
        await Assert.That(Decide("stage", "1", null, Status(), Step("a", "FAIL")).Baseline).IsFalse();
        await Assert.That(Decide("stage", "2", null, Status(), Step("a", "PASS")).Baseline).IsFalse();
    }

    [Test]
    [Arguments("coded", "verified")]
    [Arguments("verified", "written")]
    [Arguments("planned", "coded")]
    public async Task Promotion_moves_one_step(string from, string to)
    {
        if (Ssot.Rank(to) < 2)
        {
            // coded로 올리는 승격은 없습니다(coded는 손으로 둡니다).
            await Assert.That(() => Decide("chapter", "C01", to, Status(("C01", from)), Step("a", "PASS"))).Throws<ToolException>();
            return;
        }
        var r = Decide("chapter", "C01", to, Status(("C01", from)), Step("a", "PASS"));
        await Assert.That(r.Result).IsEqualTo("PASS");
        await Assert.That(r.Promote).IsNotNull();
        await Assert.That((r.Promote!.Chapter, r.Promote.From, r.Promote.To)).IsEqualTo(("C01", from, to));
    }

    [Test]
    public async Task Promotion_cannot_skip_a_step_or_happen_on_a_failed_or_non_chapter_gate()
    {
        var skipped = Decide("chapter", "C01", "verified", Status(("C01", "planned")), Step("a", "PASS"));
        await Assert.That(skipped.Result).IsEqualTo("FAIL");
        await Assert.That(skipped.Promote).IsNull();
        await Assert.That(skipped.Steps[^1].Detail).IsEqualTo("planned에서 verified로 건너뛸 수 없습니다");

        await Assert.That(Decide("chapter", "C01", "written", Status(("C01", "coded")), Step("a", "PASS")).Result).IsEqualTo("FAIL");
        await Assert.That(Decide("chapter", "C01", "verified", Status(("C01", "coded")), Step("a", "FAIL")).Promote).IsNull();
        await Assert.That(Decide("part", "P1", "verified", Status(("P1", "coded")), Step("a", "PASS")).Promote).IsNull();
        // 이미 그 상태면 기록할 변경이 없습니다.
        await Assert.That(Decide("chapter", "C01", "verified", Status(("C01", "verified")), Step("a", "PASS")).Promote).IsNull();
        await Assert.That(() => Decide("chapter", "C99", "verified", Status(), Step("a", "PASS"))).Throws<ToolException>();
    }

    [Test]
    public async Task Failing_chapter_steps_demote_verified_chapters_once()
    {
        var r = Decide("part", "P1", null, Status(("C01", "verified"), ("C02", "written"), ("C03", "coded")),
            Step("test:C01", "FAIL"), Step("contract:C01", "FAIL"), Step("test:C02", "FAIL"), Step("test:C03", "FAIL"),
            Step("test:C04", "FAIL"), Step("build", "FAIL"), Step("test:C05", "PASS"));
        await Assert.That(r.Result).IsEqualTo("FAIL");
        await Assert.That(r.Demote.Select(x => $"{x.Chapter} {x.From}→{x.To}").ToArray()).IsEquivalentTo(["C01 verified→coded", "C02 written→coded"]);
    }

    [Test]
    public async Task Status_by_gates_follows_passing_promotions_and_every_demotion_in_order()
    {
        GateRecord[] log =
        [
            new() { Id = "G-0001", Result = "PASS", Promote = new() { Chapter = "C01", From = "coded", To = "verified" } },
            new() { Id = "G-0002", Result = "FAIL", Promote = new() { Chapter = "C02", From = "coded", To = "verified" } },
            new() { Id = "G-0003", Result = "FAIL", Demote = [new() { Chapter = "C01", From = "verified", To = "coded" }] },
            new() { Id = "G-0004", Result = "PASS", Promote = new() { Chapter = "C03", From = "coded", To = "verified" } },
        ];
        var map = GateLog.StatusByGates(log);
        await Assert.That(map.GetValueOrDefault("C01")).IsEqualTo("coded");
        await Assert.That(map.ContainsKey("C02")).IsFalse();
        await Assert.That(map.GetValueOrDefault("C03")).IsEqualTo("verified");
    }
}
