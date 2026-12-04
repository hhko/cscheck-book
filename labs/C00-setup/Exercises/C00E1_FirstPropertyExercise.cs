using CsCheck;

namespace CsCheckBook.C00.Exercises;

/// <summary>C00-E1: 정수에 0을 더해도 값이 바뀌지 않는다는 규칙을 Gen.Int와 Sample로 검사하세요.</summary>
public class C00E1_FirstPropertyExercise
{
    [Test, Explicit, Property("Exercise", "C00-E1")]
    public void Adding_zero_is_identity()
    {
        // TODO: Gen.Int.Sample(...)로 규칙을 검사하세요.
        throw new NotImplementedException("과제 C00-E1을 구현하세요.");
    }
}
