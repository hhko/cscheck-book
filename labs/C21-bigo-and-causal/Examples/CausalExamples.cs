using CsCheck;
using CsCheckBook.C21.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C21.Examples;

/// <summary>Causal의 상태는 전역이라 한 번에 하나만 프로파일합니다. 다른 측정과도 겹치지 않게 같은 키로 묶습니다.</summary>
[Property("Chapter", "C21"), Category("Timing"), NotInParallel("Timing")]
public class CausalExamples
{
    /// <summary>작업마다 Causal 영역을 표시합니다.</summary>
    internal static void Marked(string name, Action work)
    {
        var region = Causal.RegionStart(name);
        work();
        Causal.RegionEnd(region);
    }

    /// <summary>
    /// 측정할 작업은 스레드 시작과 스케줄링 지연(Windows에서 약 15ms)보다 길어야 합니다. 작업이 그보다 짧으면 다른 프로세스가 CPU를 쓰는 동안
    /// 전체 시간이 지연에 묻혀 결과가 흔들립니다. 프로파일은 오래 걸리므로 한 번 재서 이 클래스의 테스트가 함께 씁니다.
    /// </summary>
    static readonly Lazy<Causal.Result> Shared = new(() => Causal.Profile(() => TwoStagePipeline.Run(longMs: 20, shortMs: 2, Marked), iter: 30));

    internal static Causal.Result Profile() => Shared.Value;

    internal static Causal.Result.Row Row(Causal.Result result, string region) => result.Rows.Single(r => r.Region == region);

    // <snippet id="C21-causal">
    [Test, Property("Objective", "C21-O2")]
    public async Task Speeding_up_the_short_stage_does_not_help()
    {
        // 영역 하나를 가상으로 5~20% 빠르게 하고(다른 영역을 그만큼 늦춰서) 전체 시간이 얼마나 줄었는지 잽니다.
        // 두 작업이 동시에 돌면 전체 시간은 긴 작업이 정하므로, 짧은 작업을 빠르게 해도 전체는 거의 줄지 않습니다.
        var result = Profile();
        Out.WriteLine(result.ToString());

        var longRow = Row(result, "Long");
        var shortRow = Row(result, "Short");
        await Assert.That(longRow.N20.Median).IsGreaterThan(shortRow.N20.Median + 5);
    }
    // </snippet>

    [Test, Property("Objective", "C21-O2")]
    public async Task Regions_do_nothing_outside_a_profile()
    {
        // 프로파일 밖의 RegionStart는 빈 Region(Name 없음)을 돌려주고 시간도 재지 않으므로, 영역 표시를 코드에 남겨 둘 수 있습니다.
        var region = Causal.RegionStart("Idle");
        Causal.RegionEnd(region);
        await Assert.That(region.Name).IsNull();

        Causal.Region inside = default;
        Causal.Profile(() => inside = Causal.RegionStart("Inside"), iter: 1);
        await Assert.That(inside.Name).IsEqualTo("Inside");
    }

    // <snippet id="C21-causal-result">
    [Test, Property("Objective", "C21-O3")]
    public async Task Reading_the_result()
    {
        var result = Profile();
        List<string> lines = [];
        result.Output(lines.Add);
        await Assert.That(string.Join('\n', lines)).Contains("Region");

        // Count: 한 실행에서 영역에 들어간 횟수, Time: 모든 코어 시간 중 그 영역의 비율(%).
        // P10, P5: 영역을 10%, 5% 느리게 했을 때, N5~N20: 5~20% 빠르게 했을 때 전체 중앙값 시간이 줄어든 비율(%)입니다.
        var row = Row(result, "Long");
        await Assert.That(row.Count).IsEqualTo(1);
        await Assert.That(row.Time).IsGreaterThan(0.0);
        MedianEstimate[] all = [row.P10, row.P5, row.N5, row.N10, row.N15, row.N20];
        await Assert.That(all.All(e => e.Error >= 0)).IsTrue();

        // MedianEstimate는 중앙값과 오차(사분위 범위의 절반)를 함께 들고 다니며, 연산하면 오차도 전파합니다.
        var remaining = 100.0 - row.N20;            // 20% 빠르게 했을 때 남는 전체 시간(%)
        var perPercent = row.N20 * (1.0 / 20);       // 영역 1%당 전체가 줄어드는 비율
        var relative = row.N20 / row.N10;            // 20%와 10% 개선의 비
        await Assert.That(remaining.Median).IsEqualTo(100.0 - row.N20.Median);
        await Assert.That(perPercent.Error).IsEqualTo(row.N20.Error * (1.0 / 20));
        await Assert.That(relative.Median).IsEqualTo(row.N20.Median / row.N10.Median);
    }
    // </snippet>
}
