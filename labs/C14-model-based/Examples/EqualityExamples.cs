using System.Collections.Concurrent;
using CsCheck;

namespace CsCheckBook.C14.Examples;

[Property("Chapter", "C14")]
public class EqualityExamples
{
    // <snippet id="C14-equal">
    [Test, Property("Objective", "C14-O2")]
    public async Task Equal_follows_the_collection_kind()
    {
        // Check.Equal은 컬렉션 종류에 맞게 비교합니다. 배열, List는 순서까지, 집합은 원소만, 백(ConcurrentBag)은 중복 개수까지 봅니다.
        int[] a = [1, 2, 3], b = [3, 2, 1];
        await Assert.That(Check.Equal(a, b)).IsFalse();
        await Assert.That(Check.Equal<HashSet<int>>([1, 2, 3], [3, 2, 1])).IsTrue();
        await Assert.That(Check.Equal<ConcurrentBag<int>>([with([1, 1, 2])], [with([2, 1, 1])])).IsTrue();
        await Assert.That(Check.Equal<ConcurrentBag<int>>([with([1, 1, 2])], [with([1, 2, 2])])).IsFalse();

        // EqualUnordered는 어떤 시퀀스든 순서를 무시하고 비교합니다. 캐시의 키처럼 순서가 정해지지 않은 결과에 씁니다.
        await Assert.That(Check.EqualUnordered(a, b)).IsTrue();
        await Assert.That(Check.EqualUnordered(new[] { 1, 1, 2 }, new[] { 1, 2, 2 })).IsFalse();
    }
    // </snippet>

    [Test, Property("Objective", "C14-O2")]
    public void Equal_is_the_default_model_comparison()
    {
        // equal:을 생략하면 Check.Equal(실제, 모델)로 비교합니다. 실제와 모델이 같은 타입일 때 편합니다.
        Gen.Const(() => ((List<int>)[], (List<int>)[]))
            .SampleModelBased(Gen.Int[0, 9].Operation<List<int>, List<int>>((a, x) => a.Add(x), (m, x) => m.Add(x)));
    }
}
