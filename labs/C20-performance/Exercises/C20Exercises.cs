using CsCheck;
using CsCheckBook.C20.Sut;

namespace CsCheckBook.C20.Exercises;

/// <summary>C20 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C20Exercises
{
    /// <summary>C20-E1: SumVariants.Loop과 SumVariants.Naive를 Faster로 비교하고(threads: 1), 결과 줄의 배율을 읽으세요. IInvoke 구조체로도 비교해 보세요.</summary>
    [Test, Explicit, Property("Exercise", "C20-E1")]
    public void Compare_two_sums()
    {
        _ = SumVariants.Loop([]);
        throw new NotImplementedException("과제 C20-E1을 구현하세요.");
    }

    /// <summary>C20-E2: warmUp과 allocAll을 켜고 다시 재 결과 줄의 alloc, jit를 확인하고, FasterAsync로 비동기 버전도 비교하세요.</summary>
    [Test, Explicit, Property("Exercise", "C20-E2")]
    public void Measurement_hygiene()
    {
        _ = SumVariants.Naive([]);
        throw new NotImplementedException("과제 C20-E2를 구현하세요.");
    }
}
