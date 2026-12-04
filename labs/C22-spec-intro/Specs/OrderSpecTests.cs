using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.C22.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C22.Specs;

[Property("Chapter", "C22")]
public partial class OrderSpecTests
{
    // <snippet id="C22-exhaustive">
    [Test, Property("Objective", "C22-O1")]
    public void Exhaustive_search_proves_the_requirements()
    {
        // 도달 가능한 모든 상태를 나열하고, 모든 상태의 모든 전이에서 모든 요구사항을 확인합니다.
        // 탐색할 곳이 바닥나면(닫히면) 표본이 아니라 모델에 대한 증명입니다.
        var report = OrderSpec.Create().Exhaustive(Out.WriteLine);
        SpecAssert.ClosedWith(report, states: 7, transitions: 6);
        SpecAssert.AllTriggeredAndFired(report);
    }
    // </snippet>

    [Test, Property("Objective", "C22-O1")]
    public async Task Missing_transition_is_a_dead_end()
    {
        // 취소한 주문을 환불할 수 없게 빠뜨리면(틀린 답이 아니라 빠진 전이), 돈을 쥔 채 아무것도 할 수 없는 상태가 생깁니다.
        var report = OrderSpec.Create(refundable: false).Exhaustive(out var violation, Out.WriteLine);

        // 두 신호가 잡습니다. CAN-REFUND가 증명적으로 도달 불가능하고, Terminal이 아닌 막다른 상태가 1개입니다.
        await Assert.That(violation?.Id).IsEqualTo("CAN-REFUND");
        await Assert.That(report.DeadlockStates).IsEqualTo(1);
        await Assert.That(report.Deadlock!.Steps[^1].After).IsEqualTo(new OrderState(OrderStatus.Cancelled, Paid: 1, Refunded: 0));
        await Assert.That(report.DeadlockTrace).Contains("no action enabled");
    }

    // <snippet id="C22-violation">
    [Test, Property("Objective", "C22-O2")]
    public async Task A_wrong_guard_violates_a_requirement()
    {
        // 구현 실수: 배송 뒤에도 취소를 허용합니다. NO-CANCEL-AFTER-SHIP이 가장 짧은 경로로 잡습니다.
        static bool TooLate(OrderState o) => o.Status is not (OrderStatus.Cancelled or OrderStatus.Delivered);
        var e = ShouldFail.With(() => OrderSpec.Create(canCancel: TooLate).Exhaustive());
        await Assert.That(e.Message).Contains("NO-CANCEL-AFTER-SHIP");

        // Print로 정한 형식으로 경로의 상태를 보여 줍니다.
        await Assert.That(e.Message).Contains("Shipped paid=1 refunded=0");

        OrderSpec.Create(canCancel: TooLate).Exhaustive(out var violation);
        await Assert.That(violation!.Trace.Steps.Select(s => s.Action)).IsEquivalentTo(["Pay", "Ship", "Cancel"]);
    }
    // </snippet>

    [Test, Property("Objective", "C22-O2")]
    public async Task Invariant_and_rule_catch_wrong_results()
    {
        // 결과 실수: 환불이 두 번 돈을 돌려줍니다. 받은 것보다 많이 돌려주므로 불변식이 깨집니다.
        var e = ShouldFail.With(() => Spec.From(new OrderState(OrderStatus.Cancelled, 1, 0))
            .Action("Refund", o => o.Refunded < o.Paid, o => o with { Refunded = o.Refunded + 2 })
            .Invariant("NO-OVER-REFUND", "받은 금액보다 많이 환불하지 않는다.", o => o.Refunded <= o.Paid)
            .Exhaustive());
        await Assert.That(e.Message).Contains("NO-OVER-REFUND");

        // when을 쓰는 Rule: 결제(Paid 0 → 1)가 일어나는 전이는 New에서 시작해야 합니다.
        Spec.From(OrderLifecycleMini.Initial)
            .Action("Pay", OrderLifecycleMini.CanPay, OrderLifecycleMini.Pay)
            .Terminal(o => o.Status == OrderStatus.Paid)
            .Rule("PAY-FROM-NEW", "결제는 새 주문에서만 일어난다.",
                when: (before, after) => after.Paid > before.Paid,
                then: (before, _) => before.Status == OrderStatus.New)
            .Exhaustive();
    }

    // <snippet id="C22-report">
    [Test, Property("Objective", "C22-O3"), Property("Practice", "BP-012")]
    public async Task Pin_the_size_of_the_space()
    {
        // "반례를 찾지 못했다"는 탐색이 너무 적게 본 경우에도 참입니다. 상태, 전이 수를 고정하면 명세가 조용히 작아지는 것을 잡습니다.
        var report = OrderSpec.Create().Exhaustive();
        await Assert.That(report.Closed).IsTrue();
        await Assert.That(report.States).IsEqualTo(7);          // New, Paid, Shipped, Delivered, 취소 셋
        await Assert.That(report.Transitions).IsEqualTo(6);
        await Assert.That(report.Depth).IsEqualTo(3);           // 가장 먼 상태까지 최단 경로의 길이
        await Assert.That(report.Revisits).IsEqualTo(0L);       // 이미 본 상태로 가는 전이가 없는 나무
        await Assert.That(report.TerminalStates).IsEqualTo(3);  // 배송 완료, 결제 전 취소, 환불된 취소
        await Assert.That(report.DeadlockStates).IsEqualTo(0);
        await Assert.That(report.Deadlock).IsNull();
        await Assert.That(report.DeadlockTrace).IsNull();
        await Assert.That(report.NeverFired).IsEmpty();
        await Assert.That(report.NeverTriggered).IsEmpty();
        await Assert.That(report.Note).IsNull();
        Out.WriteLine(report.ToString());
    }
    // </snippet>

    [Test, Property("Objective", "C22-O3"), Property("Practice", "BP-012")]
    public async Task Report_says_when_nothing_is_proved()
    {
        // 상태 수 한도에 걸리면 닫히지 않고(Closed = false), Note가 이유와 대처를 알려 줍니다.
        var report = OrderSpec.Create().Exhaustive(maxStates: 3);
        await Assert.That(report.Closed).IsFalse();
        await Assert.That(report.Note).StartsWith("gave up at 3 states");

        // 동작이 막히면 그 동작(NeverFired)과 그 동작에 걸린 요구사항(NeverTriggered)은 아무것도 증명하지 않은 채 통과한 것입니다.
        var stuck = OrderSpec.Create(refundable: false).Exhaustive(out _);
        await Assert.That(stuck.NeverFired).Contains("Refund");
        await Assert.That(stuck.NeverTriggered).Contains("REFUND-IS-ONE-STEP");
    }

    [GeneratedRegex(@"n\d+\[""")]
    private static partial Regex Node { get; }

    [GeneratedRegex(@"class n\d+ terminal")]
    private static partial Regex TerminalClass { get; }

    [GeneratedRegex(@"class n\d+ deadlock")]
    private static partial Regex DeadlockClass { get; }

    // <snippet id="C22-mermaid">
    [Test, Property("Objective", "C22-O4")]
    public async Task State_graph_as_mermaid()
    {
        // 도달 가능한 상태 그래프를 Markdown의 Mermaid 흐름도로 그립니다. 의도한 끝은 terminal, 막다른 곳은 deadlock으로 칠합니다.
        var mermaid = OrderSpec.Create().Mermaid();
        Out.WriteLine(mermaid);
        await Assert.That(mermaid).StartsWith("flowchart LR");
        await Assert.That(Node.Count(mermaid)).IsEqualTo(7);
        await Assert.That(TerminalClass.Count(mermaid)).IsEqualTo(3);
        await Assert.That(DeadlockClass.Count(mermaid)).IsEqualTo(0);

        var stuck = OrderSpec.Create(refundable: false).Mermaid();
        await Assert.That(DeadlockClass.Count(stuck)).IsEqualTo(1);
    }
    // </snippet>
}
