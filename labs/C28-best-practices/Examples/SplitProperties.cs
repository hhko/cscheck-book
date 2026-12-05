using CsCheck;

namespace CsCheckBook.C28.Examples;

/// <summary>Split의 독립 속성과 생성기입니다. 구현을 따라 하지 않고 결과가 가져야 할 성질만 봅니다.</summary>
public static class SplitProperties
{
    // <snippet id="C28-split-gen">
    /// <summary>음수 합계와 나머지가 있는 경우가 고루 나오도록 칸 수를 작게 둡니다.</summary>
    public static readonly Gen<(int Total, int Parts)> Inputs = Gen.Int[-1000, 1000].Select(Gen.Int[1, 12]);
    // </snippet>

    // <snippet id="C28-independent">
    public static bool Holds(Func<int, int, int[]> split, int total, int parts)
    {
        var xs = split(total, parts);
        return xs.Length == parts
            && xs.Sum() == total                                   // 합이 보존된다
            && xs.Max() - xs.Min() <= 1                            // 고르게 나뉜다
            && xs.Zip(xs.Skip(1)).All(p => p.First >= p.Second);   // 앞 칸이 크다
    }
    // </snippet>
}
