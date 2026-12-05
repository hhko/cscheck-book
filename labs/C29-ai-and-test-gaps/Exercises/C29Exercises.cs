using CsCheck;
using CsCheckBook.C29.Sut;

namespace CsCheckBook.C29.Exercises;

/// <summary>C29 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C29Exercises
{
    /// <summary>
    /// C29-E1: Examples/TestGapExamples.Sweep_records_what_the_existing_tests_miss의 표에서 살아남은 뮤턴트 넷을 읽고,
    /// 무리마다 그것을 드러낼 속성을 하나씩 더해 GapTargetMutants.All을 모두 잡으세요. 기대값은 코드가 아니라 영업일의 성질에서 가져옵니다.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C29-E1")]
    public void Close_the_recorded_gaps()
    {
        _ = GapTargetMutants.All;
        throw new NotImplementedException("과제 C29-E1을 구현하세요.");
    }
}
