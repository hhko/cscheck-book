namespace CsCheckBook.C19.Sut;

/// <summary>통화가 있는 금액 값 객체입니다. 통화(서수 비교) 다음 금액 순으로 정렬합니다.</summary>
public sealed record Money(decimal Amount, string Currency) : IComparable<Money>
{
    public int CompareTo(Money? other)
    {
        if (other is null) return 1;
        var byCurrency = string.CompareOrdinal(Currency, other.Currency);
        return byCurrency != 0 ? byCurrency : Amount.CompareTo(other.Amount);
    }
}

/// <summary>주문 줄입니다. 메모(Note)는 동등성에서 뺍니다.</summary>
public sealed record OrderLine(string Sku, int Quantity, Money UnitPrice, string Note)
{
    public bool Equals(OrderLine? other) => other is not null && Sku == other.Sku && Quantity == other.Quantity && UnitPrice == other.UnitPrice;
    public override int GetHashCode() => HashCode.Combine(Sku, Quantity, UnitPrice);
}

/// <summary>Equals와 GetHashCode에서 수량(Quantity)을 빠뜨렸습니다. 둘이 서로 맞으므로 계약 검사만으로는 드러나지 않습니다.</summary>
public sealed record OrderLineBug1(string Sku, int Quantity, Money UnitPrice, string Note)
{
    public bool Equals(OrderLineBug1? other) => other is not null && Sku == other.Sku && UnitPrice == other.UnitPrice;
    public override int GetHashCode() => HashCode.Combine(Sku, UnitPrice);
}

/// <summary>가변 원장 항목입니다. 이전 항목(Previous)이 자기 자신과 같은 타입이라 세터 오버로드 함정이 생깁니다.</summary>
public sealed class LedgerEntry(Money amount, LedgerEntry? previous)
{
    public Money Amount { get; set; } = amount;
    public LedgerEntry? Previous { get; set; } = previous;

    public override bool Equals(object? obj) => obj is LedgerEntry e && e.Amount == Amount && Equals(e.Previous, Previous);
    public override int GetHashCode() => Amount.GetHashCode();
}
