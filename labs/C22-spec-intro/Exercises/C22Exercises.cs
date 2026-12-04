using CsCheck;
using CsCheckBook.C22.Sut;

namespace CsCheckBook.C22.Exercises;

/// <summary>C22 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C22Exercises
{
    /// <summary>
    /// C22-E1: 신호등을 명세로 옮기세요. 색은 빨강 → 초록 → 노랑 → 빨강으로 돌고, 보행 신호는 빨강일 때만 켤 수 있으며 초록이 되면 꺼집니다.
    /// 요구사항: 보행 신호는 빨강에서만(Invariant), 보행 신호를 켤 수 있다(Reachable), 빨강에서 노랑으로 바로 가지 않는다(Never),
    /// 초록으로 바뀌면 보행 신호가 꺼진다(Rule). 전수 탐색으로 증명하고 상태, 전이 수를 고정하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C22-E1")]
    public void Traffic_light_spec()
    {
        throw new NotImplementedException("과제 C22-E1을 구현하세요.");
    }

    /// <summary>C22-E2: OrderLifecycleMini로 주문 상태 명세를 만들고, 전수 탐색의 상태, 전이 수를 고정한 뒤 Mermaid 상태도를 출력하세요.</summary>
    [Test, Explicit, Property("Exercise", "C22-E2")]
    public void Order_state_spec()
    {
        _ = OrderLifecycleMini.Initial;
        throw new NotImplementedException("과제 C22-E2를 구현하세요.");
    }
}
