using CsCheck;

namespace CsCheckBook.C07.Examples;

[Property("Chapter", "C07")]
public class ConstNullExamples
{
    // <snippet id="C07-const-null">
    [Test, Property("Objective", "C07-O4")]
    public async Task Const_Null_and_Nullable()
    {
        // Const: 항상 같은 값. Func를 넘기면 매번 새로 만듭니다(가변 객체에 씁니다).
        Gen.Const(42).Sample(i => i == 42);
        Gen.Const<List<int>>(() => []).Sample(l => l.Count == 0);

        // Null(참조 형식)과 Nullable(값 형식): 기본 20% 확률로 null을 섞습니다.
        var names = Gen.String.AlphaNumeric.Null().Array[2_000].Single();
        await Assert.That(names.Count(n => n is null) / 2_000.0).IsBetween(0.15, 0.25);

        var ages = Gen.Int[0, 120].Nullable(nullFraction: 0.5).Array[2_000].Single();
        await Assert.That(ages.Count(a => a is null) / 2_000.0).IsBetween(0.45, 0.55);
        await Assert.That(ages.Where(a => a.HasValue).All(a => a is >= 0 and <= 120)).IsTrue();
    }
    // </snippet>
}
