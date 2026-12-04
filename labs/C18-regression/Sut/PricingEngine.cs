namespace CsCheckBook.C18.Sut;

/// <summary>견적 한 줄: 수량, 단가, 할인율, 세율.</summary>
public sealed record Quote(int Quantity, decimal UnitPrice, decimal DiscountRate, decimal TaxRate);

/// <summary>가격 계산 엔진입니다. 할인 뒤 센트로 반올림하고, 세금을 더한 뒤 다시 센트로 반올림합니다.</summary>
public static class PricingEngine
{
    public static decimal Price(Quote q)
    {
        var gross = q.Quantity * q.UnitPrice;
        var discounted = Math.Round(gross * (1 - q.DiscountRate), 2, MidpointRounding.AwayFromZero);
        return Math.Round(discounted * (1 + q.TaxRate), 2, MidpointRounding.AwayFromZero);
    }
}

/// <summary>리팩터링판: 단계를 메서드로 나눴지만 계산 순서와 반올림은 그대로입니다.</summary>
public static class PricingEngineRefactored
{
    public static decimal Price(Quote q) => ToCents(ApplyTax(ToCents(ApplyDiscount(Gross(q), q.DiscountRate)), q.TaxRate));

    static decimal Gross(Quote q) => q.Quantity * q.UnitPrice;
    static decimal ApplyDiscount(decimal amount, decimal rate) => amount * (1 - rate);
    static decimal ApplyTax(decimal amount, decimal rate) => amount * (1 + rate);
    static decimal ToCents(decimal amount) => decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
}

/// <summary>리팩터링 중 "반올림은 마지막에 한 번이면 된다"고 바꿔, 할인 뒤 반올림이 사라졌습니다.</summary>
public static class PricingEngineBug1
{
    public static decimal Price(Quote q) =>
        Math.Round(q.Quantity * q.UnitPrice * (1 - q.DiscountRate) * (1 + q.TaxRate), 2, MidpointRounding.AwayFromZero);
}
