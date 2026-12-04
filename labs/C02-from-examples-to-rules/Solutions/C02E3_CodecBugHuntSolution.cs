using CsCheck;
using CsCheckBook.C02.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C02.Solutions;

public class C02E3_CodecBugHuntSolution
{
    [Test, Property("Exercise", "C02-E3"), Property("Objective", "C02-O3"), Property("Objective", "C02-O4")]
    public async Task Round_trip_finds_the_codec_bug()
    {
        var e = ShouldFail.With(() =>
            Gen.String[Gen.Char["xy\\\n"], 0, 20]
                .Sample(s => StringCodecBug1.Decode(StringCodecBug1.Encode(s)) == s, iter: 1_000));

        // 축소한 최소 반례는 백슬래시 한 글자입니다. 이스케이프 문자 자체를 이스케이프하지 않아 디코딩이 깨집니다.
        // 실패 메시지의 마지막 줄이 축소한 반례입니다.
        var counterexample = e.Message.TrimEnd().Split('\n')[^1].TrimEnd('\r');
        await Assert.That(counterexample).IsEqualTo("\\");
        await Assert.That(() => StringCodecBug1.Decode(StringCodecBug1.Encode("\\"))).Throws<FormatException>();
    }
}
