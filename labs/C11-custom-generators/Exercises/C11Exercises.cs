using CsCheck;
using CsCheckBook.C11.Sut;

namespace CsCheckBook.C11.Exercises;

/// <summary>C11 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C11Exercises
{
    /// <summary>
    /// C11-E1: Gen&lt;SemVer&gt;를 상속한 생성기를 직접 구현하세요. 난수는 pcg에서만 뽑고, 릴리스가 프리릴리스보다 작은 크기를 갖게 하고,
    /// min보다 커지면 조기 중단하세요. 생성값이 Parse/ToString 왕복을 지키는지 검사하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C11-E1")]
    public void Custom_semver_generator()
    {
        _ = SemVer.Parse("1.0.0");
        throw new NotImplementedException("과제 C11-E1을 구현하세요.");
    }

    /// <summary>C11-E2: new PCG(stream, seed)로 값을 뽑고, ToString/Parse로 상태를 왕복해 같은 수열이 나오는지 확인하세요. Gen.Seed로 여러 시드를 검사하세요.</summary>
    [Test, Explicit, Property("Exercise", "C11-E2")]
    public void Pcg_replays_from_its_seed()
    {
        throw new NotImplementedException("과제 C11-E2를 구현하세요.");
    }

    /// <summary>C11-E3: 직접 만든 생성기로 SemVer 비교 규칙을 검사해 SemVerMutants.All을 모두 잡으세요(MutantAssert.KillsAll).</summary>
    [Test, Explicit, Property("Exercise", "C11-E3")]
    public void Properties_kill_all_semver_mutants()
    {
        _ = SemVerMutants.All;
        throw new NotImplementedException("과제 C11-E3을 구현하세요.");
    }
}
