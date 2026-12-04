namespace CsCheckBook.C15.Sut;

/// <summary>주문 할인(원 단위)을 주문 라인 금액에 비례해 나눕니다. 나머지는 최대 잉여 방식(Hamilton)으로 1원씩 줍니다.</summary>
public static class DiscountAllocator
{
    public static long[] Allocate(long discount, long[] lines) => Core(discount, lines, tieByAmount: true);

    internal static long[] Core(long discount, long[] lines, bool tieByAmount)
    {
        var total = lines.Sum();
        if (total == 0) return new long[lines.Length];
        var shares = lines.Select(l => discount * l / total).ToArray();
        var left = discount - shares.Sum();
        // 잉여(나머지)가 큰 라인부터 1원씩 줍니다. 잉여가 같으면 금액이 큰 라인이 먼저입니다(순서와 무관한 기준).
        var order = Enumerable.Range(0, lines.Length)
            .OrderByDescending(i => discount * lines[i] % total)
            .ThenByDescending(i => tieByAmount ? lines[i] : -i);
        foreach (var i in order.Take((int)left)) shares[i]++;
        return shares;
    }

    /// <summary>D'Hondt(제퍼슨) 방식: 1원마다 금액 ÷ (받은 몫 + 1)이 가장 큰 라인에 줍니다. 할인이 늘면 어느 라인의 몫도 줄지 않습니다.</summary>
    public static long[] AllocateDHondt(long discount, long[] lines)
    {
        var shares = new long[lines.Length];
        if (lines.Length == 0 || lines.Sum() == 0) return shares;
        for (var unit = 0L; unit < discount; unit++)
        {
            var best = 0;
            for (var i = 1; i < lines.Length; i++)
                if (lines[i] * (shares[best] + 1) > lines[best] * (shares[i] + 1)) best = i; // lines[i]/(s_i+1) > lines[best]/(s_best+1)
            shares[best]++;
        }
        return shares;
    }
}

/// <summary>잉여가 같을 때 라인 위치(앞쪽)를 먼저 챙깁니다. 같은 주문도 라인 순서에 따라 배분이 달라집니다.</summary>
public static class DiscountAllocatorBug1
{
    public static long[] Allocate(long discount, long[] lines) => DiscountAllocator.Core(discount, lines, tieByAmount: false);
}
