using CsCheck;
using CsCheckBook.C02.Sut;

namespace CsCheckBook.C02.Exercises;

/// <summary>
/// C02-E2: StringCodec의 왕복 속성 Decode(Encode(s)) == s를 쓰세요.
/// 힌트: Gen.String 기본값은 줄바꿈과 백슬래시를 거의 만들지 않습니다. Gen.String[Gen.Char["..."], 최소, 최대]로 글자 집합을 정하세요.
/// </summary>
public class C02E2_CodecRoundTripExercise
{
    [Test, Explicit, Property("Exercise", "C02-E2")]
    public void Decode_after_encode_returns_the_original()
    {
        _ = StringCodec.Encode("");
        throw new NotImplementedException("과제 C02-E2를 구현하세요.");
    }
}
