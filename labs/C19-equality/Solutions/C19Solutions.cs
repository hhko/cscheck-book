using CsCheck;
using CsCheckBook.C19.Examples;
using CsCheckBook.C19.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C19.Solutions;

public class C19Solutions
{
    [Test, Property("Exercise", "C19-E1"), Property("Objective", "C19-O1"), Property("Objective", "C19-O2")]
    public async Task Missing_field()
    {
        var e = ShouldFail.With(() => Gens.OrderLineBug1.Equality(f => f
            .Compared((l, v) => l with { Sku = v }, Gens.Sku, name: "Sku")
            .Compared((l, v) => l with { Quantity = v }, Gens.Quantity, name: "Quantity")
            .Compared((l, v) => l with { UnitPrice = v }, Gens.Money, name: "UnitPrice")
            .Ignored((l, v) => l with { Note = v }, Gens.Note, name: "Note")));

        // 반례: Quantity만 다른 두 주문 줄이 같다고 나옵니다.
        await Assert.That(e.InnerException?.Message).Contains("Compared field 'Quantity' does not affect equality");
    }

    [Test, Property("Exercise", "C19-E2"), Property("Objective", "C19-O2")]
    public async Task Setter_overload_trap()
    {
        var e = ShouldFail.With(() => Gens.LedgerEntry.Equality(f => f
            .Compared((x, v) => x.Amount = v, Gens.Money)
            .Compared((x, v) => x.Previous = v, Gens.LedgerLeaf)));

        // 반례: 대입식 세터가 함수형 오버로드에 묶여 인스턴스 대신 받은 값을 돌려줍니다.
        await Assert.That(e.InnerException?.Message).Contains("returned the value it was given");

        Gens.LedgerEntry.Equality(f => f
            .Compared((x, v) => x.Amount = v, Gens.Money)
            .Compared((x, v) => { x.Previous = v; }, Gens.LedgerLeaf));
    }

    [Test, Property("Exercise", "C19-E3"), Property("Objective", "C19-O3"), Property("Objective", "C19-O4")]
    public void Union_equality()
    {
        Gens.Payment.Equality(f => f
            .Case<Card>(cf => cf
                .Compared((c, v) => c with { Last4 = v }, Gens.Last4)
                .Compared((c, v) => c with { Amount = v }, Gens.Money)
                .Ignored((c, v) => c with { AuthCode = v }, Gens.AuthCode))
            .Case<Cash>(cf => cf.Compared((c, v) => c with { Amount = v }, Gens.Money)));

        Gens.Discount.Equality(f => f
            .Case<Money>(m => m, mf => mf
                .Compared((m, v) => m with { Amount = v }, Gens.Amount)
                .Compared((m, v) => m with { Currency = v }, Gens.Currency))
            .Case<Voucher>(v => v, vf => vf
                .Compared((x, v) => x with { Code = v }, Gens.Sku)
                .Compared((x, v) => x with { Rate = v }, Gen.Int[1, 50].Select(r => r / 100m))));

        Gen.Select(CompareToExamples.Close, CompareToExamples.Close).Sample((a, b) =>
            Math.Sign(a.CompareTo(b)) == -Math.Sign(b.CompareTo(a)) && (a.CompareTo(b) == 0) == a.Equals(b));
    }
}
