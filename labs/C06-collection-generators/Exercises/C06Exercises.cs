using CsCheck;
using CsCheckBook.C06.Sut;

namespace CsCheckBook.C06.Exercises;

/// <summary>C06 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C06Exercises
{
    /// <summary>C06-E1: Dedupe.Apply의 속성(중복 없음, 같은 원소 집합, 처음 나온 순서)을 컬렉션 생성기로 쓰세요.</summary>
    [Test, Explicit, Property("Exercise", "C06-E1")]
    public void Dedupe_keeps_first_occurrences_in_order()
    {
        _ = Dedupe.Apply<int>([]);
        throw new NotImplementedException("과제 C06-E1을 구현하세요.");
    }

    /// <summary>
    /// C06-E2: TopKBug1.Of를 오라클(정렬 후 앞 k개)과 비교해 반례를 찾으세요.
    /// 힌트: 원소 값 범위를 좁혀 동점이 자주 나오게 하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C06-E2")]
    public void Ties_break_the_top_k_bug()
    {
        _ = TopKBug1.Of([], 0);
        throw new NotImplementedException("과제 C06-E2를 구현하세요.");
    }

    /// <summary>
    /// C06-E3: Gen.Int[0, 9].ArrayUnique[11]이 왜 실패하는지 확인하고,
    /// 0~9에서 서로 다른 값 k개(k는 0~10)를 항상 만들 수 있는 생성기를 직접 만드세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C06-E3")]
    public void Unique_values_generator_without_ArrayUnique_limits()
    {
        throw new NotImplementedException("과제 C06-E3을 구현하세요.");
    }
}
