using CsCheck;
using CsCheckBook.Common;

namespace CsCheckBook.C26.Specs;

public class CaseStudyTests
{
    // <snippet id="C26-deadlock">
    [Test, Property("Objective", "C26-O1"), Property("Objective", "C26-O2")]
    public async Task Notify_one_deadlocks_without_any_requirement()
    {
        // 생산자 하나, 소비자 둘, 용량 1. 소비자가 깨운 것이 다른 소비자이면 생산자는 계속 잠들어 있습니다.
        // 할 일이 없는 상태는 요구사항 없이도 교착으로 세고, DeadlockTrace가 가는 길을 보여 줍니다.
        var report = BlockingQueueMini.Create(BlockingQueueMini.Notify.One, producers: 1, consumers: 2, capacity: 1).Exhaustive();
        Out.WriteLine(report.ToString());
        Out.WriteLine(report.DeadlockTrace ?? "");
        await Assert.That(report.Closed).IsTrue();
        await Assert.That(report.DeadlockStates).IsGreaterThan(0);
        await Assert.That(report.Deadlock!.Steps[^1].After.Waiting).IsEqualTo(0b111);   // 셋 다 기다림

        // notifyAll로 바꾸면 같은 설정에서 교착이 없습니다.
        var fixedReport = BlockingQueueMini.Create(BlockingQueueMini.Notify.All, producers: 1, consumers: 2, capacity: 1).Exhaustive();
        await Assert.That(fixedReport.DeadlockStates).IsEqualTo(0);
    }
    // </snippet>

    // <snippet id="C26-sweep">
    [Test, Property("Objective", "C26-O1"), Property("Objective", "C26-O2")]
    public async Task Sweep_checks_the_closed_form_over_many_configurations()
    {
        // 하나의 경로보다 강한 확인: 설정 여러 개에 걸쳐 닫힌 식의 예측과 전수 탐색 결과가 같은지 봅니다.
        List<string> mismatches = [];
        for (var p = 1; p <= 2; p++)
            for (var c = 1; c <= 2; c++)
                for (var cap = 1; cap <= 2; cap++)
                {
                    var report = BlockingQueueMini.Create(BlockingQueueMini.Notify.One, p, c, cap).Exhaustive();
                    var free = report.Closed && report.DeadlockStates == 0;
                    if (free != BlockingQueueMini.PredictedDeadlockFree(p, c, cap)) mismatches.Add($"p={p} c={c} cap={cap}");
                }
        await Assert.That(mismatches).IsEmpty();
    }
    // </snippet>
}
