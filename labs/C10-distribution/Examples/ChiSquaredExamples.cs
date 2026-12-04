using CsCheck;
using CsCheckBook.C10.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C10.Examples;

[Property("Chapter", "C10")]
public class ChiSquaredExamples
{
    // <snippet id="C10-chi-squared">
    [Test, Property("Objective", "C10-O2")]
    public void Chi_squared_accepts_a_uniform_generator()
    {
        // 0~3을 600번 뽑으면 칸마다 150번이 기대 도수입니다.
        int[] expected = [150, 150, 150, 150];
        Gen.Int[0, 3].Array[600].Select(sample => Tally.Of(4, sample))
            .Sample(actual => Check.ChiSquared(expected, actual), iter: 5);
    }
    // </snippet>

    [Test, Property("Objective", "C10-O2")]
    public async Task Chi_squared_rejects_a_skewed_generator()
    {
        // Frequency로 0을 두 배 자주 내는 생성기는 균등 분포 검정을 통과하지 못합니다.
        int[] expected = [150, 150, 150, 150];
        var skewed = Gen.Frequency((2, Gen.Const(0)), (1, Gen.Int[1, 3]));
        var e = ShouldFail.With(() => skewed.Array[600].Select(sample => Tally.Of(4, sample))
            .Sample(actual => Check.ChiSquared(expected, actual), iter: 5));
        await Assert.That(e.InnerException?.Message).Contains("Chi-squared standard deviation");
    }

    [Test, Property("Objective", "C10-O2")]
    public void Reservoir_sampler_picks_every_item_equally()
    {
        // 10개 중 3개를 3,000번 뽑으면 원소마다 900번이 기대 도수입니다.
        int[] expected = [.. Enumerable.Repeat(900, 10)];
        Tally.Inclusions(ReservoirSampler.Sample, n: 10, k: 3, trials: 3_000)
            .Sample(actual => Check.ChiSquared(expected, actual), iter: 5);
    }

    [Test, Property("Objective", "C10-O2")]
    public async Task Chi_squared_finds_the_biased_sampler()
    {
        int[] expected = [.. Enumerable.Repeat(900, 10)];
        var e = ShouldFail.With(() => Tally.Inclusions(ReservoirSamplerBug1.Sample, n: 10, k: 3, trials: 3_000)
            .Sample(actual => Check.ChiSquared(expected, actual), iter: 5));
        await Assert.That(e.InnerException?.Message).Contains("Chi-squared standard deviation");
    }
}
