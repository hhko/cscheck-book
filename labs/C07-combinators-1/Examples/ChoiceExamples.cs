using CsCheck;
using CsCheckBook.C07.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C07.Examples;

[Property("Chapter", "C07")]
public class ChoiceExamples
{
    /// <summary>무게: 넓은 범위에 구간 경계값을 섞습니다.</summary>
    internal static readonly Gen<int> Grams = Gen.Frequency(
        (3, Gen.Int[0, 10_000]),
        (1, Gen.OneOf(1_999, 2_000, 2_001, 4_999, 5_000, 5_001)));

    // <snippet id="C07-oneof-frequency">
    [Test, Property("Objective", "C07-O3")]
    public async Task OneOf_and_Frequency_mix_generators_and_constants()
    {
        // OneOf: 같은 확률로 하나를 고릅니다(생성기 또는 상수).
        Gen.OneOf(Gen.Int[0, 9], Gen.Int[100, 109]).Sample(i => i is <= 9 or (>= 100 and <= 109));
        Gen.OneOf("a", "b").Sample(s => s is "a" or "b");

        // Frequency: 가중치 비율로 고릅니다. 3 : 1이면 약 75% : 25%입니다.
        var picks = Gen.Frequency((3, "common"), (1, "rare")).Array[4_000].Single();
        await Assert.That(picks.Count(p => p == "rare") / 4_000.0).IsBetween(0.2, 0.3);
    }
    // </snippet>

    [Test, Property("Objective", "C07-O3")]
    public async Task Boundary_values_find_the_shipping_fee_bug()
    {
        // 규칙: 무료 기준 미만이고 2,000g 이하면 3,000원입니다.
        static bool Rule(Func<int, int, int> fee, int grams, int amount) =>
            amount >= ShippingFee.FreeFrom || grams > 2_000 || fee(grams, amount) == 3_000;
        var cases = Grams.Select(Gen.Int[0, 49_999]);
        // 경계값 2,000은 한 번에 약 1/24 확률로 나옵니다. 100회면 약 1.4% 확률로 놓치므로 1,000회로 늘립니다.
        cases.Sample((g, a) => Rule(ShippingFee.Of, g, a), iter: 1_000);
        var e = ShouldFail.With(() => cases.Sample((g, a) => Rule(ShippingFeeBug1.Of, g, a), iter: 1_000));
        await Assert.That(e.Message.TrimEnd().Split('\n')[^1]).StartsWith("(2000,");
    }
}
