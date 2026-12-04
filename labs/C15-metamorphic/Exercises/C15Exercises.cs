using CsCheck;
using CsCheckBook.C15.Sut;

namespace CsCheckBook.C15.Exercises;

/// <summary>C15 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C15Exercises
{
    /// <summary>
    /// C15-E1: Gen.Metamorphic으로 "라인을 다른 순서로 넣어도 (라인, 몫) 쌍의 모음은 같다"는 관계를 쓰고,
    /// SampleMetamorphic으로 DiscountAllocator.Allocate를 검사하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C15-E1")]
    public void Order_independent_allocation()
    {
        _ = DiscountAllocator.Allocate(0, []);
        throw new NotImplementedException("과제 C15-E1을 구현하세요.");
    }

    /// <summary>C15-E2: Statistics.Median의 부호 대칭 관계 Median(-xs) == -Median(xs)를 Sample로 검사하세요.</summary>
    [Test, Explicit, Property("Exercise", "C15-E2")]
    public void Median_sign_symmetry()
    {
        _ = Statistics.Median([1]);
        throw new NotImplementedException("과제 C15-E2를 구현하세요.");
    }

    /// <summary>C15-E3: 같은 관계로 DiscountAllocatorBug1.Allocate의 순서 의존 버그를 찾고 반례를 확인하세요.</summary>
    [Test, Explicit, Property("Exercise", "C15-E3")]
    public void Order_bug_counterexample()
    {
        _ = DiscountAllocatorBug1.Allocate(0, []);
        throw new NotImplementedException("과제 C15-E3을 구현하세요.");
    }
}
