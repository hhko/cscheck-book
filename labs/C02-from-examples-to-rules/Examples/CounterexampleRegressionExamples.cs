using CsCheck;
using CsCheckBook.C02.Sut;

namespace CsCheckBook.C02.Examples;

/// <summary>속성이 찾은 반례를 이름 있는 예제 테스트로 고정합니다. 시드와 달리 CsCheck 버전이 바뀌어도 같은 입력을 검사합니다.</summary>
[Property("Chapter", "C02")]
public class CounterexampleRegressionExamples
{
    // <snippet id="C02-named-counterexample">
    [Test, Property("Objective", "C02-O4"), Property("Practice", "BP-002")]
    public async Task Single_backslash_survives_the_round_trip()
    {
        // 왕복 속성이 StringCodecBug1에서 찾은 최소 반례: 백슬래시 한 글자.
        const string counterexample = "\\";
        await Assert.That(StringCodec.Decode(StringCodec.Encode(counterexample))).IsEqualTo(counterexample);
        await Assert.That(() => StringCodecBug1.Decode(StringCodecBug1.Encode(counterexample))).Throws<FormatException>();
    }
    // </snippet>

    [Test, Property("Objective", "C02-O4")]
    public void Property_and_named_example_run_together()
    {
        // 반례를 예제로 남긴 뒤에도 속성은 그대로 둡니다. 예제는 알려진 입력, 속성은 새 입력을 맡습니다.
        RoundTripExamples.Text.Sample(s => StringCodec.Decode(StringCodec.Encode(s)) == s);
    }
}
