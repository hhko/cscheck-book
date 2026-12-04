using CsCheck;
using CsCheckBook.Common;

namespace CsCheckBook.C09.Examples;

[Property("Chapter", "C09")]
public class RepresentationExamples
{
    // <snippet id="C09-same-value-different-form">
    /// <summary>같은 값을 다른 소수 자릿수로 표현합니다: 1m, 1.0m, 1.00m은 값이 같지만 문자열이 다릅니다.</summary>
    internal static readonly Gen<(decimal A, decimal B)> SameValueTwoForms =
        Gen.Select(Gen.Int[0, 100_000], Gen.Int[0, 3], Gen.Int[0, 3], (cents, zerosA, zerosB) =>
        {
            var value = cents / 100m;
            return (WithScale(value, zerosA), WithScale(value, zerosB));
        });

    /// <summary>decimal은 소수 자릿수(scale)를 값과 함께 저장합니다. 1.00m을 곱하면 값은 같고 자릿수만 늘어납니다.</summary>
    static decimal WithScale(decimal value, int extraZeros) => value * extraZeros switch { 0 => 1m, 1 => 1.0m, 2 => 1.00m, _ => 1.000m };
    // </snippet>

    [Test, Property("Objective", "C09-O3")]
    public async Task Same_value_in_different_forms_breaks_string_keys()
    {
        // 값으로 비교하면 같습니다.
        SameValueTwoForms.Sample((a, b) => a == b && a.GetHashCode() == b.GetHashCode());

        // 문자열로 비교하는 코드(예: 문자열 키로 중복 제거)는 같은 값을 다르게 봅니다.
        var e = ShouldFail.With(() => SameValueTwoForms.Sample((a, b) =>
            new[] { a, b }.DistinctBy(x => x.ToString(System.Globalization.CultureInfo.InvariantCulture)).Count() == 1));
        await Assert.That(e.Message).IsNotEmpty();
    }

    [Test, Property("Objective", "C09-O3")]
    public void Ties_are_generated_on_purpose()
    {
        // 동점: OneOf로 같은 값을 자주 내게 하면 정렬의 안정성 같은 경계를 검사할 수 있습니다.
        var scores = Gen.OneOf(Gen.Const(50), Gen.Int[0, 100]).Array[2, 20];
        scores.Sample(items =>
        {
            // 원소마다 원래 위치를 붙여 정렬합니다. 안정 정렬이면 같은 점수끼리는 원래 위치 순서를 지킵니다.
            var sorted = items.Select((score, position) => (score, position)).OrderBy(x => x.score).ToArray();
            return sorted.GroupBy(x => x.score).All(g => g.Select(x => x.position).SequenceEqual(g.Select(x => x.position).Order()));
        });
    }
}
