using CsCheck;
using CsCheckBook.C01.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C01.Solutions;

public class C01E2_StrongerThanExamplesSolution
{
    static bool Holds(Func<string, int, string> truncate, string text, int max)
    {
        var r = truncate(text, max);
        if (!text.StartsWith(r, StringComparison.Ordinal)) return false;
        if (text.Length <= max) return r == text;
        var splitsPair = r.Length > 0 && char.IsSurrogatePair(text[r.Length - 1], text[r.Length]);
        var shortenedForPair = r.Length == max - 1 && char.IsSurrogatePair(text[max - 1], text[max]);
        return !splitsPair && (r.Length == max || shortenedForPair);
    }

    [Test, Property("Exercise", "C01-E2"), Property("Objective", "C01-O3")]
    public void Property_kills_all_truncate_mutants()
    {
        // 길이 0~8 문자열과 최대 길이 0~8: 같은 길이, 최대 길이 0, 이모지 경계가 모두 자주 나옵니다.
        var cases = Gen.String[Gen.Char["ab😀"], 0, 8].Select(Gen.Int[0, 8]);
        MutantAssert.KillsAll(
            truncate => cases.Sample((text, max) => Holds(truncate, text, max), iter: 10_000),
            TextTruncate.Apply,
            TextTruncateMutants.All);
    }
}
