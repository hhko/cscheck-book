using CsCheck;
using CsCheckBook.C03.Examples;
using CsCheckBook.C03.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C03.Facts;

[Property("Chapter", "C03")]
public class C03Facts
{
    [Test, Property("Qa", "C03-F2"), Property("Objective", "C03-O2")]
    public async Task Seed_recreates_the_same_input()
    {
        // 시드는 생성기 입력을 정합니다. 같은 시드로 값을 하나 뽑으면 실패 메시지의 반례와 같은 값이 나옵니다.
        var e = ShouldFail.With(() => FailureMessageExamples.Pairs.Sample(
            (a, b) => FailureMessageExamples.DistanceRule(AbsDistanceBug1.Of, a, b), iter: 10_000));
        var seed = ShouldFail.SeedOf(e);

        (int, int) replayed = default;
        FailureMessageExamples.Pairs.Sample(t => { replayed = t; return true; }, seed: seed, iter: 1, threads: 1);
        await Assert.That(Check.Print(replayed)).IsEqualTo(FailureMessageExamples.CounterexampleOf(e));
    }
}
