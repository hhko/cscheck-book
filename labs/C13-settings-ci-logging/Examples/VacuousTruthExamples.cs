using System.Globalization;
using CsCheck;
using CsCheckBook.Common;

namespace CsCheckBook.C13.Examples;

[Property("Chapter", "C13")]
public class VacuousTruthExamples
{
    // <snippet id="C13-vacuous">
    [Test, Property("Objective", "C13-O3")]
    public async Task Iter_zero_passes_without_running()
    {
        // iter: 0은 한 번도 실행하지 않고 통과합니다. 늘 거짓인 속성도 통과합니다(공허한 참).
        var runs = 0;
        Gen.Int.Sample(_ => { Interlocked.Increment(ref runs); return false; }, iter: 0);
        await Assert.That(runs).IsEqualTo(0);
    }

    [Test, Property("Objective", "C13-O3")]
    public async Task Rare_preconditions_make_implications_vacuous()
    {
        // "x가 조건을 만족하면 성질이 성립한다"를 x => !조건 || 성질로 쓰면, 조건이 드물 때 거의 모든 실행이 공허하게 통과합니다.
        // classify로 몇 번이 실제로 성질을 검사했는지 확인합니다.
        List<string> lines = [];
        Gen.Int.Sample(
            classify: x => x is > 1_000 and < 1_010 ? "checked" : "vacuous",
            writeLine: lines.Add);
        foreach (var line in lines) Out.WriteLine(line);
        await Assert.That(lines.Any(l => l.Contains("vacuous"))).IsTrue();
    }
    // </snippet>

    // <snippet id="C13-threads-one">
    [Test, Property("Objective", "C13-O3")]
    public async Task Threads_one_for_tests_that_touch_shared_state()
    {
        // 속성이 스레드 상태(현재 문화권)나 공유 객체를 바꾸면 threads: 1로 한 스레드에서만 돌리고, 끝나면 되돌립니다.
        HashSet<int> threadIds = [];
        List<string> shared = [];
        var original = CultureInfo.CurrentCulture;
        try
        {
            Gen.OneOf(Gen.Const("en-US"), Gen.Const("de-DE"), Gen.Const("ko-KR")).Sample(name =>
            {
                threadIds.Add(Environment.CurrentManagedThreadId);
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
                shared.Add(1.5m.ToString(CultureInfo.CurrentCulture));
            }, threads: 1);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
        await Assert.That(threadIds.Count).IsEqualTo(1);
        await Assert.That(shared.Count).IsEqualTo((int)Check.Iter);
    }
    // </snippet>
}
