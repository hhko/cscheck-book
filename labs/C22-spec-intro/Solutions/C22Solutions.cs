using CsCheck;
using CsCheckBook.C22.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C22.Solutions;

public class C22Solutions
{
    public enum Color { Red, Green, Yellow }

    public readonly record struct Light(Color Color, bool Walk);

    [Test, Property("Exercise", "C22-E1"), Property("Objective", "C22-O1"), Property("Objective", "C22-O2"), Property("Objective", "C22-O3")]
    public void Traffic_light_spec()
    {
        var spec = Spec.From(new Light(Color.Red, false))
            .Print(l => $"{l.Color}{(l.Walk ? " walk" : "")}")
            .Action("ToGreen", l => l.Color == Color.Red, l => new Light(Color.Green, false))
            .Action("ToYellow", l => l.Color == Color.Green, l => l with { Color = Color.Yellow })
            .Action("ToRed", l => l.Color == Color.Yellow, l => l with { Color = Color.Red })
            .Action("Walk", l => l.Color == Color.Red && !l.Walk, l => l with { Walk = true })
            .Invariant("WALK-ON-RED", "보행 신호는 빨강일 때만 켜진다.", l => !l.Walk || l.Color == Color.Red)
            .Reachable("CAN-WALK", "보행 신호를 켤 수 있다.", l => l.Walk)
            .Never("NO-RED-TO-YELLOW", "빨강에서 노랑으로 바로 가지 않는다.",
                (before, after) => before.Color == Color.Red && after.Color == Color.Yellow)
            .Rule("WALK-ENDS-ON-GREEN", "초록으로 바뀌면 보행 신호가 꺼진다.", on: "ToGreen", then: (_, after) => !after.Walk);

        // 상태: 빨강, 빨강+보행, 초록, 노랑 = 4. 전이: 빨강 2, 빨강+보행 1, 초록 1, 노랑 1 = 5. 순환이라 Terminal이 없어도 교착이 없습니다.
        var report = spec.Exhaustive(Out.WriteLine);
        SpecAssert.ClosedWith(report, states: 4, transitions: 5);
        SpecAssert.AllTriggeredAndFired(report);
    }

    [Test, Property("Exercise", "C22-E2"), Property("Objective", "C22-O1"), Property("Objective", "C22-O3"), Property("Objective", "C22-O4")]
    public async Task Order_state_spec()
    {
        var spec = Spec.From(OrderLifecycleMini.Initial)
            .Print(o => o.ToString())
            .Action("Pay", OrderLifecycleMini.CanPay, OrderLifecycleMini.Pay)
            .Action("Ship", OrderLifecycleMini.CanShip, OrderLifecycleMini.Ship)
            .Action("Deliver", OrderLifecycleMini.CanDeliver, OrderLifecycleMini.Deliver)
            .Action("Cancel", OrderLifecycleMini.CanCancel, OrderLifecycleMini.Cancel)
            .Action("Refund", OrderLifecycleMini.CanRefund, OrderLifecycleMini.Refund)
            .Terminal(OrderLifecycleMini.IsFinished)
            .Invariant("NO-OVER-REFUND", "받은 금액보다 많이 환불하지 않는다.", o => o.Refunded <= o.Paid);

        SpecAssert.ClosedWith(spec.Exhaustive(Out.WriteLine), states: 7, transitions: 6);

        var mermaid = spec.Mermaid();
        Out.WriteLine(mermaid);
        await Assert.That(mermaid).StartsWith("flowchart LR");
    }
}
