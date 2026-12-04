using CsCheck;
using CsCheckBook.C02.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C02.Examples;

[Property("Chapter", "C02")]
public class SampleFormExamples
{
    // <snippet id="C02-sample-forms">
    [Test, Property("Objective", "C02-O2")]
    public void Bool_form_returns_whether_the_rule_holds()
    {
        // Func<T, bool>: false를 돌려주면 실패입니다.
        Gen.Int[1, 100_000].Sample(n => FizzBuzz.Of(3 * n).StartsWith("Fizz", StringComparison.Ordinal));
    }

    [Test, Property("Objective", "C02-O2")]
    public void Action_form_fails_by_throwing()
    {
        // Action<T>: 예외를 던지면 실패입니다. 무엇이 틀렸는지 메시지로 남길 수 있습니다.
        Gen.Int[1, 100_000].Sample(n =>
        {
            var result = FizzBuzz.Of(5 * n);
            if (!result.EndsWith("Buzz", StringComparison.Ordinal))
                throw new InvalidOperationException($"5 * {n}의 결과가 {result}입니다.");
        });
    }
    // </snippet>

    [Test, Property("Objective", "C02-O2")]
    public async Task Both_forms_report_failures_as_CsCheckException()
    {
        var boolForm = ShouldFail.With(() => Gen.Int[1, 100].Sample(n => FizzBuzz.Of(n) != "Fizz"));
        var actionForm = ShouldFail.With(() => Gen.Int[1, 100].Sample(n =>
        {
            if (FizzBuzz.Of(n) == "Fizz") throw new InvalidOperationException("Fizz가 나왔습니다.");
        }));
        await Assert.That(boolForm.Message).IsNotEmpty();
        await Assert.That(actionForm.InnerException).IsTypeOf<InvalidOperationException>();
    }
}
