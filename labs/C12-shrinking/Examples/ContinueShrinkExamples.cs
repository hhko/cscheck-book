using CsCheck;
using CsCheckBook.C12.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C12.Examples;

[Property("Chapter", "C12")]
public class ContinueShrinkExamples
{
    // <snippet id="C12-continue-shrink">
    [Test, Property("Objective", "C12-O3")]
    public async Task Seed_continues_shrinking_from_the_last_failure()
    {
        var gen = Gen.Int[0, 100].Select(Gen.Int[0, 100]);

        // 짧게 돌리면 반례가 덜 줄어들 수 있습니다. 실패 확률이 한 번에 약 1.8%라 1,000번은 돌려야 실패를 확실히 찾습니다.
        var first = ShouldFail.With(() => gen.Sample(ShrinkTargets.DifferenceIsNotOne, iter: 1_000));

        // 그 시드를 seed:로 넘기면 그 반례에서 출발해 축소를 이어 갑니다.
        var seed = ShouldFail.SeedOf(first);
        var second = ShouldFail.With(() => gen.Sample(ShrinkTargets.DifferenceIsNotOne, seed: seed, iter: 300_000));

        // 크기는 두 수의 합입니다. 최소 반례는 (10, 9)입니다.
        await Assert.That(Counterexample.LastLine(second)).IsEqualTo("(10, 9)");
    }
    // </snippet>

    [Test, Property("Objective", "C12-O3")]
    public async Task Default_seed_comes_from_the_environment()
    {
        // seed:를 생략하면 Check.Seed(환경변수 CsCheck_Seed)를 씁니다. CI에서 축소를 이어 갈 때 환경변수로 넘깁니다.
        var fromEnvironment = Environment.GetEnvironmentVariable("CsCheck_Seed");
        await Assert.That(Check.Seed is null).IsEqualTo(string.IsNullOrWhiteSpace(fromEnvironment));
    }
}
