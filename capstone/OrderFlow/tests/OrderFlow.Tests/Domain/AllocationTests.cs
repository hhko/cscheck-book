using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Domain;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Domain;

[Property("Chapter", "C31")]
public class AllocationTests
{
    static readonly Gen<(OrderLine[] Lines, Money Discount)> Input =
        DomainGen.QuoteInput.Select(q => (q.Lines, q.Discount.Amount > Pricing.Subtotal(q.Lines).Amount ? Pricing.Subtotal(q.Lines) : q.Discount));

    /// <summary>흔한 첫 구현: 라인마다 비례 몫을 따로 반올림합니다. 반올림 오차가 쌓여 합계가 할인과 어긋납니다.</summary>
    static Money[] AllocateByRounding(Money discount, OrderLine[] lines)
    {
        var subtotal = lines.Sum(l => l.Amount.Amount);
        return [.. lines.Select(l => Money.Of(discount.Currency, decimal.Round(discount.Amount * l.Amount.Amount / subtotal, 2)))];
    }

    // <snippet id="C31-allocation">
    [Test, Property("Objective", "C31-O3"), Property("Rule", "BR-012")]
    public void Allocation_sums_to_the_discount_and_follows_line_amounts()
    {
        Input.Sample(x =>
        {
            var shares = Pricing.Allocate(x.Discount, x.Lines);
            var subtotal = x.Lines.Sum(l => l.Amount.Amount);
            var exactSum = shares.Sum(s => s.Amount) == x.Discount.Amount;
            // 비례: 몫마다 정확한 비례 값과 1센트 미만으로 차이 납니다.
            var proportional = x.Lines.Zip(shares).All(p => Math.Abs(p.Second.Amount - x.Discount.Amount * p.First.Amount.Amount / subtotal) < 0.01m);
            // 단조: 라인 금액이 더 크면 몫이 작지 않습니다. 금액이 같은 라인끼리는 남은 1센트를 한쪽만 받을 수 있으므로 같을 필요가 없습니다(D-027).
            var monotone = x.Lines.Zip(shares).All(p => x.Lines.Zip(shares).All(q => p.First.Amount.Amount <= q.First.Amount.Amount || p.Second.Amount >= q.Second.Amount));
            return exactSum && proportional && monotone;
        });
    }

    [Test, Property("Objective", "C31-O3")]
    public async Task Rounding_each_share_loses_cents()
    {
        // 라인마다 반올림하면 합계 보존이 깨집니다. 실패 메시지의 시드로 같은 반례를 다시 만들 수 있습니다.
        var e = ShouldFail.With(() => Input.Sample(x => AllocateByRounding(x.Discount, x.Lines).Sum(s => s.Amount) == x.Discount.Amount, iter: 10_000));
        await Assert.That(e.Message).Contains("to reproduce");
    }
    // </snippet>

    // <snippet id="C31-rounding">
    [Test, Property("Objective", "C31-O3"), Property("Rule", "BR-014")]
    public async Task Tax_uses_bankers_rounding_at_the_cent()
    {
        // 경계 예제: 정확히 반 센트인 값은 짝수 쪽으로 갑니다.
        await Assert.That(Pricing.Tax(Money.Of("KRW", 0.25m), 0.1m).Amount).IsEqualTo(0.02m);
        await Assert.That(Pricing.Tax(Money.Of("KRW", 0.35m), 0.1m).Amount).IsEqualTo(0.04m);
        await Assert.That(Pricing.Tax(Money.Of("KRW", 0.26m), 0.1m).Amount).IsEqualTo(0.03m);

        // 속성: 반올림 오차는 반 센트 이하이고, 딱 반 센트면 결과 센트가 짝수입니다.
        Gen.Select(DomainGen.Amount, DomainGen.TaxRate).Sample((amount, rate) =>
        {
            var tax = Pricing.Tax(Money.Of("USD", amount), rate).Amount;
            var error = Math.Abs(amount * rate - tax);
            return error < 0.005m || (error == 0.005m && decimal.ToInt64(tax * 100) % 2 == 0);
        });
    }
    // </snippet>
}
