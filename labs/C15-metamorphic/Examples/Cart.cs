using CsCheck;

namespace CsCheckBook.C15.Examples;

/// <summary>메타모픽 테스트의 상태: 할인과 라인 목록. 두 실행이 서로 다른 순서로 라인을 넣습니다.</summary>
public sealed class Cart(long discount)
{
    public long Discount => discount;
    public List<long> Lines { get; } = [];

    /// <summary>(라인 금액, 몫) 쌍을 금액, 몫 순으로 정렬해 돌려줍니다. 라인 순서와 무관하게 비교하기 위해서입니다.</summary>
    public (long Line, long Share)[] Allocation(Func<long, long[], long[]> allocate)
    {
        long[] lines = [.. Lines];
        return [.. lines.Zip(allocate(discount, lines)).Order()];
    }

    public override string ToString() => $"할인 {discount}, 라인 {Check.Print(Lines)}";

    public static readonly Gen<Cart> Gen =
        CsCheck.Gen.Select(CsCheck.Gen.Long[0, 100], CsCheck.Gen.Long[1, 100].Array[0, 4], (d, lines) =>
        {
            var cart = new Cart(d);
            cart.Lines.AddRange(lines);
            return cart;
        });
}
