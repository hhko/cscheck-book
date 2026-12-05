namespace OrderFlow.Domain;

public sealed record OrderLine(Sku Sku, Money UnitPrice, Quantity Quantity)
{
    public Money Amount => UnitPrice * Quantity.Value;
}

/// <summary>가격 계산 결과입니다. Allocations는 라인 순서대로 각 라인에 배분된 할인입니다.</summary>
public sealed record PriceQuote(Money Subtotal, Money Discount, Money[] Allocations, Money Tax, Money Total);

/// <summary>BR-010~BR-015: 소계, 할인, 배분, 세금, 합계입니다.</summary>
public static class Pricing
{
    /// <summary>BR-010: 소계는 단가 × 수량의 합입니다.</summary>
    public static Money Subtotal(IReadOnlyList<OrderLine> lines)
    {
        if (lines.Count == 0) throw new DomainException("lines", "주문 라인이 없습니다");
        var total = Money.Zero(lines[0].UnitPrice.Currency);
        foreach (var line in lines) total += line.Amount;
        return total;
    }

    /// <summary>
    /// BR-012, BR-013: 할인을 라인 금액에 비례해 센트 단위로 나눕니다. 먼저 내림으로 나누고, 남은 센트를 나머지가 큰 라인부터 하나씩 줍니다.
    /// 나머지가 같으면 라인 금액이 큰 라인, SKU, 수량 순으로 정해 라인 순서와 무관하게 합니다(모두 같으면 앞 라인).
    /// BR-053: 남은 센트를 받을 라인은 상위 몇 개의 집합이면 되므로 정렬(n log n) 대신 선택(최악에도 선형, <see cref="Selection"/>)으로 고릅니다.
    /// </summary>
    public static Money[] Allocate(Money discount, IReadOnlyList<OrderLine> lines) => Allocate(discount, lines, out _);

    /// <summary>
    /// <see cref="Allocate(Money, IReadOnlyList{OrderLine})"/>와 같고, 남은 센트를 받을 라인을 고르며 라인끼리 비교한 횟수를 함께 돌려줍니다.
    /// 나머지 단계는 라인마다 한 번씩 도는 반복이라, 이 횟수가 BR-053(선형 이하)을 가르는 비용입니다.
    /// </summary>
    public static Money[] Allocate(Money discount, IReadOnlyList<OrderLine> lines, out long comparisons)
    {
        comparisons = 0;
        var currency = discount.Currency;
        var amounts = lines.Select(l => l.Amount.Amount).ToArray();
        var subtotal = amounts.Sum();
        var cents = (long)(discount.Amount * 100);
        if (subtotal == 0m) return [.. lines.Select(_ => Money.Zero(currency))];

        var shares = new long[lines.Count];
        var remainders = new decimal[lines.Count];
        for (var i = 0; i < lines.Count; i++)
        {
            var exact = cents * amounts[i] / subtotal;
            shares[i] = (long)decimal.Floor(exact);
            remainders[i] = exact - shares[i];
        }
        var left = (int)(cents - shares.Sum());
        // 남은 센트가 없으면 SelectFirst가 비교 없이 돌아옵니다. 먼저 받을 라인이 앞에 오는 전순서입니다. 마지막 기준(라인 위치)까지 있어 같은 두 라인이 없습니다.
        long compared = 0;
        int Before(int i, int j)
        {
            compared++;
            var c = remainders[j].CompareTo(remainders[i]);
            if (c == 0) c = amounts[j].CompareTo(amounts[i]);
            if (c == 0) c = string.CompareOrdinal(lines[i].Sku.Code, lines[j].Sku.Code);
            if (c == 0) c = lines[i].Quantity.Value.CompareTo(lines[j].Quantity.Value);
            return c == 0 ? i.CompareTo(j) : c;
        }
        int[] index = [.. Enumerable.Range(0, lines.Count)];
        Selection.SelectFirst(index, left, Before);
        for (var k = 0; k < left; k++) shares[index[k]]++;
        comparisons = compared;
        return [.. shares.Select(c => Money.Of(currency, c / 100m))];
    }

    /// <summary>BR-014: 할인 후 금액에 세율을 곱해 소수 둘째 자리까지 은행가 반올림합니다.</summary>
    public static Money Tax(Money afterDiscount, decimal rate) =>
        Money.Of(afterDiscount.Currency, decimal.Round(afterDiscount.Amount * rate, 2, MidpointRounding.ToEven));

    /// <summary>요청한 할인을 소계 이하로 줄이고(BR-011) 배분, 세금, 합계를 계산합니다(BR-015).</summary>
    public static PriceQuote Quote(IReadOnlyList<OrderLine> lines, Money requestedDiscount, decimal taxRate)
    {
        if (taxRate is < 0m or > 1m) throw new DomainException("taxRate", "세율은 0 이상 1 이하입니다: " + taxRate);
        if (requestedDiscount.Amount < 0m) throw new DomainException("discount", "할인은 0 이상입니다");
        var subtotal = Subtotal(lines);
        var discount = requestedDiscount.Amount > subtotal.Amount ? subtotal : requestedDiscount + Money.Zero(subtotal.Currency);
        var allocations = Allocate(discount, lines);
        var tax = Tax(subtotal - discount, taxRate);
        return new(subtotal, discount, allocations, tax, subtotal - discount + tax);
    }
}
