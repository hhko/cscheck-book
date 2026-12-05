using CsCheck;
using CsCheckBook.C25.Sut;

namespace CsCheckBook.C25.Exercises;

/// <summary>C25 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C25Exercises
{
    /// <summary>
    /// C25-E1: Specs/QueueSpec의 명세와 apply로 BoundedQueue가 명세를 따르는지 검사하세요.
    /// Conform으로 무작위 경로를, ConformExhaustive로 모든 전이를 검사하고 상태, 전이 수를 고정하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C25-E1")]
    public void Queue_conformance()
    {
        _ = new BoundedQueue<int>(2);
        throw new NotImplementedException("과제 C25-E1을 구현하세요.");
    }

    /// <summary>C25-E2: BoundedQueueBug1을 ConformExhaustive로 검사해 가장 짧은 어긋남을 찾고, 몇 번째 단계에서 무엇이 달랐는지 확인하세요.</summary>
    [Test, Explicit, Property("Exercise", "C25-E2")]
    public void Queue_off_by_one()
    {
        _ = new BoundedQueueBug1<int>(2);
        throw new NotImplementedException("과제 C25-E2를 구현하세요.");
    }
}
