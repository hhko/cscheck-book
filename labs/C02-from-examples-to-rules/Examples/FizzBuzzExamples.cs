using CsCheck;
using CsCheckBook.C02.Sut;

namespace CsCheckBook.C02.Examples;

[Property("Chapter", "C02")]
public class FizzBuzzExamples
{
    // <snippet id="C02-example-vs-property">
    [Test, Property("Objective", "C02-O1")]
    public async Task Example_fifteen_is_FizzBuzz()
    {
        // 예제: "이 입력이면 이 출력". 15 하나만 확인합니다.
        await Assert.That(FizzBuzz.Of(15)).IsEqualTo("FizzBuzz");
    }

    [Test, Property("Objective", "C02-O1")]
    public void Every_multiple_of_fifteen_is_FizzBuzz()
    {
        // 속성: "모든 k에 대해 15k는 FizzBuzz". 입력은 생성기 Gen.Int가 고릅니다.
        Gen.Int[1, 100_000].Sample(k => FizzBuzz.Of(15 * k) == "FizzBuzz");
    }
    // </snippet>
}
