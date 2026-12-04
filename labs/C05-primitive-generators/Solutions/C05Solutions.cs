using CsCheck;
using CsCheckBook.C05.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C05.Solutions;

public class C05Solutions
{
    static bool FiniteWhenOk(bool ok, double percent) => !ok || double.IsFinite(percent);

    [Test, Property("Exercise", "C05-E1"), Property("Objective", "C05-O2")]
    public async Task Percent_inputs_mix_normal_and_special_values()
    {
        var value = Gen.Bool.SelectMany(special => special ? Gen.Double.Special : Gen.Double[-1e6, 1e6]);

        // 생성기 확인: 섞은 입력에 보통 값과 NaN, 무한대가 모두 나옵니다.
        var sample = value.Array[2_000].Single();
        await Assert.That(sample.Any(double.IsNaN)).IsTrue();
        await Assert.That(sample.Any(double.IsInfinity)).IsTrue();
        await Assert.That(sample.Count(d => d is >= -1e6 and <= 1e6)).IsGreaterThan(900);

        value.Select(value).Sample((a, b) => FiniteWhenOk(Percent.TryOf(a, b, out var p), p), iter: 10_000);
    }

    [Test, Property("Exercise", "C05-E2"), Property("Objective", "C05-O2")]
    public async Task Special_values_break_the_percent_bug()
    {
        var e = ShouldFail.With(() => Gen.Double.Special.Select(Gen.Double.Special)
            .Sample((a, b) => FiniteWhenOk(PercentBug1.TryOf(a, b, out var p), p), iter: 10_000));

        // 반례에는 NaN이나 무한대가 들어 있거나, 나눗셈 결과가 넘칩니다.
        var last = e.Message.TrimEnd().Split('\n')[^1];
        await Assert.That(last).StartsWith("(");
    }

    [Test, Property("Exercise", "C05-E3"), Property("Objective", "C05-O4")]
    public async Task Date_generator_finds_the_leap_year_bug()
    {
        var leapDay = Gen.Int[1, 2399].Where(DateTime.IsLeapYear).Select(y => new DateOnly(y, 2, 29));
        var cases = Gen.Select(leapDay, Gen.Int[0, 8], Gen.Int[-3, 3],
            (from, years, days) => (From: from, To: from.AddYears(years).AddDays(days)));
        (DateOnly From, DateOnly To) counterexample = default;
        ShouldFail.With(() => cases.Sample(c =>
        {
            if (c.To < c.From) return true;
            var n = DateRangeBug1.YearsBetween(c.From, c.To);
            return c.From.AddYears(n) <= c.To && c.To < c.From.AddYears(n + 1);
        }, print: c => { counterexample = c; return c.ToString(); }));

        // 반례: 2월 29일에 시작해 평년 2월 28일에 끝나는 구간. 기념일(2월 28일)에 한 해가 찼는데 버그는 세지 않습니다.
        await Assert.That(counterexample.From is { Month: 2, Day: 29 }).IsTrue();
        await Assert.That(counterexample.To is { Month: 2, Day: 28 }).IsTrue();
        await Assert.That(DateTime.IsLeapYear(counterexample.To.Year)).IsFalse();
    }
}
