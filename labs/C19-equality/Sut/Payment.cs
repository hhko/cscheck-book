namespace CsCheckBook.C19.Sut;

/// <summary>결제 수단: 같은 개념의 변형이라 closed 계층으로 둡니다.</summary>
public closed record class Payment;

/// <summary>카드 결제. 승인 코드(AuthCode)는 동등성에서 뺍니다.</summary>
public sealed record Card(string Last4, Money Amount, string AuthCode) : Payment
{
    public bool Equals(Card? other) => other is not null && Last4 == other.Last4 && Amount == other.Amount;
    public override int GetHashCode() => HashCode.Combine(Last4, Amount);
}

public sealed record Cash(Money Amount) : Payment;

/// <summary>결제가 들어 있는 주문: 합 타입(Payment)을 필드로 가집니다.</summary>
public sealed record Order(string Id, Payment Payment);

/// <summary>할인권: 코드와 할인율.</summary>
public sealed record Voucher(string Code, decimal Rate);

/// <summary>할인: 정액(Money) 또는 할인권(Voucher). 서로 관계없는 기존 타입을 묶으므로 union입니다.</summary>
public union Discount(Money, Voucher);
