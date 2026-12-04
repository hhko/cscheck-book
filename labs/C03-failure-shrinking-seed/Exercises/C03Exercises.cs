using CsCheck;
using CsCheckBook.C03.Sut;

namespace CsCheckBook.C03.Exercises;

/// <summary>C03 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C03Exercises
{
    /// <summary>
    /// C03-E1: AbsDistanceBug1의 거리 규칙(0 이상, 작은 값 + 거리 = 큰 값)을 속성으로 쓰고 실패시키세요.
    /// 실패 메시지의 마지막 줄에서 최소 반례를 읽고, 두 값의 차이가 왜 문제인지 확인하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C03-E1")]
    public void Distance_bug_counterexample_overflows_int()
    {
        _ = AbsDistanceBug1.Of(0, 0);
        throw new NotImplementedException("과제 C03-E1을 구현하세요.");
    }

    /// <summary>
    /// C03-E2: 패치를 1 올린 버전이 더 크다는 속성으로 VersionTripleBug1의 반례를 찾고,
    /// 그 반례를 이름 있는 예제 단언으로 남기세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C03-E2")]
    public void Version_bug_counterexample_becomes_an_example()
    {
        _ = VersionTripleBug1.Compare(default, default);
        throw new NotImplementedException("과제 C03-E2를 구현하세요.");
    }

    /// <summary>
    /// C03-E3: C03-E1의 실패에서 시드를 꺼내 seed: 로 같은 반례를 재현하고,
    /// print: 로 반례를 "a=…, b=…" 형식으로 출력하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C03-E3")]
    public void Seed_replays_and_print_formats_the_counterexample()
    {
        _ = AbsDistance.Of(0, 0);
        throw new NotImplementedException("과제 C03-E3을 구현하세요.");
    }
}
