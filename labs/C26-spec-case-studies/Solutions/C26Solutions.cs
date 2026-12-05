using CsCheck;
using CsCheckBook.C26.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C26.Solutions;

public class C26Solutions
{
    static readonly int[] Philosophers = [0, 1, 2];

    static Spec<Table> Dining(bool ordered) => Spec.From(DiningPhilosophers.Initial)
        .Print(t => t.ToString())
        .Action("TakeFirst", Philosophers, (t, p) => DiningPhilosophers.CanTakeFirst(t, p, ordered), DiningPhilosophers.TakeFirst)
        .Action("TakeSecond", Philosophers, (t, p) => DiningPhilosophers.CanTakeSecond(t, p, ordered), DiningPhilosophers.TakeSecond)
        .Action("PutDown", Philosophers, DiningPhilosophers.CanPutDown, DiningPhilosophers.PutDown)
        .Invariant("ONE-HAND-PER-FORK", "포크 하나를 둘이 들지 않는다.",
            t => Enumerable.Range(0, DiningPhilosophers.Count).All(f => DiningPhilosophers.Holders(t, f, ordered) <= 1))
        .Reachable("P0-EATS", "철학자 0이 먹을 수 있다.", t => t.P0 == 2)
        .Reachable("P1-EATS", "철학자 1이 먹을 수 있다.", t => t.P1 == 2)
        .Reachable("P2-EATS", "철학자 2가 먹을 수 있다.", t => t.P2 == 2);

    [Test, Property("Exercise", "C26-E1"), Property("Objective", "C26-O2")]
    public async Task Dining_philosophers()
    {
        // 모두 왼쪽부터: 셋이 동시에 왼쪽 포크를 든 상태에서 아무도 움직이지 못합니다.
        var naive = Dining(ordered: false).Exhaustive();
        await Assert.That(naive.DeadlockStates).IsEqualTo(1);
        await Assert.That(naive.Deadlock!.Steps[^1].After).IsEqualTo(new Table(1, 1, 1));

        // 자원 순서: 마지막 철학자가 오른쪽부터 들면 기다림의 고리가 끊깁니다.
        var ordered = Dining(ordered: true).Exhaustive();
        SpecAssert.ClosedWith(ordered, states: 12, transitions: 22);
        SpecAssert.AllTriggeredAndFired(ordered);
    }

    public enum Vote { Working, Prepared, Aborted }
    public enum Decision { None, Commit, Abort }
    public enum Outcome { Pending, Committed, Aborted }

    public readonly record struct TwoPc(Vote V1, Vote V2, Decision D, Outcome O1, Outcome O2);

    static readonly int[] Participants = [1, 2];

    static Vote VoteOf(TwoPc s, int p) => p == 1 ? s.V1 : s.V2;
    static Outcome OutcomeOf(TwoPc s, int p) => p == 1 ? s.O1 : s.O2;

    [Test, Property("Exercise", "C26-E2"), Property("Objective", "C26-O1"), Property("Objective", "C26-O2")]
    public void Two_phase_commit()
    {
        var report = Spec.From(new TwoPc(Vote.Working, Vote.Working, Decision.None, Outcome.Pending, Outcome.Pending))
            .Action("Prepare", Participants, (s, p) => VoteOf(s, p) == Vote.Working,
                (s, p) => p == 1 ? s with { V1 = Vote.Prepared } : s with { V2 = Vote.Prepared })
            .Action("Refuse", Participants, (s, p) => VoteOf(s, p) == Vote.Working,
                (s, p) => p == 1 ? s with { V1 = Vote.Aborted } : s with { V2 = Vote.Aborted })
            .Action("Commit", s => s.D == Decision.None && s.V1 == Vote.Prepared && s.V2 == Vote.Prepared, s => s with { D = Decision.Commit })
            .Action("Abort", s => s.D == Decision.None && (s.V1 == Vote.Aborted || s.V2 == Vote.Aborted), s => s with { D = Decision.Abort })
            .Action("Deliver", Participants, (s, p) => s.D != Decision.None && OutcomeOf(s, p) == Outcome.Pending,
                (s, p) =>
                {
                    var o = s.D == Decision.Commit ? Outcome.Committed : Outcome.Aborted;
                    return p == 1 ? s with { O1 = o } : s with { O2 = o };
                })
            .Terminal(s => s.O1 != Outcome.Pending && s.O2 != Outcome.Pending)
            .Never("ATOMIC", "한 참가자는 커밋하고 다른 참가자는 중단하는 일이 없다.",
                (_, a) => (a.O1, a.O2) is (Outcome.Committed, Outcome.Aborted) or (Outcome.Aborted, Outcome.Committed))
            .Rule("COMMIT-NEEDS-ALL-YES", "커밋은 모두 찬성했을 때만 정한다.", on: "Commit",
                then: (b, _) => b.V1 == Vote.Prepared && b.V2 == Vote.Prepared)
            .Reachable("CAN-COMMIT", "모두 커밋할 수 있다.", s => s.O1 == Outcome.Committed && s.O2 == Outcome.Committed)
            .Reachable("CAN-ABORT", "모두 중단할 수 있다.", s => s.O1 == Outcome.Aborted && s.O2 == Outcome.Aborted)
            .Exhaustive();

        SpecAssert.ClosedWith(report, states: 33, transitions: 58);
        SpecAssert.AllTriggeredAndFired(report);
    }
}
