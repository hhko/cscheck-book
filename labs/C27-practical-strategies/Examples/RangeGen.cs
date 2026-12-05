using CsCheck;

namespace CsCheckBook.C27.Examples;

/// <summary>구간 (a, b) 생성기입니다. 빈 구간, 한 칸 구간, 긴 구간이 고루 나오도록 차이 d를 두 생성기 중 하나에서 고릅니다.</summary>
public static class RangeGen
{
    // <snippet id="C27-range-gen">
    public static readonly Gen<(int A, int B)> Ranges =
        Gen.Int[-100_000, 100_000].Select(Gen.OneOf(Gen.Int[-3, 3], Gen.Int[0, 300_000]), (a, d) => (a, a + d));
    // </snippet>
}
