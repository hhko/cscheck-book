using CsCheck;
using CsCheckBook.Common;

namespace CsCheckBook.C10.Examples;

[Property("Chapter", "C10")]
public class PreviewExamples
{
    // <snippet id="C10-preview">
    [Test, Property("Objective", "C10-O3")]
    public async Task Single_previews_generated_values()
    {
        // gen.Single()은 값 하나를 만들어 돌려줍니다. 생성기를 짜는 중에 결과 모양을 미리 볼 때 씁니다.
        var preview = Gen.Int[0, 9].Array[3, 5].Single();
        Out.WriteLine(Check.Print(preview));
        await Assert.That(preview.Length).IsBetween(3, 5);

        // Gen.Single은 float 생성기입니다. 이름이 같은 Single() 확장 메서드와 헷갈리지 않게 합니다(C05-F2).
        var ratio = Gen.Single[0f, 1f].Single();
        await Assert.That(ratio).IsBetween(0f, 1f);

        // 조건을 주면 조건을 만족하는 값을 찾아 그 시드를 예외 메시지로 알려 줍니다(값을 돌려주지 않습니다).
        // 시드를 받아 Single(조건, 시드)로 부르면 그 값을 다시 만들고, 조건이 아직 맞는지 확인합니다.
        var found = Assert.Throws<CsCheckException>(() => Gen.Int[0, 100].Single(i => i > 90));
        var seed = found.Message.Split('"')[1];
        var replayed = Gen.Int[0, 100].Single(i => i > 90, seed);
        await Assert.That(replayed).IsGreaterThan(90);
    }
    // </snippet>
}
