using CsCheck;
using CsCheckBook.C13.Sut;

namespace CsCheckBook.C13.Exercises;

/// <summary>C13 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C13Exercises
{
    /// <summary>
    /// C13-E1: 실행 횟수를 세어 (1) 인자를 생략하면 Check.Iter만큼, (2) iter: 인자를 주면 그만큼 실행되는지 확인하세요.
    /// Check.Iter에 0을 넣으면 예외가 나고 값이 그대로인지, 메시지에 환경변수 이름이 있는지도 확인하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C13-E1")]
    public void Settings_priority()
    {
        throw new NotImplementedException("과제 C13-E1을 구현하세요.");
    }

    /// <summary>
    /// C13-E2: 문화권 이름("en-US", "de-DE", "fr-FR", "ko-KR")과 금액을 생성하고, 현재 문화권을 바꾼 채
    /// CultureParserBug1.Parse(금액.ToString(InvariantCulture))가 금액과 같은지 검사해 반례를 찾으세요.
    /// 스레드 상태를 바꾸므로 threads: 1로 돌리고 문화권을 되돌리세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C13-E2")]
    public void Culture_bug_counterexample()
    {
        _ = CultureParserBug1.Parse("1");
        throw new NotImplementedException("과제 C13-E2를 구현하세요.");
    }
}
