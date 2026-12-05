namespace OrderFlow.Domain;

/// <summary>도메인 규칙 위반입니다. API 계층이 400 응답으로 바꿉니다.</summary>
public sealed class DomainException(string name, string message) : Exception(message)
{
    /// <summary>문제가 된 입력 필드 이름입니다(BR-051).</summary>
    public string Field => name;
}

/// <summary>BR-001, BR-002: 통화와 소수 둘째 자리까지의 금액입니다. 1.0과 1.00은 같은 금액입니다.</summary>
public readonly record struct Money
{
    public string Currency { get; }
    public decimal Amount { get; }

    Money(string currency, decimal amount)
    {
        Currency = currency;
        Amount = amount;
    }

    public static Money Of(string currency, decimal amount)
    {
        if (currency is not { Length: 3 } || !currency.All(char.IsAsciiLetterUpper)) throw new DomainException("currency", "통화는 대문자 3글자입니다: " + currency);
        if (decimal.Round(amount, 2) != amount) throw new DomainException("amount", "금액은 소수 둘째 자리까지입니다: " + amount);
        return new(currency, amount);
    }

    public static Money Zero(string currency) => Of(currency, 0m);

    public static Money operator +(Money a, Money b) => Of(Same(a, b), a.Amount + b.Amount);
    public static Money operator -(Money a, Money b) => Of(Same(a, b), a.Amount - b.Amount);
    public static Money operator *(Money a, int n) => Of(a.Currency, a.Amount * n);

    static string Same(Money a, Money b) =>
        a.Currency == b.Currency ? a.Currency : throw new DomainException("currency", $"통화가 다른 금액은 더할 수 없습니다: {a.Currency}, {b.Currency}");

    public override string ToString() => $"{Amount:0.00} {Currency}";
}

/// <summary>BR-003: 수량은 1 이상 999 이하입니다.</summary>
public readonly record struct Quantity
{
    public int Value { get; }

    Quantity(int value) => Value = value;

    public static Quantity Of(int value) =>
        value is >= 1 and <= 999 ? new(value) : throw new DomainException("quantity", "수량은 1 이상 999 이하입니다: " + value);

    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}

/// <summary>BR-004: SKU는 대문자 영문과 숫자 8자리입니다. 대소문자를 구분하지 않고 비교하므로 대문자로 정규화해 둡니다.</summary>
public readonly record struct Sku
{
    public string Code { get; }

    Sku(string code) => Code = code;

    /// <summary>검사를 먼저 하고 대문자로 바꿉니다. 거꾸로 하면 'ı', 'ſ'처럼 대문자로 바꾸면 ASCII가 되는 문자를 받아들입니다.</summary>
    public static Sku Parse(string text) =>
        text.Length == 8 && text.All(char.IsAsciiLetterOrDigit)
            ? new(text.ToUpperInvariant())
            : throw new DomainException("sku", "SKU는 영문과 숫자 8자리입니다: " + text);

    public override string ToString() => Code;
}
