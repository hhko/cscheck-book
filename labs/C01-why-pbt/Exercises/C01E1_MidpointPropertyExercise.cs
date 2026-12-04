using CsCheck;
using CsCheckBook.C01.Sut;

namespace CsCheckBook.C01.Exercises;

/// <summary>
/// C01-E1: "중간값은 두 입력 사이에 있다"는 속성을 Gen.Int 두 개와 Sample로 쓰세요.
/// 정상 구현 Midpoint는 통과해야 하고, 같은 속성으로 MidpointBug1의 반례를 찾아 보세요.
/// 힌트: 반례가 기본 100회에서 안 나오면 iter 인자를 늘려 보세요.
/// </summary>
public class C01E1_MidpointPropertyExercise
{
    [Test, Explicit, Property("Exercise", "C01-E1")]
    public void Midpoint_lies_between_its_inputs()
    {
        // TODO: Gen.Int.Select(Gen.Int).Sample((a, b) => ...)로 Midpoint.Of를 검사하세요.
        _ = Midpoint.Of(0, 0);
        throw new NotImplementedException("과제 C01-E1을 구현하세요.");
    }
}
