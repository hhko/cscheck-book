using CsCheck;
using CsCheckBook.C29.Examples;
using CsCheckBook.C29.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C29.Solutions;

public class C29Solutions
{
    [Test, Property("Exercise", "C29-E1"), Property("Objective", "C29-O2")]
    public void Close_the_recorded_gaps()
    {
        // 기존 예제와 새 속성을 함께 돌려, 정상 구현은 통과하고 뮤턴트는 모두 잡히는지 봅니다.
        MutantAssert.KillsAll(c =>
        {
            GapSuites.Examples(c);
            // M2(뒤로 가기): 왕복
            GapSuites.BusinessDay.Select(Gen.Int[-30, 30]).Sample((d, n) => c.AddBusinessDays(c.AddBusinessDays(d, n), -n) == d, iter: 1_000);
            // M3(세는 구간): 아무 날에서 n일 간 곳까지 세면 n
            GapSuites.Day.Select(Gen.Int[0, 30]).Sample((d, n) => c.CountBusinessDays(d, c.AddBusinessDays(d, n)) == n, iter: 1_000);
            // M4(음수 세기): 반대칭
            GapSuites.Day.Select(GapSuites.Day).Sample((a, b) => c.CountBusinessDays(a, b) == -c.CountBusinessDays(b, a), iter: 1_000);
            // M5(0일): 0일 옮기면 그대로
            GapSuites.Day.Sample(d => c.AddBusinessDays(d, 0) == d, iter: 1_000);
        }, new GapTarget(), GapTargetMutants.All);
    }
}
