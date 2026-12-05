using System.Diagnostics;
using System.Reflection;
using CsCheck;
using CsCheckBook.C28.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C28.Examples;

/// <summary>안티패턴마다 문제를 재현하는 테스트와 고친 테스트를 짝으로 둡니다.</summary>
public class AntiPatternExamples
{
    static readonly (string Name, Func<int, int, int[]> Split)[] NegativeMutant = [WeakSuiteMutants.All[0]];
    static readonly (string Name, Func<int, int, int[]> Split)[] DropsRemainder = [WeakSuiteMutants.All[2]];

    // <snippet id="C28-ap001">
    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-001")]
    public async Task Tautology_copies_the_bug_into_the_expected_value()
    {
        // 안티패턴: 구현과 같은 식(t / n + (i < t % n ? 1 : 0))으로 기대값을 계산합니다. 식에 든 버그가 기대값에도 들어갑니다.
        static int[] Expected(int t, int n) => [.. Enumerable.Range(0, n).Select(i => t / n + (i < t % n ? 1 : 0))];
        var survivors = MutantAssert.Survivors<Func<int, int, int[]>>(
            f => SplitProperties.Inputs.Sample((t, n) => f(t, n).SequenceEqual(Expected(t, n)), iter: 1_000), NegativeMutant);
        await Assert.That(survivors).IsEquivalentTo(["음수 합계에서 나머지 잃음"]);
    }

    [Test, Property("Objective", "C28-O1"), Property("Objective", "C28-O2"), Property("Practice", "AP-001")]
    public async Task Independent_properties_catch_the_copied_bug()
    {
        // 고친 속성: 합 보존, 고른 분배, 순서처럼 구현과 독립인 성질을 봅니다.
        var survivors = MutantAssert.Survivors<Func<int, int, int[]>>(
            f => SplitProperties.Inputs.Sample((t, n) => SplitProperties.Holds(f, t, n), iter: 1_000), NegativeMutant);
        await Assert.That(survivors).IsEmpty();
    }
    // </snippet>

    // <snippet id="C28-ap002">
    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-002")]
    public async Task Heavy_where_throws_away_most_values()
    {
        // 안티패턴: 1000의 배수만 남기는 Where. 값 하나를 찾으려고 Check.WhereLimit(기본 100)번까지 만들어 보고, 못 찾으면 실패합니다.
        var e = ShouldFail.With(() => Gen.Int[0, 1_000_000].Where(x => x % 1000 == 0).Sample(x => x % 1000 == 0, iter: 100));
        await Assert.That(e.InnerException?.Message).IsEqualTo("Failing Where max count");

        // 한도 안에 들어도 버리는 만큼 느립니다. 5의 배수만 남기면 평균 5배를 만듭니다(100번 안에 못 찾을 확률은 값마다 2e-10).
        var tried = 0;
        Gen.Int[0, 1_000_000].Where(x => { Interlocked.Increment(ref tried); return x % 5 == 0; })
            .Sample(x => x % 5 == 0, iter: 100, threads: 1);
        Out.WriteLine($"값 100개에 {tried}번 생성");
        await Assert.That(tried).IsGreaterThan(200);
    }

    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-002")]
    public async Task Select_makes_the_wanted_values_directly()
    {
        // 고친 생성기: 처음부터 원하는 값을 만듭니다. 버리는 값이 없습니다.
        var made = 0;
        Gen.Int[0, 200_000].Select(x => { Interlocked.Increment(ref made); return x * 5; })
            .Sample(x => x % 5 == 0, iter: 100, threads: 1);
        await Assert.That(made).IsEqualTo(100);
    }
    // </snippet>

    /// <summary>나머지를 실제로 나누는 경우(칸 수가 합계 이하이고 나머지가 있음)의 비율입니다.</summary>
    static double RemainderShare(Gen<(int Total, int Parts)> gen)
    {
        int hits = 0, all = 0;
        gen.Sample((t, n) =>
        {
            all++;
            if (n <= Math.Abs(t) && t % n != 0) hits++;
        }, iter: 10_000, threads: 1);
        return (double)hits / all;
    }

    // <snippet id="C28-ap003">
    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-003")]
    public async Task Wide_generator_rarely_reaches_the_case()
    {
        // 안티패턴: 칸 수를 넓게 잡으면 칸이 합계보다 많아 거의 모든 칸이 0입니다. 통과해도 나머지 분배는 거의 시험되지 않았습니다.
        var share = RemainderShare(Gen.Int[-1000, 1000].Select(Gen.Int[1, 1_000_000]));
        Out.WriteLine($"나머지가 있는 경우: {share:P2}");
        await Assert.That(share).IsLessThan(0.01);
    }

    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-003")]
    public async Task Check_the_distribution_before_trusting_the_generator()
    {
        // 고친 생성기: 분포를 재고 칸 수를 작게 잡아 중요한 경우가 대부분을 차지하게 합니다.
        var share = RemainderShare(SplitProperties.Inputs);
        Out.WriteLine($"나머지가 있는 경우: {share:P2}");
        await Assert.That(share).IsGreaterThan(0.7);
    }
    // </snippet>

    // <snippet id="C28-ap004">
    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-004")]
    public async Task Reading_the_clock_tests_one_hour()
    {
        // 안티패턴: 지금 시각을 직접 읽으면 몇 번을 돌려도 확인하는 시각은 하나(정각을 넘기면 둘)입니다.
        HashSet<int> hoursSeen = [];
        for (var i = 0; i < 100; i++)
        {
            _ = AntiPatternTargets.IsHappyHourNow();
            hoursSeen.Add(DateTime.Now.Hour);
        }
        await Assert.That(hoursSeen.Count).IsLessThanOrEqualTo(2);
    }

    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-004")]
    public async Task Inject_the_clock_instead_of_reading_it()
    {
        // 고친 버전: 시계를 생성기로 만들어 하루의 모든 시각을 시험하고, 실패하면 시드로 같은 시각을 재현합니다.
        HashSet<int> hoursSeen = [];
        Gen.Int[0, 23].Select(Gen.Int[0, 59]).Sample((h, m) =>
        {
            hoursSeen.Add(h);
            return AntiPatternTargets.IsHappyHour(new FixedClock(new DateTimeOffset(2026, 1, 1, h, m, 0, TimeSpan.Zero))) == h is 17 or 18;
        }, iter: 1_000, threads: 1);
        await Assert.That(hoursSeen.Count).IsEqualTo(24);
    }
    // </snippet>

    // <snippet id="C28-ap005">
    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-005")]
    public async Task Shared_state_leaks_between_iterations()
    {
        // 안티패턴: 반복 밖에서 만든 집계기를 모든 반복이 같이 씁니다. 앞 반복의 합이 남아 있어 실패합니다.
        var shared = new Tally();
        var e = ShouldFail.With(() => Gen.Int[1, 100].Sample(x =>
        {
            shared.Add(x);
            return shared.Total == x;
        }, threads: 1));
        await Assert.That(e.Message).Contains("Set seed");
    }

    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-005")]
    public void Make_state_inside_each_iteration()
    {
        // 고친 버전: 반복마다 새로 만듭니다. 여러 스레드로 돌려도 서로 섞이지 않습니다.
        Gen.Int[1, 100].Sample(x =>
        {
            var tally = new Tally();
            tally.Add(x);
            return tally.Total == x;
        });
    }
    // </snippet>

    // <snippet id="C28-ap006">
    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-006")]
    public async Task Weakening_a_failing_property_hides_the_bug()
    {
        // 안티패턴: 합 보존이 실패하자 ==를 <=로 약하게 바꿉니다. "나머지 버림" 버그가 그대로 통과합니다.
        var survivors = MutantAssert.Survivors<Func<int, int, int[]>>(
            f => SplitProperties.Inputs.Sample((t, n) => f(t, n).Sum() <= t, iter: 1_000), DropsRemainder);
        await Assert.That(survivors).IsEquivalentTo(["나머지 버림"]);
    }

    [Test, Property("Objective", "C28-O2"), Property("Practice", "AP-006")]
    public async Task Exact_property_keeps_catching_the_bug()
    {
        // 고친 대응: 속성은 그대로 두고 반례가 실제 버그인지 확인합니다. 원래 속성은 버그를 잡습니다.
        var survivors = MutantAssert.Survivors<Func<int, int, int[]>>(
            f => SplitProperties.Inputs.Sample((t, n) => f(t, n).Sum() == t, iter: 1_000), DropsRemainder);
        await Assert.That(survivors).IsEmpty();
    }
    // </snippet>

    // <snippet id="C28-ap007">
    [Test, Property("Objective", "C28-O2"), Property("Objective", "C28-O3"), Property("Practice", "AP-007")]
    public async Task Debug_build_marks_the_optimizer_disabled()
    {
        // 안티패턴: Debug 빌드는 어셈블리에 최적화를 끈다는 표시를 붙입니다. 그 상태로 잰 성능은 실제와 다릅니다.
        var debug = new DebuggableAttribute(DebuggableAttribute.DebuggingModes.Default | DebuggableAttribute.DebuggingModes.DisableOptimizations);
        await Assert.That(debug.IsJITOptimizerDisabled).IsTrue();
    }

    [Test, Property("Objective", "C28-O2"), Property("Objective", "C28-O3"), Property("Practice", "AP-007")]
    public async Task Measure_performance_only_in_an_optimized_build()
    {
        // 고친 버전: 성능 테스트 전에 이 어셈블리가 최적화된 빌드인지 확인합니다.
        var debuggable = typeof(AntiPatternTargets).Assembly.GetCustomAttribute<DebuggableAttribute>();
        await Assert.That(debuggable?.IsJITOptimizerDisabled ?? false).IsFalse();
    }
    // </snippet>

    // <snippet id="C28-ap008">
    [Test, Property("Objective", "C28-O2"), Property("Objective", "C28-O3"), Property("Practice", "AP-008")]
    public async Task Zero_iterations_check_nothing()
    {
        // 안티패턴: iter: 0은 언제나 거짓인 속성도 한 번도 부르지 않고 통과시킵니다(공허한 참).
        var calls = 0;
        Gen.Int.Sample(_ => { Interlocked.Increment(ref calls); return false; }, iter: 0);
        await Assert.That(calls).IsEqualTo(0);
    }

    [Test, Property("Objective", "C28-O2"), Property("Objective", "C28-O3"), Property("Practice", "AP-008")]
    public async Task Count_the_calls_and_reject_zero()
    {
        // 고친 버전: 속성이 실제로 몇 번 불렸는지 셉니다. 전역 설정은 CsCheck 5.0부터 아무것도 돌리지 않는 값을 거절합니다.
        var calls = 0;
        Gen.Int.Sample(_ => { Interlocked.Increment(ref calls); return true; }, iter: 100);
        await Assert.That(calls).IsEqualTo(100);

        var e = ShouldFail.With(() => Check.Iter = 0);
        await Assert.That(e.Message).StartsWith("Check.Iter (CsCheck_Iter) must be ");
    }
    // </snippet>
}
