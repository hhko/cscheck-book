using CsCheck;
using CsCheckBook.C16.Sut;

namespace CsCheckBook.C16.Exercises;

/// <summary>C16 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C16Exercises
{
    /// <summary>C16-E1: Gen.Operation&lt;Counter&gt;("Inc", …)와 SampleParallel로 RacyCounter의 경쟁 조건을 찾고, AtomicCounter는 통과하는지 확인하세요.</summary>
    [Test, Explicit, Property("Exercise", "C16-E1")]
    public void Racy_counter_is_not_linearizable()
    {
        _ = new RacyCounter();
        throw new NotImplementedException("과제 C16-E1을 구현하세요.");
    }

    /// <summary>C16-E2: LockFreeStackBug1.Create()의 선형화 위반을 SampleParallel로 찾고, 시드와 스레드 접미사로 재생하세요.</summary>
    [Test, Explicit, Property("Exercise", "C16-E2")]
    public void Lock_free_stack_race_and_replay()
    {
        _ = LockFreeStackBug1.Create();
        throw new NotImplementedException("과제 C16-E2를 구현하세요.");
    }

    /// <summary>C16-E3: LockFreeStack과 Stack&lt;int&gt; 모델로 모델 버전 SampleParallel을 작성하세요.</summary>
    [Test, Explicit, Property("Exercise", "C16-E3")]
    public void Model_version_parallel_test()
    {
        _ = new LockFreeStack();
        throw new NotImplementedException("과제 C16-E3을 구현하세요.");
    }
}
