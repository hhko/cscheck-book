using CsCheck;
using CsCheckBook.C05.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C05.Examples;

/// <summary>실수 생성기: 기본 분포, 범위, Unit, OneTwo, Special, Decimal입니다.</summary>
[Property("Chapter", "C05")]
public class RealGeneratorExamples
{
    // <snippet id="C05-double-ranges">
    [Test, Property("Objective", "C05-O2")]
    public void Double_ranges_and_named_distributions()
    {
        Gen.Double[-1, 1].Sample(d => d is >= -1 and <= 1);
        Gen.Double.Unit.Sample(d => d is >= 0 and < 1);      // [0, 1)
        Gen.Double.OneTwo.Sample(d => d is >= 1 and < 2);    // [1, 2)
        Gen.Float[-1, 1].Sample(f => f is >= -1 and <= 1);
        Gen.Float.Unit.Sample(f => f is >= 0 and < 1);
        Gen.Float.OneTwo.Sample(f => f is >= 1 and < 2);
        Gen.Decimal[-1, 1].Sample(m => m is >= -1 and <= 1);
        Gen.Decimal.Unit.Sample(m => m is >= 0 and < 1);
    }
    // </snippet>

    [Test, Property("Objective", "C05-O2")]
    public async Task Default_double_is_always_finite_and_Special_is_not()
    {
        // 기본 Gen.Double은 유한한 값만 냅니다. NaN, 무한대를 검사하려면 Special을 씁니다.
        Gen.Double.Sample(double.IsFinite, iter: 10_000);
        Gen.Float.Sample(float.IsFinite, iter: 10_000);
        await Assert.That(Gen.Decimal.Single()).IsTypeOf<decimal>();

        var special = Gen.Double.Special.Array[2_000].Single();
        await Assert.That(special.Any(double.IsNaN)).IsTrue();
        await Assert.That(special.Any(double.IsInfinity)).IsTrue();
        var specialFloats = Gen.Float.Special.Array[2_000].Single();
        await Assert.That(specialFloats.Any(float.IsNaN)).IsTrue();
    }

    // <snippet id="C05-special-finds-bug">
    [Test, Property("Objective", "C05-O2")]
    public async Task Special_values_find_the_percent_bug()
    {
        // 규칙: 계산에 성공했다면 결과는 유한한 수입니다.
        static bool Rule(Func<double, double, (bool, double)> f, double part, double whole) =>
            f(part, whole) is not (true, var p) || double.IsFinite(p);
        static (bool, double) Fixed(double a, double b) => (Percent.TryOf(a, b, out var p), p);
        static (bool, double) Buggy(double a, double b) => (PercentBug1.TryOf(a, b, out var p), p);

        var inputs = Gen.Double.Special.Select(Gen.Double.Special);
        inputs.Sample((a, b) => Rule(Fixed, a, b), iter: 10_000);
        var e = ShouldFail.With(() => inputs.Sample((a, b) => Rule(Buggy, a, b), iter: 10_000));
        await Assert.That(e.Message).IsNotEmpty();
    }
    // </snippet>
}
