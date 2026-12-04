using CsCheck;
using CsCheckBook.C12.Sut;

namespace CsCheckBook.C12.Exercises;

/// <summary>C12 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C12Exercises
{
    /// <summary>
    /// C12-E1: Gen.Int[0, 1_000].Array[0, 10]으로 ShrinkTargets.AllBelow900을 검사하고 최소 반례가 [900]임을 단언하세요.
    /// Gen.Int[0, 100] 두 개로 DifferenceIsNotOne을 검사하고 최소 반례가 (10, 9)임을 단언하세요. iter는 최소 반례가 나올 확률로 정하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C12-E1")]
    public void Shrinking_challenge_minimums()
    {
        _ = ShrinkTargets.AllBelow900([]);
        throw new NotImplementedException("과제 C12-E1을 구현하세요.");
    }

    /// <summary>C12-E2: 짧게 돌려 얻은 실패의 시드를 seed:로 넘겨 축소를 이어 가세요. 두 번째 반례가 첫 반례보다 크지 않은지 확인하세요.</summary>
    [Test, Explicit, Property("Exercise", "C12-E2")]
    public void Continue_shrinking_with_the_seed()
    {
        throw new NotImplementedException("과제 C12-E2를 구현하세요.");
    }

    /// <summary>
    /// C12-E3: "합이 25 미만" 규칙(ShrinkTargets.TotalBelow25)을 두 가지 생성기로 검사하세요.
    /// (1) Gen.Int[0, 1_000] 하나 (2) Gen.Int[0, 10].Array[0, 10]. 두 최소 반례의 모양이 어떻게 다른지 단언하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C12-E3")]
    public void Generator_shape_changes_the_minimum()
    {
        throw new NotImplementedException("과제 C12-E3을 구현하세요.");
    }
}
