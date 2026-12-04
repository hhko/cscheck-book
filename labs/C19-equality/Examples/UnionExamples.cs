using CsCheck;
using CsCheckBook.C19.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C19.Examples;

[Property("Chapter", "C19")]
public class UnionExamples
{
    // <snippet id="C19-case">
    internal static EqualityFields<Payment> DeclarePayment(EqualityFields<Payment> f) => f
        .Case<Card>(cf => cf
            .Compared((c, v) => c with { Last4 = v }, Gens.Last4, name: "Last4")
            .Compared((c, v) => c with { Amount = v }, Gens.Money, name: "Card.Amount")
            .Ignored((c, v) => c with { AuthCode = v }, Gens.AuthCode, name: "AuthCode"))
        .Case<Cash>(cf => cf
            .Compared((c, v) => c with { Amount = v }, Gens.Money, name: "Cash.Amount"));

    [Test, Property("Objective", "C19-O3")]
    public void Closed_hierarchy_cases()
    {
        // 경우(Case)마다 필드를 선언합니다. 그 경우의 값에만 필드 검사를 하고,
        // 서로 다른 경우의 두 값은 같지 않아야 한다(경우 구분이 동등성에 들어간다)는 것도 확인합니다.
        Gens.Payment.Equality(DeclarePayment);
    }
    // </snippet>

    // <snippet id="C19-union-field">
    [Test, Property("Objective", "C19-O3")]
    public void Record_with_a_sum_typed_field()
    {
        // Union(down, up)은 합 타입 필드로 내려가는 빌더를 돌려주고, Case로 각 경우를 선언합니다.
        // 빌더는 EqualityFields<Order>로 암시적으로 바뀌므로 그대로 돌려주면 됩니다.
        Gens.Order.Equality(f => f
            .Compared((o, v) => o with { Id = v }, Gens.Sku, name: "Id")
            .Union(o => o.Payment, (o, p) => o with { Payment = p })
                .Case<Card>(cf => cf
                    .Compared((c, v) => c with { Last4 = v }, Gens.Last4, name: "Last4")
                    .Compared((c, v) => c with { Amount = v }, Gens.Money, name: "Card.Amount")
                    .Ignored((c, v) => c with { AuthCode = v }, Gens.AuthCode, name: "AuthCode"))
                .Case<Cash>(cf => cf
                    .Compared((c, v) => c with { Amount = v }, Gens.Money, name: "Cash.Amount")));
    }
    // </snippet>

    // <snippet id="C19-csharp-union">
    [Test, Property("Objective", "C19-O3")]
    public void Csharp_union_cases()
    {
        // C# 15 union의 경우는 union의 하위 타입이 아니므로, Case에 경우 → union 변환(m => m)을 넘깁니다.
        Gens.Discount.Equality(f => f
            .Case<Money>(m => m, mf => mf
                .Compared((m, v) => m with { Amount = v }, Gens.Amount, name: "Amount")
                .Compared((m, v) => m with { Currency = v }, Gens.Currency, name: "Currency"))
            .Case<Voucher>(v => v, vf => vf
                .Compared((x, v) => x with { Code = v }, Gens.Sku, name: "Code")
                .Compared((x, v) => x with { Rate = v }, Gen.Int[1, 50].Select(r => r / 100m), name: "Rate")));
    }
    // </snippet>

    /// <summary>금액만 보는 비교자: 카드와 현금이 금액이 같으면 같다고 봅니다.</summary>
    sealed class SameAmount : IEqualityComparer<Payment>
    {
        static Money AmountOf(Payment p) => p switch
        {
            Card c => c.Amount,
            Cash c => c.Amount,
        };
        public bool Equals(Payment? a, Payment? b) => a is not null && b is not null && AmountOf(a) == AmountOf(b);
        public int GetHashCode(Payment p) => AmountOf(p).GetHashCode();
    }

    [Test, Property("Objective", "C19-O3")]
    public async Task Comparer_that_conflates_cases_is_found()
    {
        // IEqualityComparer를 넘기면 Equals, GetHashCode 대신 비교자를 검사합니다.
        Check.Equality(Gens.Sku, StringComparer.OrdinalIgnoreCase);

        // 금액이 자주 겹치도록 좁은 생성기를 씁니다. 다른 경우(카드, 현금)가 같다고 나오면 실패합니다.
        var money = Gen.Int[0, 2].Select(i => new Money(i, "KRW"));
        var payments = Gen.OneOf<Payment>(
            Gen.Select(Gens.Last4, money, Gens.AuthCode, (l, m, a) => new Card(l, m, a)),
            money.Select(m => new Cash(m)));
        var e = ShouldFail.With(() => payments.Equality(new SameAmount(), f => f
            .Case<Card>(cf => cf.Compared((c, v) => c with { Amount = v }, Gens.Money, name: "Card.Amount")
                .Ignored((c, v) => c with { Last4 = v }, Gens.Last4, name: "Last4")
                .Ignored((c, v) => c with { AuthCode = v }, Gens.AuthCode, name: "AuthCode"))
            .Case<Cash>(cf => cf.Compared((c, v) => c with { Amount = v }, Gens.Money, name: "Cash.Amount"))));
        await Assert.That(e.InnerException?.Message).Contains("different declared cases compare equal");
    }
}
