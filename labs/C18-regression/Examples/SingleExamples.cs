using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.C18.Sut;

namespace CsCheckBook.C18.Examples;

/// <summary>Single(predicate)는 전역 Check.SingleLimit을 읽으므로, 이 값을 바꾸는 테스트와 함께 돌지 않게 묶습니다.</summary>
[Property("Chapter", "C18"), NotInParallel("SingleLimit")]
public partial class SingleExamples
{
    [GeneratedRegex("seed = \"(?<seed>[^\"]+)\"")]
    internal static partial Regex SeedText { get; }

    static bool RoundingMatters(Quote q) => PricingEngine.Price(q) != PricingEngineBug1.Price(q);

    // <snippet id="C18-single">
    [Test, Property("Objective", "C18-O1")]
    public async Task Find_an_example_then_pin_it_with_the_seed()
    {
        // 1. 찾기: Single(predicate)는 조건을 만족하는 값을 찾으면 그 시드를 담은 예외를 던집니다(찾지 못해도 던집니다).
        var found = Assert.Throws<CsCheckException>(() => Quotes.Gen.Single(RoundingMatters));
        await Assert.That(found.Message).StartsWith("Single Quote seed = ");

        // 2. 고정: 메시지의 시드를 코드에 적어 Single(predicate, seed)로 부르면 같은 값을 돌려주고, 조건도 다시 확인합니다.
        var seed = SeedText.Match(found.Message).Groups["seed"].Value;
        var quote = Quotes.Gen.Single(RoundingMatters, seed);
        await Assert.That(PricingEngine.Price(quote)).IsNotEqualTo(PricingEngineBug1.Price(quote));
    }
    // </snippet>

    [Test, Property("Objective", "C18-O1")]
    public async Task Single_gives_up_after_SingleLimit_tries()
    {
        // SingleLimit(기본 1,000,000, 환경변수 CsCheck_SingleLimit)번 안에 찾지 못하면 "not found"로 끝납니다.
        var old = Check.SingleLimit;
        try
        {
            Check.SingleLimit = 1_000;
            var e = Assert.Throws<CsCheckException>(() => Gen.Int[0, 9].Single(i => i > 9));
            await Assert.That(e.Message).IsEqualTo("Single not found after 1000 tries");
        }
        finally
        {
            Check.SingleLimit = old;
        }
    }
}
