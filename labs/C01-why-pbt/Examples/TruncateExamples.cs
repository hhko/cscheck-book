using CsCheck;
using CsCheckBook.C01.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C01.Examples;

/// <summary>문자열 자르기의 예제 테스트와 속성을 같은 뮤턴트로 비교합니다.</summary>
[Property("Chapter", "C01")]
public class TruncateExamples
{
    /// <summary>'a', 'b'와 이모지 한 개의 서로게이트 두 코드 단위로 짧은 문자열을 만듭니다.</summary>
    internal static readonly Gen<string> Text = Gen.String[Gen.Char["ab😀"], 0, 8];
    internal static readonly Gen<int> MaxLength = Gen.Int[0, 8];

    /// <summary>자르기 규칙: 앞부분이고, 최대 길이를 넘지 않고, 서로게이트 쌍을 가르지 않으며, 필요한 만큼만 줄입니다.</summary>
    internal static bool Holds(Func<string, int, string> truncate, string text, int max)
    {
        var r = truncate(text, max);
        if (!text.StartsWith(r, StringComparison.Ordinal)) return false;
        if (text.Length <= max) return r == text;
        var splitsPair = r.Length > 0 && char.IsSurrogatePair(text[r.Length - 1], text[r.Length]);
        var shortenedForPair = r.Length == max - 1 && char.IsSurrogatePair(text[max - 1], text[max]);
        return !splitsPair && (r.Length == max || shortenedForPair);
    }

    internal static void Property(Func<string, int, string> truncate) =>
        Text.Select(MaxLength).Sample((text, max) => Holds(truncate, text, max), iter: 10_000);

    /// <summary>작성자가 고른 예제 세 개. TextTruncate.Apply의 모든 줄을 실행합니다.</summary>
    internal static void ExampleSuite(Func<string, int, string> truncate)
    {
        Expect(truncate("hello", 3) == "hel");
        Expect(truncate("hi", 5) == "hi");
        Expect(truncate("a😀b", 2) == "a");
    }

    static void Expect(bool condition)
    {
        if (!condition) throw new InvalidOperationException("예제 테스트 실패");
    }

    [Test, Property("Objective", "C01-O2")]
    public async Task Property_finds_the_split_surrogate_pair()
    {
        Property(TextTruncate.Apply);
        CsCheckException e = ShouldFail.With(() => Property(TextTruncateBug1.Apply));
        await Assert.That(e.Message).IsNotEmpty();
    }

    // <snippet id="C01-mutant-score">
    [Test, Property("Objective", "C01-O3")]
    public async Task Property_kills_more_mutants_than_examples()
    {
        var byExamples = MutantAssert.Survivors(ExampleSuite, TextTruncateMutants.All);
        var byProperty = MutantAssert.Survivors(Property, TextTruncateMutants.All);

        await Assert.That(byExamples.Count).IsEqualTo(2);
        await Assert.That(byProperty.Count).IsEqualTo(0);
    }
    // </snippet>
}
