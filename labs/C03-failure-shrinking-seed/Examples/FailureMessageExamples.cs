using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.C03.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C03.Examples;

[Property("Chapter", "C03")]
public partial class FailureMessageExamples
{
    internal static readonly Gen<(int, int)> Pairs = Gen.Int.Select(Gen.Int);

    /// <summary>거리 규칙: 0 이상이고, 작은 값에 거리를 더하면 큰 값입니다(64비트로 계산).</summary>
    internal static bool DistanceRule(Func<int, int, long> distance, int a, int b)
    {
        var d = distance(a, b);
        return d >= 0 && Math.Min(a, b) + d == Math.Max(a, b);
    }

    /// <summary>실패 메시지의 마지막 줄은 축소한 반례입니다.</summary>
    internal static string CounterexampleOf(CsCheckException e) => e.Message.TrimEnd().Split('\n')[^1].TrimEnd('\r');

    // <snippet id="C03-failure-message">
    [Test, Property("Objective", "C03-O1")]
    public async Task Failure_message_has_seed_counts_and_counterexample()
    {
        // Gen.Int의 극값은 드물어 반복을 늘립니다(C01 참고).
        var e = ShouldFail.With(() => Pairs.Sample((a, b) => DistanceRule(AbsDistanceBug1.Of, a, b), iter: 10_000));

        // 첫 줄: Set seed: "…" or -e CsCheck_Seed=… to reproduce (N shrinks, M skipped, T total).
        var head = Header.Match(e.Message);
        await Assert.That(head.Success).IsTrue();
        await Assert.That(head.Groups["seed"].Value).IsEqualTo(ShouldFail.SeedOf(e));

        // 마지막 줄: 축소한 반례 (a, b). 거리가 int.MaxValue를 넘습니다(보통 (-2147483648, 0)으로 축소됩니다).
        var pair = PairLine.Match(CounterexampleOf(e));
        await Assert.That(pair.Success).IsTrue();
        var diff = long.Parse(pair.Groups["a"].Value) - long.Parse(pair.Groups["b"].Value);
        await Assert.That(Math.Abs(diff)).IsGreaterThan(int.MaxValue);
    }
    // </snippet>

    [GeneratedRegex("""^Set seed: "(?<seed>[^"]+)" or -e CsCheck_Seed=\S+ to reproduce \((?<shrinks>[\d,]+) shrinks, (?<skipped>[\d,]+) skipped, (?<total>[\d,]+) total\)""")]
    internal static partial Regex Header { get; }

    [GeneratedRegex(@"^\((?<a>-?\d+), (?<b>-?\d+)\)$")]
    internal static partial Regex PairLine { get; }
}
