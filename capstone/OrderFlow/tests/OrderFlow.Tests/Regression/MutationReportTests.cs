using System.Text.Json;
using OrderFlow.Tests.Overview;

namespace OrderFlow.Tests.Regression;

/// <summary>
/// mutation/sweep.ps1이 upstream mutants.cs로 남긴 기록을 확인합니다. 스윕은 몇 분 걸려 게이트에서 돌리지 않고,
/// 가격 엔진이나 도메인 테스트를 바꾸면 스크립트를 다시 실행해 기록을 갱신합니다.
/// </summary>
[Property("Chapter", "C34")]
public class MutationReportTests
{
    static string[] Survivors(string suite) =>
        [.. JsonDocument.Parse(OrderFlowRoot.Read("mutation", $"results.{suite}.json")).RootElement.GetProperty("survivors").EnumerateArray().Select(e => e.GetString() ?? "")];

    // <snippet id="C34-mutation-report">
    [Test, Property("Objective", "C34-O4")]
    public async Task Domain_tests_left_gaps_that_the_retrospective_closed()
    {
        // C31 테스트만으로는 118개 중 57개가 살아남았습니다. 회고 표가 그 57개를 모두 설명해야 합니다.
        var domain = Survivors("domain");
        await Assert.That(domain.Length).IsEqualTo(57);
        var retrospective = OrderFlowRoot.Read("docs", "retrospective.md");
        foreach (var id in domain)
            await Assert.That(retrospective).Contains($"`{id}`");

        // 갭 보강(PricingGapTests, AllocationWorkTests) 뒤에는 결과가 같은 동등 뮤턴트만 남고, 회고가 각각의 이유를 적습니다.
        var closed = Survivors("closed");
        await Assert.That(closed).IsEquivalentTo([
            "Quote.boundary4", "Partition.boundary1", "Partition.boundary2", "InsertionSort.boundary3",
            "Select.boundary1", "Select.boundary2", "Select.boundary3", "Select.cond2", "Select.cond7",
            "MedianOfMedians.boundary1", "MedianOfMedians.flag1",
        ]);
        var equivalents = retrospective[retrospective.IndexOf("| 남은 뮤턴트 |", StringComparison.Ordinal)..];
        foreach (var id in closed)
            await Assert.That(equivalents).Contains($"`{id}`");
    }
    // </snippet>
}
