using OrderFlow.Domain;

namespace OrderFlow.Tests.Performance;

/// <summary>
/// 할인 배분의 정렬 구현입니다(D-025 시절). 남은 센트를 받을 라인을 고르려고 모든 라인을 정렬하므로 비교가 n log n번입니다.
/// 지금 구현(선택)과 결과가 같아야 하는 오라클이자, BR-053(선형 이하) 단언이 n log n을 걸러 내는지 보이는 대조군입니다.
/// </summary>
public static class SortedAllocation
{
    public static Money[] Allocate(Money discount, IReadOnlyList<OrderLine> lines, out long comparisons)
    {
        comparisons = 0;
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
        var left = (int)(cents - shares.Sum());
        long compared = 0;
        int[] order = [.. Enumerable.Range(0, lines.Count)];
        Array.Sort(order, (i, j) =>
        {
            compared++;
            var c = remainders[j].CompareTo(remainders[i]);
            if (c == 0) c = amounts[j].CompareTo(amounts[i]);
            if (c == 0) c = string.CompareOrdinal(lines[i].Sku.Code, lines[j].Sku.Code);
            if (c == 0) c = lines[i].Quantity.Value.CompareTo(lines[j].Quantity.Value);
            return c == 0 ? i.CompareTo(j) : c;
        });
        foreach (var i in order.Take(left)) shares[i]++;
        comparisons = compared;
        return [.. shares.Select(c => Money.Of(discount.Currency, c / 100m))];
    }
}
