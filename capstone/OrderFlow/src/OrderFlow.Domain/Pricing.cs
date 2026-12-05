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
    /// 나머지가 같으면 라인 금액, SKU 순으로 정해 라인 순서와 무관하게 합니다.
    /// </summary>
    public static Money[] Allocate(Money discount, IReadOnlyList<OrderLine> lines)
    {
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
        var left = cents - shares.Sum();
        var order = Enumerable.Range(0, lines.Count)
            .OrderByDescending(i => remainders[i])
            .ThenByDescending(i => amounts[i])
            .ThenBy(i => lines[i].Sku.Code, StringComparer.Ordinal)
            .ThenBy(i => lines[i].Quantity.Value);
        foreach (var i in order.Take((int)left)) shares[i]++;
        return [.. shares.Select(c => Money.Of(currency, c / 100m))];
    }

    /// <summary>BR-014: 할인 후 금액에 세율을 곱해 소수 둘째 자리에서 은행가 반올림합니다.</summary>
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
