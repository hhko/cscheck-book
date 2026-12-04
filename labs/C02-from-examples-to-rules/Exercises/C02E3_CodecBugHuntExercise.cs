using CsCheck;
using CsCheckBook.C02.Sut;

namespace CsCheckBook.C02.Exercises;

/// <summary>
/// C02-E3: 같은 왕복 속성을 StringCodecBug1에 적용해 반례를 찾으세요.
/// 실패 메시지의 최소 반례를 읽고, 그 입력을 이름 있는 예제 테스트로 남기세요.
/// </summary>
public class C02E3_CodecBugHuntExercise
{
    [Test, Explicit, Property("Exercise", "C02-E3")]
    public void Round_trip_finds_the_codec_bug()
    {
        _ = StringCodecBug1.Encode("");
        throw new NotImplementedException("과제 C02-E3을 구현하세요.");
    }
}
