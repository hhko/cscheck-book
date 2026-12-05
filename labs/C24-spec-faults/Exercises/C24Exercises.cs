using CsCheck;

namespace CsCheckBook.C24.Exercises;

/// <summary>C24 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C24Exercises
{
    /// <summary>
    /// C24-E1: 개찰구를 명세로 옮기세요. 잠긴 개찰구는 동전을 넣으면 열리고, 밀면 지나간 뒤 다시 잠깁니다. 잠긴 채로 밀면 막힙니다.
    /// 요구사항 세 개(잠긴 채로는 못 지나감, 돈을 내면 지나감, 지나가면 다시 잠김)와 각각을 겨누는 결함 세 개를 선언하고,
    /// Faults 결과의 CaughtBy 표를 고정하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C24-E1")]
    public void Fault_table()
    {
        throw new NotImplementedException("과제 C24-E1을 구현하세요.");
    }

    /// <summary>
    /// C24-E2: 좌석이 두 개인 예약 시스템에 요구사항이 "초과 예약 없음" 하나뿐입니다. 결함 세 개(초과 예약, 취소해도 자리가 안 빔,
    /// 빈자리가 있어도 거절)를 넣고 Faults로 잡히지 않는 결함을 찾으세요. 빠진 요구사항을 더해 모든 결함이 잡히게 하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C24-E2")]
    public void Missing_requirement()
    {
        throw new NotImplementedException("과제 C24-E2를 구현하세요.");
    }
}
