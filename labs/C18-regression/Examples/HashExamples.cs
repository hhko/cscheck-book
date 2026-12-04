using CsCheck;
using CsCheckBook.C18.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C18.Examples;

[Property("Chapter", "C18")]
public class HashExamples
{
    /// <summary>PricingEngine이 Quotes.Fixed()에 낸 가격 1,000개의 해시입니다. 처음에 expected 없이 실행해 얻었습니다.</summary>
    public const long PricesHash = 7570070232;

    static void AddPrices(Hash hash, Func<Quote, decimal> price)
    {
        foreach (var q in Quotes.Fixed()) hash.Add(price(q));
    }

    // <snippet id="C18-hash">
    [Test, Property("Objective", "C18-O2"), Property("Practice", "BP-010")]
    public void Pin_the_engine_output_with_a_hash()
    {
        // 리팩터링 전에 결과를 고정합니다. 해시가 같으면 1,000개 가격이 모두 같습니다.
        Check.Hash(h => AddPrices(h, PricingEngine.Price), PricesHash);
    }

    [Test, Property("Objective", "C18-O2"), Property("Practice", "BP-010")]
    public void Refactored_engine_keeps_the_same_hash()
    {
        Check.Hash(h => AddPrices(h, PricingEngineRefactored.Price), PricesHash);
    }
    // </snippet>

    [Test, Property("Objective", "C18-O2")]
    public async Task Without_expected_it_reports_the_hash_to_pin()
    {
        // expected를 비우면(0) 계산한 해시를 알려 주며 실패합니다. 그 값을 코드에 적어 고정합니다.
        var e = Assert.Throws<CsCheckException>(() => Check.Hash(h => AddPrices(h, PricingEngine.Price)));
        await Assert.That(e.Message).IsEqualTo($"Hash is {PricesHash}");
    }

    // <snippet id="C18-hash-first-difference">
    [Test, Property("Objective", "C18-O2")]
    public async Task Cached_values_report_the_first_difference()
    {
        // 올바른 실행은 값을 로컬 캐시(%LOCALAPPDATA%/CsCheck/…/파일.메서드=해시.has)에 저장합니다.
        // 같은 이름으로 해시가 다른 실행을 하면, 캐시와 하나씩 비교해 처음 달라진 값을 보고합니다.
        const string name = nameof(Cached_values_report_the_first_difference);
        Check.Hash(h => AddPrices(h, PricingEngine.Price), PricesHash, memberName: name);
        var e = Assert.Throws<CsCheckException>(() => Check.Hash(h => AddPrices(h, PricingEngineBug1.Price), PricesHash, memberName: name));

        var first = Quotes.Fixed().First(q => PricingEngine.Price(q) != PricingEngineBug1.Price(q));
        await Assert.That(e.Message).StartsWith($"Actual '{PricingEngineBug1.Price(first)}' but Expected '{PricingEngine.Price(first)}'");
    }
    // </snippet>

    [Test, Property("Objective", "C18-O2")]
    public async Task Without_a_cache_it_reports_both_hashes()
    {
        // 캐시 파일이 없는 이름이면 값 비교 없이 두 해시만 알려 줍니다.
        var e = Assert.Throws<CsCheckException>(() => Check.Hash(h => AddPrices(h, PricingEngineBug1.Price), PricesHash,
            memberName: "NoCache_" + Guid.NewGuid().ToString("N")));
        await Assert.That(e.Message).StartsWith("Actual ").And.EndsWith($"but expected {PricesHash}");
    }

    /// <summary>더하는 순서만 다른 두 합계: 실수 오차로 마지막 비트가 다를 수 있습니다.</summary>
    static IEnumerable<(double Forward, double Backward)> Sums()
    {
        var pcg = PCG.Parse("5a7zcxHI4Eg0");
        Gen<double[]> gen = Gen.Double[0, 1].Array[10, 50];
        for (var i = 0; i < 200; i++)
        {
            var xs = gen.Generate(pcg, null, out _);
            yield return (xs.Sum(), xs.Reverse().Sum());
        }
    }

    public const long SumsHash = 8897772176755199193;

    // <snippet id="C18-hash-rounding">
    [Test, Property("Objective", "C18-O2")]
    public async Task Rounding_ignores_floating_point_noise()
    {
        // decimalPlaces(또는 significantFigures)를 주면 double, float, decimal을 반올림해 더합니다.
        // 반올림 경계에서 가장 먼 오프셋을 골라 해시에 담으므로, 마지막 비트 차이는 해시를 바꾸지 않습니다.
        Check.Hash(h => { foreach (var s in Sums()) h.Add(s.Forward); }, SumsHash, decimalPlaces: 9);
        Check.Hash(h => { foreach (var s in Sums()) h.Add(s.Backward); }, SumsHash, decimalPlaces: 9);
        await Assert.That(Sums().Any(s => s.Forward != s.Backward)).IsTrue();
    }
    // </snippet>
}
