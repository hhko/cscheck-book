using CsCheck;
using CsCheckBook.C28.Examples;
using CsCheckBook.C28.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C28.Solutions;

public class C28Solutions
{
    [Test, Property("Exercise", "C28-E1"), Property("Objective", "C28-O2")]
    public void Happy_hour_without_the_clock()
    {
        var clocks = Gen.Int[0, 23].Select(Gen.Int[0, 59], (h, m) => (Hour: h, Clock: new FixedClock(new DateTimeOffset(2026, 1, 1, h, m, 0, TimeSpan.Zero))));
        clocks.Sample(c => AntiPatternTargets.IsHappyHour(c.Clock) == c.Hour is 17 or 18, iter: 1_000, print: c => $"{c.Hour}시");
    }

    [Test, Property("Exercise", "C28-E2"), Property("Objective", "C28-O4")]
    public async Task Strengthen_weak_suite()
    {
        // 진단: 예제 둘은 양수와 나머지 1 이하만 써서 변형 셋을 놓칩니다.
        var weak = MutantAssert.Survivors<Func<int, int, int[]>>(f =>
        {
            if (!f(10, 3).SequenceEqual([4, 3, 3]) || !f(6, 3).SequenceEqual([2, 2, 2])) throw new InvalidOperationException("예제 실패");
        }, WeakSuiteMutants.All);
        await Assert.That(weak).IsEquivalentTo(["음수 합계에서 나머지 잃음", "나머지를 첫 칸에 몰아줌"]);

        // 고침: 음수와 큰 나머지가 나오는 생성기와 독립 속성.
        MutantAssert.KillsAll<Func<int, int, int[]>>(
            f => SplitProperties.Inputs.Sample((t, n) => SplitProperties.Holds(f, t, n), iter: 1_000),
            AntiPatternTargets.Split, WeakSuiteMutants.All);
    }

    [Test, Property("Exercise", "C28-E3"), Property("Objective", "C28-O1"), Property("Objective", "C28-O2")]
    public void Replace_tautology()
    {
        // 기대값을 계산하지 않고 성질만 봅니다: 합 보존, 차이 1 이하, 앞 칸이 큼, 합계에 칸 수를 더하면 칸마다 1씩 커짐(메타모픽).
        MutantAssert.KillsAll<Func<int, int, int[]>>(
            f => Gen.Int[-1000, 1000].Select(Gen.Int[1, 12]).Sample((t, n) =>
            {
                var xs = f(t, n);
                return xs.Sum() == t
                    && xs.Max() - xs.Min() <= 1
                    && xs.Zip(xs.Skip(1)).All(p => p.First >= p.Second)
                    && f(t + n, n).SequenceEqual(xs.Select(x => x + 1));
            }, iter: 1_000),
            AntiPatternTargets.Split, WeakSuiteMutants.All);
    }
}
