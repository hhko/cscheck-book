using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Application;
using OrderFlow.Domain;
using OrderFlow.Tests.Overview;

namespace OrderFlow.Tests.Specs;

[Property("Chapter", "C33")]
public partial class LifecycleSpecTests
{
    // <snippet id="C33-exhaustive">
    [Test, Property("Objective", "C33-O1")]
    [Property("Rule", "BR-041"), Property("Rule", "BR-042"), Property("Rule", "BR-043"), Property("Rule", "BR-044"), Property("Rule", "BR-045"), Property("Rule", "BR-046")]
    public void Lifecycle_rules_hold_in_every_reachable_state()
    {
        // 전수 탐색: 도달 가능한 모든 상태와 전이에서 BR-040~BR-046을 증명합니다. 표본이 아니라 증명입니다.
        // 9개 상태: 생성됨, 결제 대기, 결제됨, 결제 실패, 출고됨, 완료, 취소(결제 전), 취소(결제 후), 환불됨.
        var report = LifecycleSpec.Create().Exhaustive(Out.WriteLine);
        SpecAssert.ClosedWith(report, states: 9, transitions: 9);
        SpecAssert.AllTriggeredAndFired(report);
    }
    // </snippet>

    [Test, Property("Objective", "C33-O1"), Property("Rule", "BR-040")]
    public async Task New_orders_start_created()
    {
        var service = new OrderService(TimeProvider.System);
        var probe = new LifecycleProbe(service);
        await Assert.That(service.State(probe.Id)).IsEqualTo(OrderState.Created);
        await Assert.That(LifecycleSpec.Initial.State).IsEqualTo(OrderState.Created);

        // 다른 상태에서 시작하는 모델은 첫 전이에서 BR-040을 어깁니다.
        var e = ShouldFail.With(() => Spec.From(LifecycleSpec.Initial with { State = OrderState.Paid, WasPaid = true })
            .Action("Ship", LifecycleSpec.CanShip, s => s with { State = OrderState.Shipped })
            .Precedes("BR-040", "주문은 생성됨 상태에서 시작한다.", first: (b, _) => b.State == OrderState.Created, second: (_, _) => true)
            .Exhaustive());
        await Assert.That(e.Message).Contains("BR-040");
    }

    // <snippet id="C33-caught-by">
    [Test, Property("Objective", "C33-O2")]
    public async Task Every_fault_is_caught_by_its_rule()
    {
        // 결함을 하나씩 넣어 다시 증명합니다. 잡은 요구사항까지 고정해 요구사항이 생각대로 일하는지 봅니다.
        var report = LifecycleSpec.WithFaults().Faults();
        Out.WriteLine(report.ToString());
        SpecAssert.CaughtBy(report,
            ("paid without money", "BR-042"),
            ("cancel after shipping", "BR-043"),
            ("refund keeps it refundable", "BR-044"),
            ("payment never answers", "BR-045"));

        // 결함이 겨누지 않는 요구사항입니다. BR-040, BR-041, BR-046은 가드가 구조로 지키므로 모델 안의 결함으로는 깰 수 없고,
        // 서비스 쪽은 적합성 검사의 거절 확인(LifecycleProbe.Apply)이 맡습니다.
        await Assert.That(report.Unexercised).IsEquivalentTo(["BR-040", "BR-041", "BR-046"]);
    }
    // </snippet>

    /// <summary>버그: 출고된 주문도 취소를 받습니다.</summary>
    sealed class CancelAfterShip() : OrderService(TimeProvider.System)
    {
        protected override bool CanCancel(OrderSnapshot o) => base.CanCancel(o) || o.State == OrderState.Shipped;
    }

    /// <summary>버그: 결제하지 않고 취소한 주문도 환불합니다.</summary>
    sealed class RefundUnpaid() : OrderService(TimeProvider.System)
    {
        protected override bool CanRefund(OrderSnapshot o) => o.State == OrderState.Cancelled;
    }

    // <snippet id="C33-conform">
    [Test, Property("Objective", "C33-O3")]
    public async Task OrderService_conforms_in_every_state()
    {
        // 모델의 모든 상태로 서비스를 몰고 가서 모든 전이를 해 봅니다. Apply는 허용되지 않는 동작의 거절도 확인합니다.
        var report = LifecycleSpec.Create().ConformExhaustive(() => new LifecycleProbe(new OrderService(TimeProvider.System)), LifecycleProbe.Apply);
        Out.WriteLine(report.ToString());
        await Assert.That(report.Closed).IsTrue();
        await Assert.That(report.ConformedStates).IsEqualTo(9);
        await Assert.That(report.ConformedTransitions).IsEqualTo(9L);
    }

    [Test, Property("Objective", "C33-O3")]
    public async Task Conformance_finds_a_cancel_after_shipping()
    {
        var e = ShouldFail.With(() => LifecycleSpec.Create().ConformExhaustive(() => new LifecycleProbe(new CancelAfterShip()), LifecycleProbe.Apply));
        await Assert.That(e.Message).Contains("Cancel was accepted in Shipped");
    }

    [Test, Property("Objective", "C33-O3")]
    public async Task Conformance_finds_a_refund_without_payment()
    {
        var e = ShouldFail.With(() => LifecycleSpec.Create().ConformExhaustive(() => new LifecycleProbe(new RefundUnpaid()), LifecycleProbe.Apply));
        await Assert.That(e.Message).Contains("Refund was accepted in Cancelled");
    }
    // </snippet>

    [GeneratedRegex(@"```mermaid\r?\n(?<graph>.*?)```", RegexOptions.Singleline)]
    private static partial Regex MermaidBlock { get; }

    // <snippet id="C33-mermaid">
    [Test, Property("Objective", "C33-O4")]
    public async Task Lifecycle_document_shows_the_current_state_graph()
    {
        // docs/lifecycle.md의 상태도는 명세에서 그린 것과 같아야 합니다. 명세를 바꾸면 이 테스트가 문서를 고치라고 알려 줍니다.
        var mermaid = LifecycleSpec.Create().Mermaid();
        Out.WriteLine(mermaid);
        var doc = MermaidBlock.Match(OrderFlowRoot.Read("docs", "lifecycle.md")).Groups["graph"].Value;
        await Assert.That(doc.ReplaceLineEndings("\n").Trim()).IsEqualTo(mermaid.ReplaceLineEndings("\n").Trim());
        await Assert.That(mermaid).Contains("deadlock: 0");
    }
    // </snippet>
}
