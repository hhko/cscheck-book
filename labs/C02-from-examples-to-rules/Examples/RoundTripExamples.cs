using CsCheck;
using CsCheckBook.C02.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C02.Examples;

[Property("Chapter", "C02")]
public class RoundTripExamples
{
    /// <summary>이스케이프 대상(백슬래시, 줄바꿈)이 자주 나오도록 글자 집합을 좁힌 문자열 생성기입니다.</summary>
    internal static readonly Gen<string> Text = Gen.String[Gen.Char["ab\\\n"], 0, 12];

    // <snippet id="C02-round-trip">
    [Test, Property("Objective", "C02-O3")]
    public void Decode_after_encode_returns_the_original()
    {
        Text.Sample(s => StringCodec.Decode(StringCodec.Encode(s)) == s);
    }
    // </snippet>

    [Test, Property("Objective", "C02-O3")]
    public void Encoded_text_has_no_newline()
    {
        // 기본 문자 생성기 Gen.String은 출력 가능한 ASCII만 내므로 줄바꿈은 위 Text로 넣습니다.
        Gen.String.Sample(s => StringCodec.Decode(StringCodec.Encode(s)) == s);
        Text.Sample(s => !StringCodec.Encode(s).Contains('\n'));
    }

    [Test, Property("Objective", "C02-O3")]
    public async Task Round_trip_finds_the_unescaped_backslash()
    {
        var e = ShouldFail.With(() => Text.Sample(s => StringCodecBug1.Decode(StringCodecBug1.Encode(s)) == s));
        await Assert.That(e.Message).IsNotEmpty();
    }
}
