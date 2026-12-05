using OrderFlow.Domain;

namespace OrderFlow.Tests.Performance;

/// <summary>
/// 할인 배분의 이전 구현입니다. 남은 센트마다 모든 라인을 훑어 가장 앞 순위 라인을 고르므로 O(n²)입니다.
/// 결과는 지금 구현(정렬 한 번, O(n log n))과 같아야 하며, Faster가 결과 일치와 속도를 함께 확인합니다.
/// </summary>
public static class LegacyAllocation
{
    public static Money[] Allocate(Money discount, IReadOnlyList<OrderLine> lines)
    {
        var amounts = lines.Select(l => l.Amount.Amount).ToArray();
        var subtotal = amounts.Sum();
        var cents = (long)(discount.Amount * 100);
        if (subtotal == 0m) return [.. lines.Select(_ => Money.Zero(discount.Currency))];

        var shares = new long[lines.Count];
        var remainders = new decimal[lines.Count];
        for (var i = 0; i < lines.Count; i++)
        {
            var exact = cents * amounts[i] / subtotal;
            shares[i] = (long)decimal.Floor(exact);
            remainders[i] = exact - shares[i];
        }

        bool Before(int i, int j) =>
            remainders[i] != remainders[j] ? remainders[i] > remainders[j]
            : amounts[i] != amounts[j] ? amounts[i] > amounts[j]
            : string.CompareOrdinal(lines[i].Sku.Code, lines[j].Sku.Code) is var c && c != 0 ? c < 0
            : lines[i].Quantity.Value < lines[j].Quantity.Value;

        var given = new bool[lines.Count];
        for (var left = cents - shares.Sum(); left > 0; left--)
        {
            var best = -1;
            for (var i = 0; i < lines.Count; i++)
                if (!given[i] && (best < 0 || Before(i, best))) best = i;
            given[best] = true;
            shares[best]++;
        }
        return [.. shares.Select(c => Money.Of(discount.Currency, c / 100m))];
    }
}
