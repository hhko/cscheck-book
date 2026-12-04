using CsCheck;
using CsCheckBook.C16.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C16.Examples;

[Property("Chapter", "C16")]
public class SampleParallelExamples
{
    // <snippet id="C16-sample-parallel">
    [Test, Property("Objective", "C16-O2")]
    public void Atomic_counter_is_linearizable()
    {
        // 순차 접두부(0~10개)를 먼저 실행하고, 병렬 연산(2~5개)을 여러 스레드에 나눠 실행합니다.
        // 그 결과가 병렬 연산의 가능한 순차 순서 중 하나의 결과와 같은지 확인합니다.
        ParallelOps.Counters(() => new AtomicCounter())
            .SampleParallel(ParallelOps.Inc, equal: ParallelOps.SameValue, print: ParallelOps.Print);
    }
    // </snippet>

    // <snippet id="C16-sample-parallel-model">
    [Test, Property("Objective", "C16-O2")]
    public void Lock_free_stack_matches_a_sequential_model()
    {
        // 모델 버전: 병렬 실행한 실제 상태를, 같은 연산을 순차 순서로 적용한 모델(Stack<int>)과 비교합니다.
        Gen.Const(() => (new LockFreeStack(), new Stack<int>()))
            .SampleParallel(
                Gen.Int[0, 9].Operation<LockFreeStack, Stack<int>>(i => $"Push({i})", (s, i) => s.Push(i), (m, i) => m.Push(i)),
                Gen.Operation<LockFreeStack, Stack<int>>("TryPop()", s => s.TryPop(out _), m => m.TryPop(out _)),
                equal: (s, m) => Check.Equal(s.ToArray(), [.. m]),
                printActual: s => Check.Print(s.ToArray()), printModel: m => Check.Print(m.ToArray()));
    }
    // </snippet>

    [Test, Property("Objective", "C16-O2")]
    public async Task Model_version_finds_the_pop_race()
    {
        var e = ShouldFail.With(() => Gen.Const(() => (LockFreeStackBug1.Create(), new Stack<int>()))
            .SampleParallel(
                Gen.Int[0, 9].Operation<LockFreeStack, Stack<int>>(i => $"Push({i})", (s, i) => s.Push(i), (m, i) => m.Push(i)),
                Gen.Operation<LockFreeStack, Stack<int>>("TryPop()", s => s.TryPop(out _), m => m.TryPop(out _)),
                equal: (s, m) => Check.Equal(s.ToArray(), [.. m]),
                printActual: s => Check.Print(s.ToArray()), printModel: m => Check.Print(m.ToArray()), iter: 2_000));
        await Assert.That(e.Message).Contains("Parallel Operations: ");
    }
}
