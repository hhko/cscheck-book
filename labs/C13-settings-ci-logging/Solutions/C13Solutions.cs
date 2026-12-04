using System.Globalization;
using CsCheck;
using CsCheckBook.C13.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C13.Solutions;

public class C13Solutions
{
    [Test, Property("Exercise", "C13-E1"), Property("Objective", "C13-O1"), Property("Objective", "C13-O2")]
    public async Task Settings_priority()
    {
        var byDefault = 0;
        Gen.Bool.Sample(_ => Interlocked.Increment(ref byDefault) > 0);
        await Assert.That((long)byDefault).IsEqualTo(Check.Iter);

        var byArgument = 0;
        Gen.Bool.Sample(_ => Interlocked.Increment(ref byArgument) > 0, iter: 3);
        await Assert.That(byArgument).IsEqualTo(3);

        var before = Check.Iter;
        var e = Assert.Throws<CsCheckException>(() => Check.Iter = 0);
        await Assert.That(e.Message).Contains("CsCheck_Iter");
        await Assert.That(Check.Iter).IsEqualTo(before);
    }

    static bool ParsesUnder(string culture, decimal amount, Func<string, decimal> parse)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            return parse(amount.ToString(CultureInfo.InvariantCulture)) == amount;
        }
        catch (FormatException)
        {
            return false;
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Test, Property("Exercise", "C13-E2"), Property("Objective", "C13-O3")]
    public async Task Culture_bug_counterexample()
    {
        var cases = Gen.Select(
            Gen.OneOf(Gen.Const("en-US"), Gen.Const("de-DE"), Gen.Const("fr-FR"), Gen.Const("ko-KR")),
            Gen.Int[0, 1_000_000].Select(cents => cents / 100m));

        cases.Sample((c, a) => ParsesUnder(c, a, CultureParser.Parse), threads: 1);

        (string Culture, decimal Amount) counterexample = ("", 0m);
        ShouldFail.With(() => cases.Sample((c, a) => ParsesUnder(c, a, CultureParserBug1.Parse), threads: 1, iter: 1_000,
            print: t => { counterexample = t; return t.Item1 + " " + t.Item2.ToString(CultureInfo.InvariantCulture); }));

        // 반례: 소수점을 "."로 쓰지 않는 문화권(de-DE, fr-FR)과 소수가 있는 금액.
        await Assert.That(counterexample.Culture).IsNotEqualTo("en-US").And.IsNotEqualTo("ko-KR");
        await Assert.That(decimal.Truncate(counterexample.Amount)).IsNotEqualTo(counterexample.Amount);
    }
}
