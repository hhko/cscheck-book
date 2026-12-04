using CsCheck;
using CsCheckBook.C16.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C16.Examples;

[Property("Chapter", "C16")]
public class ReplayExamples
{
    // <snippet id="C16-replay">
    [Test, Property("Objective", "C16-O3"), Property("Practice", "BP-009")]
    public async Task Replay_the_failure_with_the_thread_suffix()
    {
        var counters = ParallelOps.Counters(() => new RacyCounter());
        var first = ShouldFail.With(() => counters.SampleParallel(ParallelOps.Inc, equal: ParallelOps.SameValue,
            print: ParallelOps.Print, maxSequentialOperations: 0, iter: 2_000));

        // 시드 뒤에 "On Threads:"의 스레드 배치를 [0,1] 꼴로 붙이면 같은 연산을 같은 스레드 배치로 다시 돌립니다.
        // 경쟁은 타이밍에 달려 있어 한 번에 재현되지 않을 수 있으므로, replay 횟수만큼 실패할 때까지 되풀이합니다.
        var seed = ShouldFail.SeedOf(first) + ParallelOps.ThreadSuffix(first);
        var replayed = ShouldFail.With(() => counters.SampleParallel(ParallelOps.Inc, equal: ParallelOps.SameValue,
            print: ParallelOps.Print, maxSequentialOperations: 0, seed: seed, iter: 1, replay: 1_000));
        await Assert.That(replayed.Message).Contains("Parallel Operations: ");
    }
    // </snippet>

    [Test, Property("Objective", "C16-O3"), Property("Practice", "BP-009")]
    public async Task Replay_count_defaults_to_Check_Replay()
    {
        // replay:를 생략하면 Check.Replay(기본 100, 환경변수 CsCheck_Replay)만큼 되풀이합니다.
        if (Environment.GetEnvironmentVariable("CsCheck_Replay") is null)
            await Assert.That(Check.Replay).IsEqualTo(100);
    }
}
