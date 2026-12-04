using CsCheck;

namespace CsCheckBook.C06.Examples;

/// <summary>유일 원소 배열(ArrayUnique)과 그 한계입니다.</summary>
[Property("Chapter", "C06")]
public class UniqueCollectionExamples
{
    // <snippet id="C06-array-unique">
    [Test, Property("Objective", "C06-O3")]
    public void ArrayUnique_has_no_duplicates()
    {
        Gen.Int[0, 1_000].ArrayUnique.Sample(a => a.Length == a.Distinct().Count());
        Gen.Int[0, 1_000].ArrayUnique[5].Sample(a => a.Length == 5 && a.Distinct().Count() == 5);
        Gen.Int[0, 1_000].ArrayUnique[1, 3].Sample(a => a.Length is >= 1 and <= 3);
        Gen.Int[0, 1_000].ArrayUnique.Nonempty.Sample(a => a.Length > 0);
    }
    // </snippet>

    // <snippet id="C06-array-unique-limit">
    [Test, Property("Objective", "C06-O3")]
    public async Task ArrayUnique_fails_when_there_are_not_enough_distinct_values()
    {
        // 원소 생성기가 낼 수 있는 값보다 많이 요구하면 생성기가 실패합니다. bool은 두 값뿐입니다.
        var e = Assert.Throws<CsCheckException>(() => Gen.Bool.ArrayUnique[3].Sample(_ => true));
        await Assert.That(e).IsNotNull();

        // 대안: 범위를 먼저 섞어 앞에서 필요한 만큼 자르면 항상 유일합니다.
        Gen.Int[0, 9].Array[10].Select(keys => Enumerable.Range(0, 10).Zip(keys).OrderBy(p => p.Second).Select(p => p.First).Take(3).ToArray())
            .Sample(a => a.Length == 3 && a.Distinct().Count() == 3);
    }
    // </snippet>
}
