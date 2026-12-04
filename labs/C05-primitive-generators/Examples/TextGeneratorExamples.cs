using CsCheck;

namespace CsCheckBook.C05.Examples;

/// <summary>문자, 문자열 생성기: 범위, 문자 집합, AlphaNumeric입니다.</summary>
[Property("Chapter", "C05")]
public class TextGeneratorExamples
{
    // <snippet id="C05-chars-strings">
    [Test, Property("Objective", "C05-O3")]
    public void Char_and_string_generators()
    {
        Gen.Char.Sample(c => c is >= ' ' and <= '~');             // 기본: 출력 가능한 ASCII
        Gen.Char['a', 'f'].Sample(c => c is >= 'a' and <= 'f');   // 문자 범위
        Gen.Char["xyz"].Sample("xyz".Contains);           // 문자 집합
        Gen.Char.AlphaNumeric.Sample(char.IsAsciiLetterOrDigit);

        Gen.String.Sample(s => s.All(c => c is >= ' ' and <= '~'));
        Gen.String[2, 5].Sample(s => s.Length is >= 2 and <= 5);  // 길이 범위
        Gen.String["01"].Sample(s => s.All(c => c is '0' or '1')); // 문자 집합으로 만든 문자열
        Gen.String[Gen.Char['A', 'Z']].Sample(s => s.All(char.IsAsciiLetterUpper));
        Gen.String.AlphaNumeric.Sample(s => s.All(char.IsAsciiLetterOrDigit));
    }
    // </snippet>
}
