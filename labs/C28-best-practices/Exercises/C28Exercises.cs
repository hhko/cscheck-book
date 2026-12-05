using CsCheck;
using CsCheckBook.C28.Sut;

namespace CsCheckBook.C28.Exercises;

/// <summary>C28 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C28Exercises
{
    /// <summary>
    /// C28-E1: 아래 테스트는 지금 시각에 따라 결과가 달라집니다. FixedClock을 생성기로 만들어 하루의 모든 시각에서
    /// AntiPatternTargets.IsHappyHour(TimeProvider)를 검사하도록 고치세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C28-E1")]
    public void Happy_hour_without_the_clock()
    {
        _ = AntiPatternTargets.IsHappyHourNow() == DateTime.Now.Hour is 17 or 18;
        throw new NotImplementedException("과제 C28-E1을 구현하세요.");
    }

    /// <summary>
    /// C28-E2: 아래 예제 테스트 묶음을 리뷰 체크리스트(독립 속성인가, 경계와 음수가 나오는가, 뮤턴트로 강도를 쟀는가)로 진단하고,
    /// WeakSuiteMutants.All을 모두 잡도록 고치세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C28-E2")]
    public void Strengthen_weak_suite()
    {
        _ = AntiPatternTargets.Split(10, 3).SequenceEqual([4, 3, 3]) && AntiPatternTargets.Split(6, 3).SequenceEqual([2, 2, 2]);
        throw new NotImplementedException("과제 C28-E2를 구현하세요.");
    }

    /// <summary>
    /// C28-E3: 아래 속성은 구현과 같은 식으로 기대값을 계산하는 동어반복입니다. 구현과 독립인 속성으로 바꿔
    /// WeakSuiteMutants.All을 모두 잡으세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C28-E3")]
    public void Replace_tautology()
    {
        Gen.Int[-1000, 1000].Select(Gen.Int[1, 12]).Sample((t, n) =>
            AntiPatternTargets.Split(t, n).SequenceEqual(Enumerable.Range(0, n).Select(i => t / n + (i < t % n ? 1 : 0))));
        throw new NotImplementedException("과제 C28-E3을 구현하세요.");
    }
}
