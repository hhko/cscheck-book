using CsCheck;
using CsCheckBook.C15.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C15.Examples;

[Property("Chapter", "C15")]
public class SampleRelationExamples
{
    static readonly Gen<(long Discount, long[] Lines)> Orders = Gen.Select(Gen.Long[0, 100], Gen.Long[1, 20].Array[1, 5]);

    static bool NoAlabamaParadox(long discount, long[] lines, Func<long, long[], long[]> allocate)
    {
        var before = allocate(discount, lines);
        var after = allocate(discount + 1, lines);
        return before.Zip(after).All(p => p.First <= p.Second);
    }

    // <snippet id="C15-alabama">
    [Test, Property("Objective", "C15-O3")]
    public async Task Largest_remainder_shows_the_alabama_paradox()
    {
        // 단조성 관계: 할인이 1원 늘면 어느 라인의 몫도 줄면 안 됩니다. 메타모픽 관계는 Sample로 두 번 호출해 직접 쓸 수 있습니다.
        // 최대 잉여 방식은 이 관계를 어깁니다(Alabama paradox). 예: 라인 [6, 6, 2], 할인 10 → [4, 4, 2], 11 → [5, 5, 1].
        long[] lines = [6, 6, 2];
        await Assert.That(DiscountAllocator.Allocate(10, lines)).IsEquivalentTo([4L, 4, 2]);
        await Assert.That(DiscountAllocator.Allocate(11, lines)).IsEquivalentTo([5L, 5, 1]);

        var e = ShouldFail.With(() => Orders.Sample((d, l) => NoAlabamaParadox(d, l, DiscountAllocator.Allocate), iter: 100_000));
        await Assert.That(e.Message).IsNotEmpty();

        // 제수 방식(D'Hondt)은 구조상 단조라 관계를 지킵니다. upstream Allocator가 Balinski-Young 방식을 쓰는 이유입니다.
        Orders.Sample((d, l) => NoAlabamaParadox(d, l, DiscountAllocator.AllocateDHondt));
    }
    // </snippet>

    [Test, Property("Objective", "C15-O3")]
    public void Allocation_keeps_the_total()
    {
        // 관계와 함께 기본 불변식도 둡니다: 몫의 합은 할인과 같습니다.
        Orders.Sample((d, l) => DiscountAllocator.Allocate(d, l).Sum() == d && DiscountAllocator.AllocateDHondt(d, l).Sum() == d);
    }
}
