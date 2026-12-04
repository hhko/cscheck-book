using CsCheck;
using CsCheckBook.Common;

namespace CsCheckBook.C08.Examples;

[Property("Chapter", "C08")]
public class QuerySyntaxExamples
{
    // <snippet id="C08-query-syntax">
    /// <summary>쿼리 구문: from … from … select는 SelectMany와 Select로 바뀝니다.</summary>
    static readonly Gen<(int N, int[] Items)> Sized =
        from n in Gen.Int[1, 6]
        from items in Gen.Int[0, 100].Array[n]
        select (n, items);
    // </snippet>

    [Test, Property("Objective", "C08-O2")]
    public void Query_syntax_composes_generators()
    {
        Sized.Sample(t => t.Items.Length == t.N);
    }

    // <snippet id="C08-query-shrink">
    [Test, Property("Objective", "C08-O2")]
    public async Task Shrinking_keeps_the_dependency_between_steps()
    {
        // 축소는 앞 단계(n)부터 줄이고, 뒤 단계는 줄어든 n에 맞춰 다시 만듭니다. 그래서 반례도 의존 관계를 지킵니다.
        (int N, int[] Items) counterexample = (0, []);
        ShouldFail.With(() => Sized.Sample(t => t.Items.Sum() <= 150, iter: 10_000,
            print: t => { counterexample = t; return t.N + ": " + Check.Print(t.Items); }));
        await Assert.That(counterexample.Items.Length).IsEqualTo(counterexample.N);
        await Assert.That(counterexample.Items.Sum()).IsGreaterThan(150);
    }
    // </snippet>
}
