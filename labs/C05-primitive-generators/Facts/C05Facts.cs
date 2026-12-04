using CsCheck;

namespace CsCheckBook.C05.Facts;

[Property("Chapter", "C05")]
public class C05Facts
{
    [Test, Property("Qa", "C05-F1"), Property("Objective", "C05-O1")]
    public async Task Int_returns_an_extreme_about_once_in_64_draws()
    {
        // 64,000번 뽑으면 극값(최솟값 또는 최댓값)이 약 1,000번 나옵니다. 표준편차는 약 31이라 ±200은 넉넉한 범위입니다.
        var values = Gen.Int.Array[64_000].Single();
        var extremes = values.Count(v => v is int.MinValue or int.MaxValue);
        await Assert.That(extremes).IsBetween(800, 1_200);
    }

    [Test, Property("Qa", "C05-F2"), Property("Objective", "C05-O5")]
    public async Task Gen_Single_and_the_Single_extension_are_different_things()
    {
        // Gen.Single: float 생성기(GenFloat). Gen.Float와 같은 형식입니다.
        await Assert.That(Gen.Single.GetType()).IsEqualTo(Gen.Float.GetType());

        // gen.Single(): 생성기에서 값 하나를 뽑는 확장 메서드. 반환 형식은 생성기의 값 형식입니다.
        string drawn = Gen.String.AlphaNumeric.Single();
        await Assert.That(drawn.All(char.IsAsciiLetterOrDigit)).IsTrue();
    }
}
