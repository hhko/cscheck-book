using CsCheck;
using CsCheckBook.C01.Sut;

namespace CsCheckBook.C01.Exercises;

/// <summary>
/// C01-E2: TextTruncate의 규칙(앞부분, 최대 길이 이하, 서로게이트 쌍 보존, 필요한 만큼만 줄임)을 속성으로 쓰고,
/// MutantAssert.KillsAll로 정상 구현은 통과하고 TextTruncateMutants.All은 모두 검출되는지 확인하세요.
/// 힌트: 길이가 최대 길이와 같은 경우와 최대 길이 0이 생성되도록 범위를 정하세요.
/// </summary>
public class C01E2_StrongerThanExamplesExercise
{
    [Test, Explicit, Property("Exercise", "C01-E2")]
    public void Property_kills_all_truncate_mutants()
    {
        // TODO: MutantAssert.KillsAll(check, TextTruncate.Apply, TextTruncateMutants.All)
        _ = TextTruncate.Apply("", 0);
        throw new NotImplementedException("과제 C01-E2를 구현하세요.");
    }
}
