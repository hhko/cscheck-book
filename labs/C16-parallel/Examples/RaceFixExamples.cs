using CsCheck;
using CsCheckBook.C16.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C16.Examples;

[Property("Chapter", "C16")]
public class RaceFixExamples
{
    [Test, Property("Objective", "C16-O4")]
    public async Task Find_the_race_then_fix_it()
    {
        // 1. 찾기: 읽기-쓰기 사이가 벌어진 카운터는 병렬 Inc에서 값을 잃습니다.
        var e = ShouldFail.With(() => ParallelOps.Counters(() => new RacyCounter())
            .SampleParallel(ParallelOps.Inc, equal: ParallelOps.SameValue, print: ParallelOps.Print, iter: 2_000));
        await Assert.That(e.Message).Contains("Inc");

        // 2. 고치기: 읽기-더하기-쓰기를 Interlocked.Increment 하나로 합치면 같은 검사를 통과합니다.
        ParallelOps.Counters(() => new AtomicCounter())
            .SampleParallel(ParallelOps.Inc, equal: ParallelOps.SameValue, print: ParallelOps.Print, iter: 2_000);
    }
}
