using CsCheck;
using CsCheckBook.C07.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C07.Solutions;

public class C07Solutions
{
    [Test, Property("Exercise", "C07-E1"), Property("Objective", "C07-O1")]
    public void Shipping_fee_is_monotone()
    {
        static Gen<(int Low, int High)> Ordered(Gen<int> gen) => Gen.Select(gen, gen, (x, y) => (Math.Min(x, y), Math.Max(x, y)));
        var grams = Gen.Int[0, 10_000];
        var amounts = Gen.Int[0, 100_000];

        Ordered(grams).Select(amounts).Sample((w, a) => ShippingFee.Of(w.Low, a) <= ShippingFee.Of(w.High, a));
        grams.Select(Ordered(amounts)).Sample((g, a) => ShippingFee.Of(g, a.Low) >= ShippingFee.Of(g, a.High));
    }

    [Test, Property("Exercise", "C07-E2"), Property("Objective", "C07-O3")]
    public async Task Boundary_values_break_the_fee_bug()
    {
        var grams = Gen.OneOf(Gen.Int[0, 10_000], Gen.OneOf(2_000, 5_000));
        var e = ShouldFail.With(() => grams.Select(Gen.Int[0, 49_999]).Sample((g, a) =>
            g > 2_000 || ShippingFeeBug1.Of(g, a) == 3_000, iter: 1_000));

        // 반례: 정확히 2,000g. 경계를 위 구간에 넣어 5,000원이 됩니다.
        await Assert.That(e.Message.TrimEnd().Split('\n')[^1]).StartsWith("(2000,");
    }

    [Test, Property("Exercise", "C07-E3"), Property("Objective", "C07-O2")]
    public async Task Multiples_of_seven_without_Where()
    {
        var filtered = Gen.Int[1, 1000].Where(i => i % 7 == 0);
        var built = Gen.Int[1, 142].Select(k => k * 7);

        built.Sample(i => i % 7 == 0 && i is >= 7 and <= 994);
        var fromWhere = filtered.Array[3_000].Single().ToHashSet();
        var fromSelect = built.Array[3_000].Single().ToHashSet();
        await Assert.That(fromSelect.SetEquals(fromWhere)).IsTrue();
    }
}
