using System.Text.Json;
using CsCheck;
using CsCheckBook.C18.Examples;
using CsCheckBook.C18.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C18.Solutions;

[NotInParallel("SingleLimit")]
public class C18Solutions
{
    static void AddPrices(Hash h, Func<Quote, decimal> price)
    {
        foreach (var q in Quotes.Fixed()) h.Add(price(q));
    }

    [Test, Property("Exercise", "C18-E1"), Property("Objective", "C18-O1"), Property("Objective", "C18-O2")]
    public async Task Pin_pricing_engine()
    {
        Check.Hash(h => AddPrices(h, PricingEngine.Price), HashExamples.PricesHash);

        static bool Differs(Quote q) => PricingEngine.Price(q) != PricingEngineBug1.Price(q);
        var e = Assert.Throws<CsCheckException>(() => Quotes.Gen.Single(Differs));
        var seed = SingleExamples.SeedText.Match(e.Message).Groups["seed"].Value;
        await Assert.That(Differs(Quotes.Gen.Single(Differs, seed))).IsTrue();
    }

    [Test, Property("Exercise", "C18-E2"), Property("Objective", "C18-O2"), Property("Objective", "C18-O3")]
    public async Task Refactoring_regression()
    {
        const string name = nameof(Refactoring_regression);
        Check.Hash(h => AddPrices(h, PricingEngine.Price), HashExamples.PricesHash, memberName: name);
        var e = ShouldFail.With(() => Check.Hash(h => AddPrices(h, PricingEngineBug1.Price), HashExamples.PricesHash, memberName: name));

        // 반례: 할인 뒤 반올림이 빠져 1센트가 달라진 첫 가격(Actual '…' but Expected '…').
        await Assert.That(e.Message).StartsWith("Actual '");

        static int Json(decimal[] prices)
        {
            var hs = new HashStream();
            JsonSerializer.Serialize(hs, prices);
            return hs.GetHashCode();
        }
        var quotes = Quotes.Fixed();
        await Assert.That(Json([.. quotes.Select(PricingEngineBug1.Price)])).IsNotEqualTo(Json([.. quotes.Select(PricingEngine.Price)]));
    }
}
