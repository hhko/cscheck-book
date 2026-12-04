using System.Globalization;
using CsCheck;
using CsCheckBook.C02.Sut;

namespace CsCheckBook.C02.Solutions;

public class C02E1_FizzBuzzRulesSolution
{
    [Test, Property("Exercise", "C02-E1"), Property("Objective", "C02-O1")]
    public void FizzBuzz_follows_its_rules_for_all_inputs()
    {
        var k = Gen.Int[1, 100_000];
        k.Sample(k => FizzBuzz.Of(15 * k) == "FizzBuzz");
        k.Sample(k => FizzBuzz.Of(3 * k).StartsWith("Fizz", StringComparison.Ordinal));
        k.Sample(k => FizzBuzz.Of(5 * k).EndsWith("Buzz", StringComparison.Ordinal));
        // 3과 5로 나누어지지 않는 수는 15k + r(r은 3, 5의 배수가 아닌 나머지)로 직접 만듭니다.
        k.Select(Gen.Int[0, 7]).Sample((k, i) =>
        {
            int[] remainders = [1, 2, 4, 7, 8, 11, 13, 14];
            var n = 15 * k + remainders[i];
            return FizzBuzz.Of(n) == n.ToString(CultureInfo.InvariantCulture);
        });
    }
}
