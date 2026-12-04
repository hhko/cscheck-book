using CsCheck;
using CsCheckBook.C21.Sut;

namespace CsCheckBook.C21.Exercises;

/// <summary>C21 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C21Exercises
{
    /// <summary>C21-E1: Check.BigO로 DedupeComplexity.Quadratic과 Linear의 복잡도를 추정하세요.</summary>
    [Test, Explicit, Property("Exercise", "C21-E1")]
    public void Estimate_complexity()
    {
        _ = DedupeComplexity.Linear([]);
        throw new NotImplementedException("과제 C21-E1을 구현하세요.");
    }

    /// <summary>C21-E2: TwoStagePipeline에 Causal 영역을 표시해 Causal.Profile로 프로파일하고, 어느 작업을 빠르게 해야 전체가 빨라지는지 결과로 보이세요.</summary>
    [Test, Explicit, Property("Exercise", "C21-E2")]
    public void Causal_profile()
    {
        TwoStagePipeline.Run(0, 0);
        throw new NotImplementedException("과제 C21-E2를 구현하세요.");
    }
}
