using CsCheck;
using CsCheckBook.C09.Sut;

namespace CsCheckBook.C09.Exercises;

/// <summary>C09 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C09Exercises
{
    /// <summary>
    /// C09-E1: 포트폴리오 도메인 생성기를 Where 없이 구성으로 만드세요.
    /// 제약: 종목 코드는 유일, 수량은 1 이상, 가격은 0.01 이상이고 소수 둘째 자리까지. 총 평가액 = 수량 × 가격의 합.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C09-E1")]
    public void Portfolio_generator_meets_its_constraints()
    {
        throw new NotImplementedException("과제 C09-E1을 구현하세요.");
    }

    /// <summary>
    /// C09-E2: Gen.Recursive로 깊이를 제한한 Expr 생성기를 만들고,
    /// "단순화해도 값이 같다" 속성으로 ExprTreeBug1.Simplify의 반례를 찾으세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C09-E2")]
    public void Recursive_generator_finds_the_simplify_bug()
    {
        _ = ExprTreeBug1.Simplify(new Var());
        throw new NotImplementedException("과제 C09-E2를 구현하세요.");
    }

    /// <summary>
    /// C09-E3: 같은 값을 다른 표현으로 갖는 decimal 쌍 생성기를 만드세요(예: 1m과 1.00m).
    /// 생성한 쌍이 값은 같고, 그중 일부는 문자열이 다르다는 것을 확인하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C09-E3")]
    public void Same_value_different_representation_generator()
    {
        throw new NotImplementedException("과제 C09-E3을 구현하세요.");
    }
}
