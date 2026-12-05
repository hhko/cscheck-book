using System.Text.RegularExpressions;
using CsCheck;
using OrderFlow.Domain;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Domain;

[Property("Chapter", "C31")]
public partial class PinnedPricingTests
{
    static readonly Gen<(decimal Amount, decimal Rate)> TaxInput = Gen.Select(DomainGen.Amount, DomainGen.TaxRate);

    /// <summary>은행가 반올림과 일반 반올림(0에서 멀리)이 다른 답을 내는 입력입니다.</summary>
    static bool RoundingMatters((decimal Amount, decimal Rate) x) =>
        decimal.Round(x.Amount * x.Rate, 2, MidpointRounding.ToEven) != decimal.Round(x.Amount * x.Rate, 2, MidpointRounding.AwayFromZero);

    [GeneratedRegex("seed = \"(?<seed>[^\"]+)\"")]
    private static partial Regex SeedText { get; }

    // <snippet id="C31-single">
    /// <summary>Single로 한 번 찾아 메시지의 시드를 적어 둔 값입니다.</summary>
    const string TieSeed = "0D7kXwFntbR1";

    [Test, Property("Objective", "C31-O4")]
    public async Task Single_pins_an_input_where_bankers_rounding_matters()
    {
        // 찾기: 조건을 만족하는 값을 찾으면 시드를 담은 예외를 던집니다. 그 시드를 코드에 적습니다.
        var found = Assert.Throws<CsCheckException>(() => TaxInput.Single(RoundingMatters));
        await Assert.That(SeedText.Match(found.Message).Success).IsTrue();

        // 고정: 적어 둔 시드로 부르면 언제나 같은 값을 돌려주고 조건도 다시 확인합니다. 이 값은 회귀 예제가 됩니다.
        var (amount, rate) = TaxInput.Single(RoundingMatters, TieSeed);
        var tax = Pricing.Tax(Money.Of("USD", amount), rate).Amount;
        await Assert.That(tax).IsEqualTo(decimal.Round(amount * rate, 2, MidpointRounding.ToEven));
        await Assert.That(tax).IsNotEqualTo(decimal.Round(amount * rate, 2, MidpointRounding.AwayFromZero));
    }
    // </snippet>

    static long Cents(Money m) => decimal.ToInt64(m.Amount * 100);

    /// <summary>고정 시드로 만든 주문 200개입니다. 생성기를 바꾸면 입력도 바뀌므로 해시를 다시 정해야 합니다.</summary>
    static IEnumerable<(OrderLine[] Lines, Money Discount, decimal TaxRate)> FixedOrders()
    {
        var pcg = PCG.Parse("5a7zcxHI4Eg0");
        for (var i = 0; i < 200; i++) yield return DomainGen.QuoteInput.Generate(pcg, null, out _);
    }

    // <snippet id="C31-hash">
    public const long QuotesHash = 4351001056;

    [Test, Property("Objective", "C31-O4")]
    public void Hash_pins_two_hundred_quotes()
    {
        // 가격 엔진을 리팩터링해도 결과가 한 센트도 바뀌지 않았는지 해시 하나로 확인합니다.
        // decimal은 1.0과 1.00의 비트가 다르므로 센트(long)로 바꿔 넣습니다.
        Check.Hash(h =>
        {
            foreach (var (lines, discount, rate) in FixedOrders())
            {
                var q = Pricing.Quote(lines, discount, rate);
                h.Add(Cents(q.Subtotal));
                h.Add(Cents(q.Discount));
                foreach (var a in q.Allocations) h.Add(Cents(a));
                h.Add(Cents(q.Tax));
                h.Add(Cents(q.Total));
            }
        }, QuotesHash);
    }
    // </snippet>
}
