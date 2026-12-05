using System.Text.Json;
using CsCheck;
using CsCheckBook.C29.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C29.Examples;

/// <summary>
/// Gaps/sweep.ps1이 upstream finding-test-gaps 스킬의 uncovered.cs, candidates.cs, mutants.cs를 실제로 돌려 남긴 기록(Gaps/results.json)을 확인합니다.
/// 스윕은 NuGet 접근과 몇 분이 필요해 게이트에서 돌리지 않고, 코드나 테스트를 바꾸면 스크립트를 다시 실행해 기록을 갱신합니다.
/// </summary>
public class RecordedSweepExamples
{
    static JsonElement Results()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
        {
            var path = Path.Combine(d.FullName, "Gaps", "results.json");
            if (File.Exists(path)) return JsonDocument.Parse(File.ReadAllText(path)).RootElement;
        }
        throw new FileNotFoundException("Gaps/results.json을 찾지 못했습니다");
    }

    static string[] Survivors(string suite) =>
        [.. Results().GetProperty(suite).GetProperty("survivors").EnumerateArray().Select(e => e.GetString() ?? "")];

    // <snippet id="C29-recorded-sweep">
    [Test, Property("Objective", "C29-O2")]
    public async Task Real_sweep_finds_what_the_examples_miss()
    {
        // 후보 27개(candidates.cs)와 손으로 쓴 뮤턴트 4개를 기존 예제 묶음으로 돌리면 8개가 살아남습니다.
        // 예제가 월~금, 앞으로 가는 경우만 써서 주말 세기(cond4), 거꾸로 된 구간(cond2, unary1, swap1), 같은 날(boundary1)을 시험하지 않습니다.
        string[] expected =
        [
            "GapTarget.CountBusinessDays.boundary1",
            "GapTarget.CountBusinessDays.cond2",
            "GapTarget.CountBusinessDays.cond4",
            "GapTarget.CountBusinessDays.swap1",
            "GapTarget.CountBusinessDays.unary1",
            "hand.M2-always-forward",
            "hand.M3-count-excludes-end",
            "hand.M5-zero-moves-off-weekend",
        ];
        await Assert.That(Survivors("examples")).IsEquivalentTo(expected);

        // 속성 넷(GapSuites.Properties)을 더한 묶음에서는 하나도 살아남지 않습니다(무한 재귀는 호스트 충돌, 무한 루프는 시간 초과로 잡힘).
        await Assert.That(Survivors("properties")).IsEmpty();
    }
    // </snippet>

    [Test, Property("Objective", "C29-O2")]
    public async Task Subclass_mutants_agree_with_the_real_sweep()
    {
        // GapTargetMutants는 실제 스윕의 뮤턴트 일부를 하위 클래스로 옮겨 테스트 안에서 빠르게 재현합니다. 살아남는지가 같아야 합니다.
        var simulated = MutantAssert.Survivors(GapSuites.Examples, GapTargetMutants.All);
        var real = Survivors("examples");
        (string Subclass, string Recorded)[] pairs =
        [
            ("M1 토요일만 주말", "IsWeekend.operand2"),
            ("M2 뒤로 갈 때도 앞으로", "hand.M2-always-forward"),
            ("M3 Count가 시작일을 넣고 끝 날을 뺌", "hand.M3-count-excludes-end"),
            ("M4 Count가 음수 부호를 잃음", "GapTarget.CountBusinessDays.unary1"),
            ("M5 0일이면 주말에서 다음 영업일로", "hand.M5-zero-moves-off-weekend"),
            ("M6 한 칸 더 감", "hand.M6-one-step-too-many"),
        ];
        foreach (var (subclass, recorded) in pairs)
            await Assert.That(simulated.Contains(subclass)).IsEqualTo(real.Contains(recorded));
    }
}
