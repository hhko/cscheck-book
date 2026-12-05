using CsCheck;
using CsCheckBook.C23.Specs;
using CsCheckBook.C23.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C23.Solutions;

public class C23Solutions
{
    [Test, Property("Exercise", "C23-E1"), Property("Objective", "C23-O1")]
    public void Vending_requirements()
    {
        var m = new VendingMachine();
        var report = Spec.From(VendingMachine.Initial)
            .Print(s => s.ToString())
            .Action("Insert", m.CanInsert, m.Insert)
            .Action("Select", m.CanSelect, m.Select)
            .Action("Dispense", m.CanDispense, m.Dispense)
            .Action("Refund", m.CanRefund, m.Refund)
            .Response("SELECT-THEN-DISPENSE", "상품을 고르면 바로 다음에 상품이 나온다.",
                trigger: (_, a) => a.Last == VendEvent.Select, response: (_, a) => a.Last == VendEvent.Dispense, within: 1)
            .Precedes("PAY-BEFORE-SELECT", "동전을 넣은 뒤에만 고를 수 있다.",
                first: (_, a) => a.Last == VendEvent.Coin, second: (_, a) => a.Last == VendEvent.Select)
            .Exhaustive();

        SpecAssert.ClosedWith(report, states: 14, transitions: 19);
        SpecAssert.AllTriggeredAndFired(report);
    }

    /// <summary>보낸 횟수(처음 포함), 응답 대기 중인지, 끝났는지, 흐른 시간입니다. 시간은 끝없이 커집니다.</summary>
    public readonly record struct Retry(int Sent, bool Waiting, bool Done, int Clock);

    [Test, Property("Exercise", "C23-E2"), Property("Objective", "C23-O1"), Property("Objective", "C23-O3")]
    public async Task Retry_policy()
    {
        var report = Spec.From(new Retry(0, false, false, 0))
            .Action("Send", r => !r.Waiting && !r.Done && r.Sent < 3, r => r with { Sent = r.Sent + 1, Waiting = true })
            .Action("Fail", r => r.Waiting, r => r with { Waiting = false })
            .Action("Succeed", r => r.Waiting, r => r with { Waiting = false, Done = true })
            .Action("GiveUp", r => !r.Waiting && !r.Done && r.Sent == 3, r => r with { Done = true })
            .Action("Tick", r => r with { Clock = r.Clock + 1 })
            .Boundary(r => r.Clock < 3)
            .AtMost("AT-MOST-THREE-SENDS", "처음 요청을 포함해 세 번까지만 보낸다.", 3, (b, a) => a.Sent > b.Sent)
            .Reachable("CAN-GIVE-UP", "세 번 다 실패하면 포기한다.", r => r.Done && r.Sent == 3)
            .Exhaustive();

        // 경계 밖(Clock = 3)의 상태는 검사하지만 펼치지 않습니다. 결론은 "시계가 세 번 가기 전까지는 위반이 없다"입니다.
        SpecAssert.ClosedWith(report, states: 30, transitions: 60);
        await Assert.That(report.Pruned).IsGreaterThan(0);
    }

    [Test, Property("Exercise", "C23-E3"), Property("Objective", "C23-O2")]
    public async Task Analyze_violation()
    {
        var spec = () => VendingSpec.Create(new VendingMachineBug2());

        // 예외 메시지: 요구사항 id, 인용, 가장 짧은 트레이스.
        var e = ShouldFail.With(() => spec().Exhaustive());
        await Assert.That(e.Message).Contains("NO-COIN-WHILE-SELECTED");

        // 위반 객체: 어느 단계에서 어떤 동작이 위반했고 그 전후 상태가 무엇인지.
        spec().Exhaustive(out var v);
        await Assert.That(v!.Trace.Steps.Select(s => s.Action)).IsEquivalentTo(["Insert", "Insert", "Select", "Insert"]);
        await Assert.That(v.StepIndex).IsEqualTo(3);
        var step = v.Trace.Steps[v.StepIndex];
        await Assert.That(step.Before.Selected).IsTrue();
        await Assert.That(step.After.Selected).IsFalse();
        await Assert.That(step.After.Coins).IsEqualTo(3);
    }
}
