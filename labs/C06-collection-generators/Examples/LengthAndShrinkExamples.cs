using CsCheck;
using CsCheckBook.Common;

namespace CsCheckBook.C06.Examples;

/// <summary>Nonempty, 기본 길이, 길이 우선 축소입니다.</summary>
[Property("Chapter", "C06")]
public class LengthAndShrinkExamples
{
    // <snippet id="C06-nonempty">
    [Test, Property("Objective", "C06-O2")]
    public void Nonempty_never_produces_an_empty_collection()
    {
        Gen.Int.Array.Nonempty.Sample(a => a.Length > 0);
        Gen.Int.List.Nonempty.Sample(l => l.Count > 0);
        Gen.Int.HashSet.Nonempty.Sample(s => s.Count > 0);
        Gen.Int.Array2D.Nonempty.Sample(m => m.Length > 0);
        Gen.Int.Dictionary(Gen.Int).Nonempty.Sample(d => d.Count > 0);
        Gen.Int.SortedDictionary(Gen.Int).Nonempty.Sample(d => d.Count > 0);
    }
    // </snippet>

    [Test, Property("Objective", "C06-O2")]
    public async Task Default_length_is_zero_to_127()
    {
        var lengths = Gen.Int.Array.Select(a => a.Length).Array[2_000].Single();
        await Assert.That(lengths.Min()).IsEqualTo(0);
        await Assert.That(lengths.Max()).IsLessThanOrEqualTo(127);
        await Assert.That(lengths.Max()).IsGreaterThan(100);
    }

    // <snippet id="C06-length-first-shrink">
    [Test, Property("Objective", "C06-O2")]
    public async Task Shrinking_reduces_the_length_first()
    {
        // "1000보다 큰 원소가 없다"는 규칙은 틀렸습니다. 축소는 길이를 먼저 줄여 짧은 반례를 남깁니다.
        // 축소도 무작위 탐색이라 반복이 적으면 덜 줄어듭니다. 반복을 넉넉히 줍니다.
        var e = ShouldFail.With(() => Gen.Int.Array.Sample(a => a.All(x => x <= 1000), iter: 100_000));
        var last = e.Message.TrimEnd().Split('\n')[^1];
        await Assert.That(last).StartsWith("[");
        await Assert.That(last.Count(c => c == ',')).IsLessThanOrEqualTo(1);
    }
    // </snippet>
}
