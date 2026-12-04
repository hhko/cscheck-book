using CsCheck;
using CsCheckBook.C08.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C08.Examples;

[Property("Chapter", "C08")]
public class SelectManyExamples
{
    // <snippet id="C08-selectmany">
    [Test, Property("Objective", "C08-O1")]
    public void SelectMany_picks_the_next_generator_from_the_previous_value()
    {
        // 길이 n을 먼저 만들고, 그 n으로 배열 생성기를 고릅니다.
        Gen.Int[0, 5].SelectMany(n => Gen.Int.Array[n].Select(a => (n, a))).Sample(t => t.a.Length == t.n);

        // 구간: 시작점에 맞춰 끝점의 범위가 정해집니다.
        IntervalRules.Interval.Sample(i => i.Start <= i.End && i.End - i.Start <= 8);
    }
    // </snippet>

    static IGen<int> UpTo(int n) => Gen.Int[0, n];

    [Test, Property("Objective", "C08-O1")]
    public async Task SelectMany_selector_may_return_IGen()
    {
        // 5.0부터 선택자가 Gen<R> 대신 IGen<R>을 돌려줘도 됩니다. 생성기를 인터페이스로 넘기는 코드와 섞기 쉽습니다.
        Gen.Int[0, 100].SelectMany(UpTo).Sample(i => i is >= 0 and <= 100);

        // IGen<T>.Generate는 PCG 난수원에서 값 하나와 그 크기(Size)를 만듭니다. 엔진이 부르는 저수준 진입점입니다.
        IGen<int> digit = Gen.Int[0, 9];
        var value = digit.Generate(PCG.ThreadPCG, null, out _);
        await Assert.That(value).IsBetween(0, 9);
    }

    [Test, Property("Objective", "C08-O1")]
    public async Task Merge_rules_find_the_touching_interval_bug()
    {
        IntervalRules.Intervals.Sample(xs => IntervalRules.Holds(IntervalMerge.Merge, xs));
        var e = ShouldFail.With(() => IntervalRules.Intervals.Sample(xs => IntervalRules.Holds(IntervalMergeBug1.Merge, xs)));
        await Assert.That(e.Message).IsNotEmpty();
    }
}
