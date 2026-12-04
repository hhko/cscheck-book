using CsCheck;
using CsCheckBook.C03.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C03.Examples;

[Property("Chapter", "C03")]
public class SeedExamples
{
    static readonly Gen<(int, int)> Pairs = FailureMessageExamples.Pairs;
    static bool BugRule(int a, int b) => FailureMessageExamples.DistanceRule(AbsDistanceBug1.Of, a, b);
    static bool FixedRule(int a, int b) => FailureMessageExamples.DistanceRule(AbsDistance.Of, a, b);

    // <snippet id="C03-seed-replay">
    [Test, Property("Objective", "C03-O2")]
    public async Task Seed_from_the_message_replays_the_same_counterexample()
    {
        var first = ShouldFail.With(() => Pairs.Sample(BugRule, iter: 10_000));
        var seed = ShouldFail.SeedOf(first);

        // seed: 인자로 넘기면 그 시드의 입력부터 시작합니다. iter: 1이면 그 입력 하나만 검사합니다.
        var replay = ShouldFail.With(() => Pairs.Sample(BugRule, seed: seed, iter: 1));
        await Assert.That(FailureMessageExamples.CounterexampleOf(replay))
            .IsEqualTo(FailureMessageExamples.CounterexampleOf(first));
    }
    // </snippet>

    [Test, Property("Objective", "C03-O2")]
    public async Task Replaying_with_more_iterations_continues_shrinking()
    {
        var first = ShouldFail.With(() => Pairs.Sample(BugRule, iter: 10_000));
        var seed = ShouldFail.SeedOf(first);

        // 같은 시드에서 반복을 더 주면 그 반례보다 작은 반례를 계속 찾습니다. 결과는 같거나 더 단순합니다.
        var resumed = ShouldFail.With(() => Pairs.Sample(BugRule, seed: seed, iter: 10_000));
        var pair = FailureMessageExamples.PairLine.Match(FailureMessageExamples.CounterexampleOf(resumed));
        await Assert.That(pair.Success).IsTrue();
    }

    [Test, Property("Objective", "C03-O2")]
    public async Task Check_Seed_holds_the_CsCheck_Seed_environment_variable()
    {
        // Check.Seed는 CsCheck_Seed 환경변수에서 읽은 기본 시드입니다. seed: 인자를 생략하면 이 값이 쓰입니다.
        var fromEnvironment = Environment.GetEnvironmentVariable("CsCheck_Seed");
        await Assert.That(Check.Seed is null).IsEqualTo(string.IsNullOrWhiteSpace(fromEnvironment));
    }

    // <snippet id="C03-reproduce-then-fix">
    [Test, Property("Objective", "C03-O2"), Property("Practice", "BP-006")]
    public async Task Reproduce_with_the_seed_then_confirm_the_fix()
    {
        // 1) 실패를 시드로 재현합니다.
        var seed = ShouldFail.SeedOf(ShouldFail.With(() => Pairs.Sample(BugRule, iter: 10_000)));
        var again = ShouldFail.With(() => Pairs.Sample(BugRule, seed: seed, iter: 1));
        await Assert.That(again).IsNotNull();

        // 2) 고친 구현은 같은 시드에서 통과합니다. 재현이 있어야 고쳐졌다고 말할 수 있습니다.
        Pairs.Sample(FixedRule, seed: seed, iter: 1);
        Pairs.Sample(FixedRule, iter: 10_000);
    }
    // </snippet>
}
