using CsCheck;
using CsCheckBook.C27.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C27.Examples;

public class AdoptionExamples
{
    // <snippet id="C27-choose">
    [Test, Property("Objective", "C27-O1")]
    public void Choose_the_technique_by_the_question_you_can_answer()
    {
        // 정답을 아는가? 구버전이 정답이면 오라클 비교(Sample)입니다.
        RangeGen.Ranges.Sample(r => ModernCalculator.RangeSum(r.A, r.B) == LegacyCalculator.RangeSum(r.A, r.B), iter: 200);

        // 정답은 몰라도 입력과 출력의 관계를 아는가? 구간을 둘로 나눠 더해도 같다는 메타모픽 관계입니다.
        RangeGen.Ranges.Select(Gen.Int[0, 100]).Sample((r, k) =>
        {
            var m = r.A + k;
            return ModernCalculator.RangeSum(r.A, r.B) == ModernCalculator.RangeSum(r.A, Math.Min(m, r.B)) + ModernCalculator.RangeSum(Math.Min(m, r.B) + 1, r.B);
        }, iter: 200);

        // 언제나 지켜지는 성질을 아는가? 빈 구간의 합은 0이라는 불변식입니다.
        RangeGen.Ranges.Where(r => r.A > r.B).Sample(r => ModernCalculator.RangeSum(r.A, r.B) == 0, iter: 200);

        // 상태가 있으면 ModelBased와 Parallel, 출력을 고정하려면 Hash, 속도가 문제면 Faster, 설계를 증명하려면 Spec입니다.
    }
    // </snippet>

    // <snippet id="C27-coexist">
    [Test, Property("Objective", "C27-O2")]
    [Arguments(1, 10, 55L)]
    [Arguments(5, 5, 5L)]
    [Arguments(3, 1, 0L)]
    public async Task Example_tests_stay_as_documentation(int a, int b, long expected)
    {
        // 예제 테스트는 지우지 않습니다. 읽는 사람에게 동작을 보여 주는 문서이고, 속성이 찾은 반례도 여기에 고정합니다.
        await Assert.That(ModernCalculator.RangeSum(a, b)).IsEqualTo(expected);
    }
    // </snippet>

    // <snippet id="C27-weak-suite">
    [Test, Property("Objective", "C27-O2"), Property("Objective", "C27-O3")]
    public async Task Examples_alone_let_mutants_survive()
    {
        // 예제 셋은 작은 수만 써서 int 오버플로 변형을 놓칩니다. 통과한 테스트를 믿으려면 뮤턴트로 강도를 잽니다.
        var examples = MutantAssert.Survivors<Func<int, int, long>>(
            f => { if (f(1, 10) != 55 || f(5, 5) != 5 || f(3, 1) != 0) throw new InvalidOperationException("예제 실패"); },
            ModernCalculatorMutants.All);
        await Assert.That(examples).IsEquivalentTo(["int로 곱해 오버플로"]);

        // 구버전을 오라클로 삼은 속성을 더하면 모두 잡힙니다.
        var property = MutantAssert.Survivors<Func<int, int, long>>(
            f => RangeGen.Ranges.Sample(r => f(r.A, r.B) == LegacyCalculator.RangeSum(r.A, r.B), iter: 1_000),
            ModernCalculatorMutants.All);
        await Assert.That(property).IsEmpty();
    }
    // </snippet>

    // <snippet id="C27-long-run">
    [Test, Property("Objective", "C27-O3")]
    public async Task Time_runs_for_seconds_instead_of_a_count()
    {
        // time을 주면 iter 대신 그 초만큼 돌립니다. 야간 빌드처럼 시간이 있을 때 같은 속성을 훨씬 많이 확인합니다.
        var count = 0;
        Gen.Int[-1000, 1000].Select(Gen.Int[0, 1000]).Sample((a, d) =>
        {
            Interlocked.Increment(ref count);
            return ModernCalculator.RangeSum(a, a + d) == LegacyCalculator.RangeSum(a, a + d);
        }, time: 1);
        Out.WriteLine($"1초 동안 {count}번");
        await Assert.That(count).IsGreaterThan(100);
    }
    // </snippet>
}

/// <summary>측정끼리 코어를 다투지 않도록 하나씩 돌립니다.</summary>
[Category("Timing"), NotInParallel("Faster")]
public class SafetyNetTimingExamples
{
    // <snippet id="C27-faster">
    [Test, Property("Objective", "C27-O4")]
    public async Task Faster_checks_the_oracle_and_the_speed_together()
    {
        // Faster는 같은 입력으로 두 구현을 번갈아 재고, 결과가 다르면 속도와 상관없이 실패합니다.
        // 구버전을 오라클로 쓰는 비교와 "더 빨라졌다"는 확인이 한 번에 됩니다.
        List<string> lines = [];
        RangeGen.Ranges.Faster(r => ModernCalculator.RangeSum(r.A, r.B), r => LegacyCalculator.RangeSum(r.A, r.B), threads: 1, writeLine: lines.Add);
        Out.WriteLine(lines.Single());
        await Assert.That(lines.Single()).Contains(" faster, sigma = ");
    }
    // </snippet>
}
