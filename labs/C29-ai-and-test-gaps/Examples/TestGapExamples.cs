using CsCheck;
using CsCheckBook.C29.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C29.Examples;

public class TestGapExamples
{
    // <snippet id="C29-llms-facts">
    [Test, Property("Objective", "C29-O1")]
    public async Task Llms_txt_facts_an_agent_relies_on()
    {
        // llms.txt: CsCheck는 예외를 던져 실패를 알리므로 테스트 프레임워크와 무관하고,
        // 실패 메시지에는 시드와 "(N shrinks, M skipped, K total)"이 있습니다.
        var e = ShouldFail.With(() => Gen.Int[0, 100].Sample(x => x < 50, iter: 1_000));
        await Assert.That(e).IsTypeOf<CsCheckException>();
        await Assert.That(e.Message).Contains("Set seed: \"");
        await Assert.That(e.Message).Contains(" skipped, 1,000 total)");

        // 시드를 넣으면 같은 반례를 다시 만듭니다. 에이전트가 실패를 재현할 때 쓰는 고리입니다.
        var seed = e.Message.Split('"')[1];
        var again = ShouldFail.With(() => Gen.Int[0, 100].Sample(x => x < 50, seed: seed, iter: 1));
        await Assert.That(again.Message.TrimEnd().Split('\n')[^1]).IsEqualTo(e.Message.TrimEnd().Split('\n')[^1]);
    }
    // </snippet>

    // <snippet id="C29-sweep">
    [Test, Property("Objective", "C29-O1"), Property("Objective", "C29-O2")]
    public async Task Sweep_records_what_the_existing_tests_miss()
    {
        // finding-test-gaps: 뮤턴트마다 기존 테스트를 돌려 잡혔는지 표로 남깁니다. 살아남은 뮤턴트가 갭입니다.
        var survivors = MutantAssert.Survivors(GapSuites.Examples, GapTargetMutants.All);
        Out.WriteLine("| 뮤턴트 | 기존 예제 |\n|---|---|");
        foreach (var (name, _) in GapTargetMutants.All)
            Out.WriteLine($"| {name} | {(survivors.Contains(name) ? "살아남음" : "잡힘")} |");

        // 예제는 앞으로 가는 평일만 써서 뒤로 가기, 0일, 음수 세기, 세는 구간의 끝을 시험하지 않습니다.
        string[] expected =
        [
            "M2 뒤로 갈 때도 앞으로",
            "M3 Count가 시작일을 넣고 끝 날을 뺌",
            "M4 Count가 음수 부호를 잃음",
            "M5 0일이면 주말에서 다음 영업일로",
        ];
        await Assert.That(survivors).IsEquivalentTo(expected);
    }
    // </snippet>

    [Test, Property("Objective", "C29-O2")]
    public void Correct_implementation_passes_both_suites()
    {
        var c = new GapTarget();
        GapSuites.Examples(c);
        GapSuites.Properties(c);
    }

    // <snippet id="C29-close">
    [Test, Property("Objective", "C29-O2")]
    public async Task Properties_close_every_gap()
    {
        // closing-test-gaps, writing-cscheck-tests: 살아남은 무리마다 그것을 드러낼 입력이나 검사를 속성으로 더하고, 같은 뮤턴트를 다시 돌려 확인합니다.
        var survivors = MutantAssert.Survivors(GapSuites.Properties, GapTargetMutants.All);
        await Assert.That(survivors).IsEmpty();
    }
    // </snippet>
}
