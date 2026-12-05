using CsCheck;
using CsCheckBook.C26.Sut;

namespace CsCheckBook.C26.Exercises;

/// <summary>C26 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C26Exercises
{
    /// <summary>
    /// C26-E1: DiningPhilosophers로 명세를 만드세요(철학자마다 TakeFirst, TakeSecond, PutDown). 모두 왼쪽부터 들면(ordered: false)
    /// 교착이 생기는 것을 확인하고, 마지막 철학자가 오른쪽부터 들게 고친 명세(ordered: true)를 증명하세요.
    /// 요구사항: 포크 하나를 둘이 들지 않는다, 철학자마다 먹을 수 있다.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C26-E1")]
    public void Dining_philosophers()
    {
        _ = DiningPhilosophers.Initial;
        throw new NotImplementedException("과제 C26-E1을 구현하세요.");
    }

    /// <summary>
    /// C26-E2: 2단계 커밋 축소판(조정자 하나, 참가자 둘)을 명세로 옮기세요. 참가자는 찬성(Prepared)하거나 반대(Aborted)하고,
    /// 조정자는 모두 찬성이면 Commit, 하나라도 반대면 Abort를 정한 뒤 참가자에게 알립니다.
    /// 요구사항: 한 참가자는 커밋하고 다른 참가자는 중단하는 일이 없다, 커밋은 모두 찬성했을 때만, 커밋과 중단 모두 도달 가능.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C26-E2")]
    public void Two_phase_commit()
    {
        throw new NotImplementedException("과제 C26-E2를 구현하세요.");
    }
}
