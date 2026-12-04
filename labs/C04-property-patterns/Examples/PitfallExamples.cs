using CsCheck;
using CsCheckBook.C04.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C04.Examples;

/// <summary>동어반복 속성, 공유된 맹점, 오라클 검증입니다.</summary>
[Property("Chapter", "C04")]
public class PitfallExamples
{
    static readonly Func<int[], int[]> Descending = SortingMutants.All.Single(m => m.Name.StartsWith("비교", StringComparison.Ordinal)).Sort;

    internal static bool IsSorted(int[] a) => a.Zip(a.Skip(1)).All(p => p.First <= p.Second);
    internal static bool IsPermutationOf(int[] result, int[] input) => result.Order().SequenceEqual(input.Order());

    // <snippet id="C04-tautology">
    [Test, Property("Objective", "C04-O4"), Property("Practice", "BP-001")]
    public async Task Tautological_property_shares_the_bug_independent_rule_does_not()
    {
        // 동어반복: 기대값을 같은 알고리즘(같은 버그)으로 계산하면 버그 구현도 통과합니다.
        Gen.Int.Array.Sample(a => Descending(a).SequenceEqual(Descending(a)));

        // 독립 규칙: "결과는 정렬되어 있다"는 구현과 무관하게 정할 수 있고, 버그를 잡습니다.
        var e = ShouldFail.With(() => Gen.Int.Array.Sample(a => IsSorted(Descending(a))));
        await Assert.That(e.Message).IsNotEmpty();
    }
    // </snippet>

    // <snippet id="C04-shared-blind-spot">
    [Test, Property("Objective", "C04-O4")]
    public async Task Sortedness_alone_misses_mutants_that_lose_elements()
    {
        // "정렬되어 있다"만 보면 원소를 모두 버리는 뮤턴트(빈 배열 반환)가 살아남습니다. 빈 배열은 언제나 정렬되어 있습니다.
        var sortedOnly = MutantAssert.Survivors<Func<int[], int[]>>(
            sort => Gen.Int.Array.Sample(a => IsSorted(sort(a))), SortingMutants.All);
        await Assert.That(sortedOnly).IsEquivalentTo(["빈 배열 반환"]);

        // "같은 원소의 재배열이다"를 더하면 모두 잡힙니다.
        MutantAssert.KillsAll<Func<int[], int[]>>(
            sort => Gen.Int.Array.Sample(a => { var r = sort(a); return IsSorted(r) && IsPermutationOf(r, a); }),
            Sorting.InsertionSort, SortingMutants.All);
    }
    // </snippet>

    [Test, Property("Objective", "C04-O4")]
    public void The_oracle_itself_is_checked()
    {
        // 오라클도 코드입니다. 오라클(LINQ Order)이 독립 규칙(정렬, 재배열)을 만족하는지 먼저 확인합니다.
        Gen.Int.Array.Sample(a =>
        {
            var oracle = a.Order().ToArray();
            return IsSorted(oracle) && oracle.Length == a.Length && a.All(x => oracle.Count(y => y == x) == a.Count(y => y == x));
        });
    }
}
