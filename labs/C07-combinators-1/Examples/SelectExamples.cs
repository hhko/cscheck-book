using CsCheck;
using CsCheckBook.C07.Sut;

namespace CsCheckBook.C07.Examples;

[Property("Chapter", "C07")]
public class SelectExamples
{
    // <snippet id="C07-select">
    [Test, Property("Objective", "C07-O1")]
    public void Select_transforms_and_combines_generators()
    {
        // 값 하나를 변환합니다: 0~9를 짝수 0~18로.
        Gen.Int[0, 9].Select(i => i * 2).Sample(i => i % 2 == 0 && i <= 18);

        // 생성기 두 개를 조합해 정렬된 쌍을 만듭니다. 조건(a <= b)을 생성 단계에서 만족시킵니다.
        var weights = Gen.Int[0, 10_000];
        Gen.Select(weights, weights, (x, y) => (Light: Math.Min(x, y), Heavy: Math.Max(x, y)))
            .Select(Gen.Int[0, 100_000])
            .Sample((w, amount) => ShippingFee.Of(w.Light, amount) <= ShippingFee.Of(w.Heavy, amount));
    }
    // </snippet>

    [Test, Property("Objective", "C07-O1")]
    public void Select_combines_up_to_sixteen_generators()
    {
        var d = Gen.Int[0, 9];
        Gen.Select(d, d, d, d, d, d, d, d, d, d, d, d, d, d, d, d,
                (a, b, c, e, f, g, h, i, j, k, l, m, n, o, p, q) => a + b + c + e + f + g + h + i + j + k + l + m + n + o + p + q)
            .Sample(sum => sum is >= 0 and <= 16 * 9);
    }
}
