using CsCheck;

namespace CsCheckBook.C02.Facts;

[Property("Chapter", "C02")]
public class C02Facts
{
    [Test, Property("Qa", "C02-F1"), Property("Objective", "C02-O2")]
    public async Task Sample_runs_one_hundred_iterations_by_default()
    {
        // CsCheck_Iter 환경변수가 없을 때 기본값은 100회입니다(환경변수가 있으면 그 값이 기본입니다).
        var expected = Environment.GetEnvironmentVariable("CsCheck_Iter") is { } iter ? long.Parse(iter, System.Globalization.CultureInfo.InvariantCulture) : 100;
        long calls = 0;
        Gen.Int.Sample(_ => { Interlocked.Increment(ref calls); return true; });
        await Assert.That(calls).IsEqualTo(expected);

        long counted = 0;
        Gen.Int.Sample(_ => { Interlocked.Increment(ref counted); return true; }, iter: 1_000);
        await Assert.That(counted).IsEqualTo(1_000);
    }
}
