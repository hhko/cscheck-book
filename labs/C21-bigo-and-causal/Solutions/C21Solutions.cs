using CsCheck;
using CsCheckBook.C21.Sut;

namespace CsCheckBook.C21.Solutions;

[Category("Timing"), NotInParallel("Timing")]
public class C21Solutions
{
    [Test, Property("Exercise", "C21-E1"), Property("Objective", "C21-O1")]
    public async Task Estimate_complexity()
    {
        int[] sizes = [250, 500, 1000, 2000];
        static Gen<int[]> Input(int n) => Gen.Int[0, n].Array[n];
        await Assert.That(Check.BigO(sizes, Input, xs => DedupeComplexity.Quadratic(xs), iter: 30)).IsEqualTo(BigO.Quadratic);
        await Assert.That(Check.BigO(sizes, Input, xs => DedupeComplexity.Linear(xs), iter: 30)).IsNotEqualTo(BigO.Quadratic);
    }

    [Test, Property("Exercise", "C21-E2"), Property("Objective", "C21-O2"), Property("Objective", "C21-O3")]
    public async Task Causal_profile()
    {
        static void Marked(string name, Action work)
        {
            var r = Causal.RegionStart(name);
            work();
            Causal.RegionEnd(r);
        }
        // 생성기 오버로드: 실행마다 짧은 작업의 길이를 바꿔도 결론은 같습니다. 작업은 스케줄링 지연보다 길게 둡니다.
        var result = Gen.Double[1.0, 3.0].Profile(shortMs => TwoStagePipeline.Run(20, shortMs, Marked), iter: 30);
        var rows = result.Rows.ToDictionary(r => r.Region);

        // 긴 작업을 빠르게 하면 전체가 줄고, 짧은 작업은 거의 영향이 없습니다.
        await Assert.That(rows["Long"].N20.Median).IsGreaterThan(rows["Short"].N20.Median + 5);
    }
}
