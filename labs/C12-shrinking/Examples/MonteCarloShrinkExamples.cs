using CsCheck;
using CsCheckBook.C12.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C12.Examples;

[Property("Chapter", "C12")]
public class MonteCarloShrinkExamples
{
    static readonly Gen<int[]> Values = Gen.Int[0, 1_000].Array[0, 10];

    // <snippet id="C12-monte-carlo">
    [Test, Property("Objective", "C12-O1")]
    public async Task Shrinking_keeps_generating_and_shares_the_smallest_failure()
    {
        // 첫 실패 뒤에도 여러 스레드가 계속 무작위로 값을 만듭니다. 크기가 지금 최소 실패보다 작은 값만 시험하고,
        // 실패하면 새 최소로 공유합니다. 크기가 작지 않아 시험하지 않은 값이 skipped입니다.
        var e = ShouldFail.With(() => Values.Sample(ShrinkTargets.AllBelow900, iter: 200_000));
        var (shrinks, skipped, total) = Counterexample.Counts(e);

        await Assert.That(shrinks).IsGreaterThanOrEqualTo(1);
        await Assert.That(skipped).IsGreaterThan(0);
        await Assert.That(total).IsEqualTo(200_000);
        // 배열 크기는 길이가 먼저, 값이 다음입니다. 그래서 반례는 원소 하나, 가장 작은 실패값으로 줄어듭니다.
        await Assert.That(Counterexample.LastLine(e)).IsEqualTo("[900]");
    }
    // </snippet>

    [Test, Property("Objective", "C12-O1")]
    public async Task Single_thread_shrinks_to_the_same_minimum()
    {
        // 스레드 수는 속도만 바꿉니다. 한 스레드로도 같은 최소 반례에 닿습니다.
        var e = ShouldFail.With(() => Values.Sample(ShrinkTargets.AllBelow900, iter: 200_000, threads: 1));
        await Assert.That(Counterexample.LastLine(e)).IsEqualTo("[900]");
    }
}
