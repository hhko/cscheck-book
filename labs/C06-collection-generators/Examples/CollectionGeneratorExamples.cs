using CsCheck;
using CsCheckBook.C06.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C06.Examples;

/// <summary>배열, 리스트, 집합, 사전, 2차원 배열 생성기입니다.</summary>
[Property("Chapter", "C06")]
public class CollectionGeneratorExamples
{
    // <snippet id="C06-collections">
    [Test, Property("Objective", "C06-O1")]
    public void Collection_generators_and_length_indexers()
    {
        Gen.Int.Array[3].Sample(a => a.Length == 3);                   // 정확한 길이
        Gen.Int.Array[1, 4].Sample(a => a.Length is >= 1 and <= 4);    // 길이 범위
        Gen.Int.Array[Gen.Int[2, 3]].Sample(a => a.Length is 2 or 3);   // 길이 생성기
        Gen.Int.List[0, 5].Sample(l => l.Count <= 5);
        Gen.Int[0, 100].HashSet[3].Sample(s => s.Count == 3);         // 서로 다른 원소 3개
        Gen.Byte.Array2D[2, 3].Sample(m => m.GetLength(0) == 2 && m.GetLength(1) == 3);
        Gen.Int.Dictionary(Gen.Bool)[2].Sample(d => d.Count == 2);     // 키 생성기, 값 생성기
        Gen.Int.SortedDictionary(Gen.Bool)[0, 4].Sample(d => d.Keys.SequenceEqual(d.Keys.Order()));
    }
    // </snippet>

    [Test, Property("Objective", "C06-O1")]
    public void Generated_collections_feed_properties()
    {
        // 컬렉션 생성기로 Dedupe의 규칙을 검사합니다: 중복이 없고, 원래 원소 집합과 같고, 처음 나온 순서를 지킵니다.
        Gen.Int[0, 9].List.Sample(items =>
        {
            var result = Dedupe.Apply(items);
            return result.Length == result.Distinct().Count()
                && result.ToHashSet().SetEquals(items)
                && result.SequenceEqual(items.Where((x, i) => items.IndexOf(x) == i));
        });
        // HashSet의 기본 길이(0~127)는 0~9의 서로 다른 값 10개를 넘을 수 있으니 길이를 0~10으로 정합니다.
        Gen.Int[0, 9].HashSet[0, 10].Sample(set => Dedupe.Apply(set).Length == set.Count);
    }

    [Test, Property("Objective", "C06-O1")]
    public async Task Small_value_range_creates_ties_that_find_the_top_k_bug()
    {
        // 값 범위를 좁히면 같은 값(동점)이 자주 나옵니다. 오라클(정렬 후 앞 k개)과 비교합니다.
        var cases = Gen.Int[0, 5].Array.Select(Gen.Int[0, 10]);
        static bool Rule(Func<int[], int, int[]> topK, int[] items, int k) =>
            topK(items, k).SequenceEqual(items.OrderDescending().Take(k));
        cases.Sample((items, k) => Rule(TopK.Of, items, k));
        var e = ShouldFail.With(() => cases.Sample((items, k) => Rule(TopKBug1.Of, items, k)));
        await Assert.That(e.Message).IsNotEmpty();
    }
}
