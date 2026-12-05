using CsCheck;
using CsCheckBook.C27.Examples;
using CsCheckBook.C27.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C27.Solutions;

public class C27Solutions
{
    [Test, Category("Timing"), NotInParallel("Faster")]
    [Property("Exercise", "C27-E1"), Property("Objective", "C27-O4")]
    public void Legacy_oracle()
    {
        RangeGen.Ranges.Sample(r => ModernCalculator.RangeSum(r.A, r.B) == LegacyCalculator.RangeSum(r.A, r.B), iter: 1_000);
        RangeGen.Ranges.Faster(r => ModernCalculator.RangeSum(r.A, r.B), r => LegacyCalculator.RangeSum(r.A, r.B), threads: 1);
    }

    [Test, Property("Exercise", "C27-E2"), Property("Objective", "C27-O3"), Property("Objective", "C27-O4")]
    public void Refactoring_safety_net()
    {
        // 한 칸 구간(d = 0)은 표본마다 1/14 확률로 나오므로 1,000번이면 놓칠 확률이 1e-30 아래입니다.
        MutantAssert.KillsAll<Func<int, int, long>>(
            f => RangeGen.Ranges.Sample(r => f(r.A, r.B) == LegacyCalculator.RangeSum(r.A, r.B), iter: 1_000),
            ModernCalculator.RangeSum,
            ModernCalculatorMutants.All);
    }
}
