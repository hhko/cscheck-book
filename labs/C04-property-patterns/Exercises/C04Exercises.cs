using CsCheck;
using CsCheckBook.C04.Sut;

namespace CsCheckBook.C04.Exercises;

/// <summary>C04 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C04Exercises
{
    /// <summary>C04-E1: Varint 왕복 속성과 Slug 멱등 속성을 쓰세요. 힌트: Gen.Long, Gen.String.</summary>
    [Test, Explicit, Property("Exercise", "C04-E1")]
    public void Varint_round_trips_and_slug_is_idempotent()
    {
        _ = (Varint.Encode(0), Slug.Of(""));
        throw new NotImplementedException("과제 C04-E1을 구현하세요.");
    }

    /// <summary>
    /// C04-E2: 두 근을 먼저 생성하고 계수를 만들어 QuadraticSolver.Roots가 그 근을 돌려주는지 검사하세요.
    /// 정확한 == 대신 Check.AreClose(atol, rtol, x, y)로 비교하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C04-E2")]
    public void Solver_roots_are_close_to_generated_roots()
    {
        _ = QuadraticSolver.Roots(1, 0, -1);
        throw new NotImplementedException("과제 C04-E2를 구현하세요.");
    }

    /// <summary>C04-E3: 왕복 속성으로 RunLengthBug1의 반례를 찾으세요. 힌트: 같은 바이트가 길게 이어지는 입력을 만드세요.</summary>
    [Test, Explicit, Property("Exercise", "C04-E3")]
    public void Round_trip_finds_the_run_length_bug()
    {
        _ = RunLengthBug1.Encode([]);
        throw new NotImplementedException("과제 C04-E3을 구현하세요.");
    }

    /// <summary>C04-E4: SortingMutants.All을 모두 잡는 속성 조합을 MutantAssert.KillsAll로 확인하세요.</summary>
    [Test, Explicit, Property("Exercise", "C04-E4")]
    public void Properties_kill_all_sorting_mutants()
    {
        _ = Sorting.InsertionSort([]);
        throw new NotImplementedException("과제 C04-E4를 구현하세요.");
    }
}
