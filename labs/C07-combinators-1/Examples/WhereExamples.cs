using CsCheck;

namespace CsCheckBook.C07.Examples;

[Property("Chapter", "C07")]
public class WhereExamples
{
    // <snippet id="C07-where-vs-select">
    [Test, Property("Objective", "C07-O2"), Property("Practice", "BP-003")]
    public async Task Build_values_with_Select_instead_of_filtering_with_Where()
    {
        // Where: 조건에 맞을 때까지 다시 만듭니다. 조건이 넓으면 쓸 만합니다(짝수는 절반).
        Gen.Int.Where(i => i % 2 == 0).Sample(i => i % 2 == 0);

        // 조건이 좁으면 Check.WhereLimit(기본 100)번 안에 못 찾고 생성기가 실패합니다.
        var narrow = Gen.Int.Where(i => i % 1_000_000 == 7);
        Assert.Throws<CsCheckException>(() => narrow.Sample(i => i % 1_000_000 == 7));

        // Select: 조건을 만족하는 값을 바로 만듭니다. 버리는 값이 없고 실패하지 않습니다.
        var built = Gen.Int[0, 2_000].Select(k => k * 1_000_000 + 7);
        built.Sample(i => i % 1_000_000 == 7);
        await Assert.That(Check.WhereLimit).IsGreaterThanOrEqualTo(1);
    }
    // </snippet>
}
