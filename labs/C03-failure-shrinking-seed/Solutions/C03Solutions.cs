using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.C03.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C03.Solutions;

public partial class C03Solutions
{
    static readonly Gen<(int, int)> Pairs = Gen.Int.Select(Gen.Int);

    static bool DistanceRule(int a, int b)
    {
        var d = AbsDistanceBug1.Of(a, b);
        return d >= 0 && Math.Min(a, b) + d == Math.Max(a, b);
    }

    static string LastLine(CsCheckException e) => e.Message.TrimEnd().Split('\n')[^1].TrimEnd('\r');

    [Test, Property("Exercise", "C03-E1"), Property("Objective", "C03-O1")]
    public async Task Distance_bug_counterexample_overflows_int()
    {
        var e = ShouldFail.With(() => Pairs.Sample(DistanceRule, iter: 10_000));

        // 최소 반례는 거리가 int.MaxValue를 넘는 쌍입니다(보통 (-2147483648, 0)).
        // 32비트 뺄셈이 넘쳐 값이 돌거나, 차이가 int.MinValue라 Math.Abs가 OverflowException을 던집니다.
        var m = Pair.Match(LastLine(e));
        await Assert.That(m.Success).IsTrue();
        var diff = long.Parse(m.Groups["a"].Value) - long.Parse(m.Groups["b"].Value);
        await Assert.That(Math.Abs(diff)).IsGreaterThan(int.MaxValue);
    }

    [Test, Property("Exercise", "C03-E2"), Property("Objective", "C03-O4")]
    public async Task Version_bug_counterexample_becomes_an_example()
    {
        var versions = Gen.Select(Gen.Int[0, 20], Gen.Int[0, 20], Gen.Int[0, 20], (x, y, z) => new VersionTriple(x, y, z));
        var e = ShouldFail.With(() => versions.Sample(v => VersionTripleBug1.Compare(v, v with { Patch = v.Patch + 1 }) < 0, iter: 10_000));

        // 반례의 패치는 항상 9입니다(축소하면 보통 0.0.9). x.y.10과 문자열로 비교하면 '9' > '1'이라 더 크다고 판단합니다.
        await Assert.That(LastLine(e)).EndsWith(".9");

        // 반례를 이름 있는 예제로 승격합니다.
        await Assert.That(VersionTriple.Compare(new(0, 0, 9), new(0, 0, 10))).IsLessThan(0);
    }

    [Test, Property("Exercise", "C03-E3"), Property("Objective", "C03-O2"), Property("Objective", "C03-O3")]
    public async Task Seed_replays_and_print_formats_the_counterexample()
    {
        static string Show((int A, int B) t) => $"a={t.A}, b={t.B}";
        var first = ShouldFail.With(() => Pairs.Sample(DistanceRule, iter: 10_000, print: Show));
        var seed = ShouldFail.SeedOf(first);

        var replay = ShouldFail.With(() => Pairs.Sample(DistanceRule, seed: seed, iter: 1, print: Show));
        await Assert.That(LastLine(replay)).IsEqualTo(LastLine(first));
        await Assert.That(LastLine(replay)).StartsWith("a=");
    }

    [GeneratedRegex(@"^\((?<a>-?\d+), (?<b>-?\d+)\)$")]
    private static partial Regex Pair { get; }
}
