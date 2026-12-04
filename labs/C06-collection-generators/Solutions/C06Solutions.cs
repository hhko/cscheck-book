using CsCheck;
using CsCheckBook.C06.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C06.Solutions;

public class C06Solutions
{
    [Test, Property("Exercise", "C06-E1"), Property("Objective", "C06-O1")]
    public void Dedupe_keeps_first_occurrences_in_order()
    {
        Gen.Int[0, 9].Array.Sample(items =>
        {
            var result = Dedupe.Apply(items);
            return result.Length == result.Distinct().Count()
                && result.ToHashSet().SetEquals(items)
                && result.SequenceEqual(items.Where((x, i) => Array.IndexOf(items, x) == i));
        });
    }

    [Test, Property("Exercise", "C06-E2"), Property("Objective", "C06-O1"), Property("Objective", "C06-O2")]
    public async Task Ties_break_the_top_k_bug()
    {
        var e = ShouldFail.With(() => Gen.Int[0, 5].Array.Nonempty.Select(Gen.Int[1, 10])
            .Sample((items, k) => TopKBug1.Of(items, k).SequenceEqual(items.OrderDescending().Take(k))));

        // 최소 반례는 같은 값이 두 번 있는 배열과 k = 2입니다(예: ([0, 0], 2)). 버그는 동점을 하나로 합쳐 하나만 돌려줍니다.
        var last = e.Message.TrimEnd().Split('\n')[^1];
        await Assert.That(last).StartsWith("([");
    }

    [Test, Property("Exercise", "C06-E3"), Property("Objective", "C06-O3")]
    public async Task Unique_values_generator_without_ArrayUnique_limits()
    {
        // 0~9에는 서로 다른 값이 10개뿐이라 11개를 요구하면 생성기가 실패합니다.
        Assert.Throws<CsCheckException>(() => Gen.Int[0, 9].ArrayUnique[11].Sample(_ => true));

        // 대안: 0~9를 무작위 키로 정렬해 섞고 앞 k개를 자릅니다. 항상 유일하고 k가 10 이하면 실패하지 않습니다.
        var unique = Gen.Select(Gen.Double.Unit.Array[10], Gen.Int[0, 10],
            (keys, k) => Enumerable.Range(0, 10).OrderBy(i => keys[i]).Take(k).ToArray());
        unique.Sample(a => a.Distinct().Count() == a.Length && a.All(x => x is >= 0 and <= 9));
        await Assert.That(unique.Select(a => a.Length).Array[500].Single().Max()).IsEqualTo(10);
    }
}
