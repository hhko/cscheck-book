using CsCheck;
using CsCheckBook.C15.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C15.Examples;

[Property("Chapter", "C15")]
public class SampleMetamorphicExamples
{
    static bool Same(Cart a, Cart b, Func<long, long[], long[]> allocate) =>
        Check.Equal(a.Allocation(allocate), b.Allocation(allocate));

    // <snippet id="C15-sample-metamorphic">
    /// <summary>같은 두 라인을 한 상태에는 (x, y), 다른 상태에는 (y, x) 순서로 넣습니다.</summary>
    static readonly GenMetamorphic<Cart> AddTwoLinesInEitherOrder =
        Gen.Select(Gen.Long[1, 100], Gen.Long[1, 100]).Metamorphic<Cart>(
            t => $"Add {t.Item1}, {t.Item2}",
            (c, t) => { c.Lines.Add(t.Item1); c.Lines.Add(t.Item2); },
            (c, t) => { c.Lines.Add(t.Item2); c.Lines.Add(t.Item1); });

    [Test, Property("Objective", "C15-O1")]
    public void Allocation_does_not_depend_on_line_order()
    {
        // SampleMetamorphic은 같은 시드로 초기 상태를 두 번 만들고, 두 연산을 하나씩 적용한 뒤 결과를 비교합니다.
        // 정답(몫이 얼마여야 하는지)을 몰라도 "순서를 바꿔도 같아야 한다"는 관계는 압니다.
        Cart.Gen.SampleMetamorphic(AddTwoLinesInEitherOrder, equal: (a, b) => Same(a, b, DiscountAllocator.Allocate));
    }
    // </snippet>

    [Test, Property("Objective", "C15-O1")]
    public async Task Metamorphic_relation_finds_the_order_bug()
    {
        // GenMetamorphic.Create는 Gen.Metamorphic과 같은 연산을 만듭니다.
        var swap = GenMetamorphic.Create<Cart, (long, long)>(Gen.Select(Gen.Long[1, 100], Gen.Long[1, 100]),
            t => $"Add {t.Item1}, {t.Item2}",
            (c, t) => { c.Lines.Add(t.Item1); c.Lines.Add(t.Item2); },
            (c, t) => { c.Lines.Add(t.Item2); c.Lines.Add(t.Item1); });
        var e = ShouldFail.With(() => Cart.Gen.SampleMetamorphic(swap,
            equal: (a, b) => Same(a, b, DiscountAllocatorBug1.Allocate), iter: 10_000));
        await Assert.That(e.Message).Contains("Operations: Add");
    }
}
