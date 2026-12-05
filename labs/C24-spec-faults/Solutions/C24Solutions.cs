using CsCheck;
using CsCheckBook.Common;

namespace CsCheckBook.C24.Solutions;

public class C24Solutions
{
    public enum Gate { None, Coin, Pass, Blocked }

    public readonly record struct Turnstile(bool Locked, Gate Last);

    [Test, Property("Exercise", "C24-E1"), Property("Objective", "C24-O1"), Property("Objective", "C24-O2")]
    public void Fault_table()
    {
        var report = Spec.From(new Turnstile(true, Gate.None))
            .Action("Coin", t => t.Locked, _ => new(false, Gate.Coin))
            .Action("Push", t => t.Locked ? t with { Last = Gate.Blocked } : new(true, Gate.Pass))
            .Never("NO-FREE-PASS", "잠긴 상태에서는 지나갈 수 없다.", (b, a) => b.Locked && a.Last == Gate.Pass)
            .Never("PAID-PASSES", "돈을 내면 지나갈 수 있다.", on: "Push", (b, a) => !b.Locked && a.Last == Gate.Blocked)
            .Rule("LOCKS-AFTER-PASS", "지나가면 다시 잠긴다.", on: "Push", when: (_, a) => a.Last == Gate.Pass, then: (_, a) => a.Locked)
            .Fault("free pass", on: "Push", (b, a) => b.Locked ? new(true, Gate.Pass) : a)
            .Fault("eats the coin", on: "Push", (b, a) => b.Locked ? a : new(true, Gate.Blocked))
            .Fault("stays open", on: "Push", (b, a) => b.Locked ? a : new(false, Gate.Pass))
            .Faults();

        SpecAssert.CaughtBy(report,
            ("free pass", "NO-FREE-PASS"),
            ("eats the coin", "PAID-PASSES"),
            ("stays open", "LOCKS-AFTER-PASS"));
    }

    public readonly record struct Seats(int Booked, bool Refused);

    static Spec<Seats> Booking(bool complete)
    {
        var spec = Spec.From(new Seats(0, false))
            .Action("Book", s => s.Booked < 2 ? new(s.Booked + 1, false) : s with { Refused = true })
            .Action("Cancel", s => s.Booked > 0, s => new(s.Booked - 1, false))
            .Invariant("NO-OVERBOOK", "좌석 수보다 많이 예약하지 않는다.", s => s.Booked <= 2);
        if (complete)
            spec = spec
                .Rule("CANCEL-FREES", "취소하면 자리가 하나 빈다.", on: "Cancel", then: (b, a) => a.Booked == b.Booked - 1)
                .Never("FREE-SEAT-BOOKS", "빈자리가 있으면 예약은 거절되지 않는다.", on: "Book", (b, a) => b.Booked < 2 && a.Refused);
        return spec
            .Fault("overbook", on: "Book", (b, _) => new(b.Booked + 1, false))
            .Fault("cancel keeps seat", on: "Cancel", (b, _) => b)
            .Fault("refuse when free", on: "Book", (b, _) => b with { Refused = true });
    }

    [Test, Property("Exercise", "C24-E2"), Property("Objective", "C24-O2"), Property("Objective", "C24-O3")]
    public async Task Missing_requirement()
    {
        // 요구사항이 안전 하나뿐이면 두 결함이 잡히지 않습니다. 탐색이 닫혔으므로 "못 잡는다"가 증명된 것입니다.
        var before = Booking(complete: false).Faults(throwOnUncaught: false);
        await Assert.That(before.Uncaught).IsEquivalentTo(["cancel keeps seat", "refuse when free"]);

        // 빠진 결과 요구사항(CANCEL-FREES)과 퇴화 방지 짝(FREE-SEAT-BOOKS)을 더합니다.
        SpecAssert.CaughtBy(Booking(complete: true).Faults(),
            ("overbook", "NO-OVERBOOK"),
            ("cancel keeps seat", "CANCEL-FREES"),
            ("refuse when free", "FREE-SEAT-BOOKS"));
    }
}
