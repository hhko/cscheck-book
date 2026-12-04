using CsCheck;
using CsCheckBook.C15.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C15.Solutions;

public class C15Solutions
{
    /// <summary>할인과 라인 목록을 담은 상태입니다.</summary>
    sealed class Order(long discount)
    {
        public long Discount => discount;
        public List<long> Lines { get; } = [];
        public (long, long)[] Pairs(Func<long, long[], long[]> allocate)
        {
            long[] lines = [.. Lines];
            return [.. lines.Zip(allocate(discount, lines)).Order()];
        }
        public override string ToString() => $"할인 {discount}, 라인 {Check.Print(Lines)}";
    }

    static readonly Gen<Order> Orders = Gen.Select(Gen.Long[0, 100], Gen.Long[1, 100].Array[0, 3], (d, lines) =>
    {
        var o = new Order(d);
        o.Lines.AddRange(lines);
        return o;
    });

    static readonly GenMetamorphic<Order> Swap = Gen.Select(Gen.Long[1, 100], Gen.Long[1, 100]).Metamorphic<Order>(
        t => $"Add {t.Item1}, {t.Item2}",
        (o, t) => { o.Lines.Add(t.Item1); o.Lines.Add(t.Item2); },
        (o, t) => { o.Lines.Add(t.Item2); o.Lines.Add(t.Item1); });

    [Test, Property("Exercise", "C15-E1"), Property("Objective", "C15-O1"), Property("Objective", "C15-O2")]
    public void Order_independent_allocation()
    {
        Orders.SampleMetamorphic(Swap, equal: (a, b) => Check.Equal(a.Pairs(DiscountAllocator.Allocate), b.Pairs(DiscountAllocator.Allocate)));
    }

    [Test, Property("Exercise", "C15-E2"), Property("Objective", "C15-O3")]
    public void Median_sign_symmetry()
    {
        Gen.Int[-1_000, 1_000].Array[1, 30].Sample(xs => Statistics.Median([.. xs.Select(x => -x)]) == -Statistics.Median(xs));
    }

    [Test, Property("Exercise", "C15-E3"), Property("Objective", "C15-O2")]
    public async Task Order_bug_counterexample()
    {
        var e = ShouldFail.With(() => Orders.SampleMetamorphic(Swap,
            equal: (a, b) => Check.Equal(a.Pairs(DiscountAllocatorBug1.Allocate), b.Pairs(DiscountAllocatorBug1.Allocate)), iter: 10_000));

        // 반례: 잉여가 같은데 금액이 다른 두 라인. 예: 할인 2, 라인 1과 3(둘 다 잉여 2). 버그는 앞 라인에 1원을 줍니다.
        await Assert.That(e.Message).Contains("Final State 1: ");
        await Assert.That(e.Message).Contains("Operations: Add");
    }
}
