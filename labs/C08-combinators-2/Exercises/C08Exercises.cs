using CsCheck;
using CsCheckBook.C08.Sut;

namespace CsCheckBook.C08.Exercises;

/// <summary>C08 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C08Exercises
{
    /// <summary>
    /// C08-E1: SelectMany(또는 쿼리 구문)로 유효한 구간(Start &lt;= End) 목록 생성기를 만들고,
    /// IntervalMerge.Merge 결과가 입력과 같은 점을 덮는지 검사하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C08-E1")]
    public void Merged_intervals_cover_the_same_points()
    {
        _ = IntervalMerge.Merge([]);
        throw new NotImplementedException("과제 C08-E1을 구현하세요.");
    }

    /// <summary>C08-E2: 병합 결과는 서로 겹치지도 맞닿지도 않아야 합니다. 이 규칙으로 IntervalMergeBug1의 반례를 찾으세요.</summary>
    [Test, Explicit, Property("Exercise", "C08-E2")]
    public void Separation_rule_finds_the_merge_bug()
    {
        _ = IntervalMergeBug1.Merge([]);
        throw new NotImplementedException("과제 C08-E2를 구현하세요.");
    }

    /// <summary>C08-E3: IntervalMergeMutants.All을 모두 잡는 속성을 MutantAssert.KillsAll로 확인하세요. 힌트: Gen.Shuffle로 입력 순서도 바꿔 보세요.</summary>
    [Test, Explicit, Property("Exercise", "C08-E3")]
    public void Properties_kill_all_merge_mutants()
    {
        _ = IntervalMergeMutants.All;
        throw new NotImplementedException("과제 C08-E3을 구현하세요.");
    }
}
