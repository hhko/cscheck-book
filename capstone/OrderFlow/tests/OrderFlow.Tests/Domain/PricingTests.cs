using CsCheck;
using OrderFlow.Domain;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Domain;

[Property("Chapter", "C31")]
public class PricingTests
{
    static long Cents(decimal amount) => decimal.ToInt64(amount * 100);

    // <snippet id="C31-oracle">
    [Test, Property("Objective", "C31-O2"), Property("Rule", "BR-010")]
    public void Subtotal_matches_an_integer_cent_oracle()
    {
        // 오라클: 같은 값을 다른 방법(정수 센트 합)으로 계산해 비교합니다.
        DomainGen.Lines.Sample(o =>
            Cents(Pricing.Subtotal(o.Lines).Amount) == o.Lines.Sum(l => Cents(l.UnitPrice.Amount) * l.Quantity.Value));
    }
    // </snippet>

    [Test, Property("Objective", "C31-O2"), Property("Rule", "BR-011")]
    public void Discount_never_exceeds_the_subtotal()
    {
        DomainGen.QuoteInput.Sample(q =>
        {
            var quote = Pricing.Quote(q.Lines, q.Discount, q.TaxRate);
            return quote.Discount.Amount <= quote.Subtotal.Amount
                && quote.Discount.Amount == Math.Min(q.Discount.Amount, quote.Subtotal.Amount);
        });
    }

    // <snippet id="C31-invariant">
    [Test, Property("Objective", "C31-O2"), Property("Rule", "BR-015")]
    public void Total_is_subtotal_minus_discount_plus_tax_and_not_negative()
    {
        // 불변식: 어떤 입력에서도 지켜져야 하는 관계를 씁니다.
        DomainGen.QuoteInput.Sample(q =>
        {
            var quote = Pricing.Quote(q.Lines, q.Discount, q.TaxRate);
            return quote.Total == quote.Subtotal - quote.Discount + quote.Tax && quote.Total.Amount >= 0m;
        });
    }
    // </snippet>

    static string Signature(PriceQuote quote, OrderLine[] lines) =>
        string.Join("|", lines.Zip(quote.Allocations, (l, a) => $"{l.Sku}:{l.UnitPrice}:{l.Quantity}={a}").Order(StringComparer.Ordinal))
        + $"#{quote.Total}";

    // <snippet id="C31-metamorphic">
    [Test, Property("Objective", "C31-O2"), Property("Rule", "BR-013")]
    public void Line_order_does_not_change_the_quote()
    {
        // 메타모픽: 정답을 몰라도, 입력을 섞은 결과가 원래 결과와 같아야 한다는 관계는 압니다.
        DomainGen.QuoteInput
            .SelectMany(q => Gen.Shuffle(q.Lines).Select(shuffled => (q, shuffled)))
            .Sample(x =>
            {
                var (q, shuffled) = x;
                return Signature(Pricing.Quote(q.Lines, q.Discount, q.TaxRate), q.Lines)
                    == Signature(Pricing.Quote(shuffled, q.Discount, q.TaxRate), shuffled);
            });
    }
    // </snippet>
}
