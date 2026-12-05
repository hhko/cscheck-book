using CsCheck;
using CsCheckBook.C27.Sut;

namespace CsCheckBook.C27.Exercises;

/// <summary>C27 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C27Exercises
{
    /// <summary>C27-E1: LegacyCalculator.RangeSum을 오라클로 삼아 ModernCalculator.RangeSum을 검사하고, Faster로 신버전이 더 빠른지도 확인하세요.</summary>
    [Test, Explicit, Property("Exercise", "C27-E1")]
    public void Legacy_oracle()
    {
        _ = LegacyCalculator.RangeSum(1, 10);
        throw new NotImplementedException("과제 C27-E1을 구현하세요.");
    }

    /// <summary>C27-E2: ModernCalculatorMutants.All을 모두 잡고 ModernCalculator는 통과하는 안전망을 만드세요. 빈 구간과 한 칸 구간, 큰 구간이 모두 나와야 합니다.</summary>
    [Test, Explicit, Property("Exercise", "C27-E2")]
    public void Refactoring_safety_net()
    {
        _ = ModernCalculatorMutants.All;
        throw new NotImplementedException("과제 C27-E2를 구현하세요.");
    }
}
