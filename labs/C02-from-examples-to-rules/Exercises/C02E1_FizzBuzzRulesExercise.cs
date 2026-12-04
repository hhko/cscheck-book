using CsCheck;
using CsCheckBook.C02.Sut;

namespace CsCheckBook.C02.Exercises;

/// <summary>
/// C02-E1: FizzBuzz 예제 테스트(3 → Fizz, 5 → Buzz, 15 → FizzBuzz, 7 → "7")를 규칙으로 바꾸세요.
/// 힌트: Gen.Int[1, 100_000]로 k를 만들고 3k, 5k, 15k, 그리고 3과 5로 나누어지지 않는 n의 규칙을 각각 쓰세요.
/// 기대값을 FizzBuzz.Of와 같은 식으로 다시 계산하지 마세요.
/// </summary>
public class C02E1_FizzBuzzRulesExercise
{
    [Test, Explicit, Property("Exercise", "C02-E1")]
    public void FizzBuzz_follows_its_rules_for_all_inputs()
    {
        _ = FizzBuzz.Of(1);
        throw new NotImplementedException("과제 C02-E1을 구현하세요.");
    }
}
