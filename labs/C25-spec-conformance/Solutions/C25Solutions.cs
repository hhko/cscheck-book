using CsCheck;
using CsCheckBook.C25.Specs;
using CsCheckBook.C25.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C25.Solutions;

public class C25Solutions
{
    [Test, Property("Exercise", "C25-E1"), Property("Objective", "C25-O1"), Property("Objective", "C25-O2")]
    public void Queue_conformance()
    {
        QueueSpec.Create().Conform(() => new BoundedQueue<int>(QueueSpec.Capacity), QueueSpec.Apply, iter: 500);

        var report = QueueSpec.Create().ConformExhaustive(() => new BoundedQueue<int>(QueueSpec.Capacity), QueueSpec.Apply);
        SpecAssert.ClosedWith(report, states: 12, transitions: 36);
    }

    [Test, Property("Exercise", "C25-E2"), Property("Objective", "C25-O2")]
    public async Task Queue_off_by_one()
    {
        var e = ShouldFail.With(() => QueueSpec.Create().ConformExhaustive(() => new BoundedQueueBug1<int>(QueueSpec.Capacity), QueueSpec.Apply));

        // 전수 탐색은 너비 우선이라 축소 없이도 가장 짧은 경로를 줍니다: 가득 찬 뒤 세 번째 Enqueue를 받아들입니다.
        await Assert.That(e.Message).Contains("Implementation diverged from the specification at step 3");
        await Assert.That(e.Message).Contains("Reason: accepted=True items=[111]");
    }
}
