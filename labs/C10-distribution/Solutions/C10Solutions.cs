using CsCheck;
using CsCheckBook.C10.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C10.Solutions;

public class C10Solutions
{
    static int[] Count(int buckets, IEnumerable<int> values)
    {
        var counts = new int[buckets];
        foreach (var v in values) counts[v]++;
        return counts;
    }

    [Test, Property("Exercise", "C10-E1"), Property("Objective", "C10-O1")]
    public async Task Classify_a_string_generator()
    {
        List<string> lines = [];
        Gen.String[0, 8].Sample(
            classify: s => s.Length switch { 0 => "empty", <= 3 => "short", _ => "long" },
            writeLine: lines.Add);
        foreach (var line in lines) Out.WriteLine(line);

        foreach (var label in new[] { "empty", "short", "long" })
            await Assert.That(lines.Any(l => l.Contains(label))).IsTrue();
    }

    [Test, Property("Exercise", "C10-E2"), Property("Objective", "C10-O2")]
    public void Bool_generator_is_fair()
    {
        int[] expected = [100, 100];
        Gen.Bool.Select(b => b ? 1 : 0).Array[200]
            .Select(sample => Count(2, sample))
            .Sample(actual => Check.ChiSquared(expected, actual), iter: 5);
    }

    [Test, Property("Exercise", "C10-E3"), Property("Objective", "C10-O2")]
    public async Task Chi_squared_finds_the_reservoir_bias()
    {
        const int n = 10, k = 3, trials = 3_000;
        int[] expected = [.. Enumerable.Repeat(trials * k / n, n)];
        // 시드 하나로 Random을 만들고 모든 시행을 이어 돌립니다. 시행마다 Gen.Int 시드를 따로 쓰면 특수값이 겹쳐 분포가 치우칩니다.
        Gen<int[]> Inclusions(Func<IEnumerable<int>, int, Random, int[]> sampler) =>
            Gen.Int.Select(seed =>
            {
                var random = new Random(seed);
                return Count(n, Enumerable.Range(0, trials).SelectMany(_ => sampler(Enumerable.Range(0, n), k, random)));
            });

        Inclusions(ReservoirSampler.Sample).Sample(actual => Check.ChiSquared(expected, actual), iter: 5);

        int[] counterexample = [];
        var e = ShouldFail.With(() => Inclusions(ReservoirSamplerBug1.Sample).Sample(actual => Check.ChiSquared(expected, actual), iter: 5,
            print: actual => { counterexample = actual; return Check.Print(actual); }));

        // 반례: 원소별 도수. 버그는 인덱스 3 원소를 늘 들여 처음 세 원소를 밀어내므로,
        // 처음 세 칸은 약 667번(2/9), 나머지는 약 1,000번(1/3)으로 기대 도수 900에서 벗어납니다.
        await Assert.That(e.InnerException?.Message).Contains("Chi-squared standard deviation");
        await Assert.That(counterexample[..k].Max()).IsLessThan(800);
        await Assert.That(counterexample[k..].Min()).IsGreaterThan(900);
    }
}
