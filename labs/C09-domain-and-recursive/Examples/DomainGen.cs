using CsCheck;

namespace CsCheckBook.C09.Examples;

public enum Currency { KRW, USD, EUR }

public sealed record Instrument(string Ticker, Currency Currency);

public sealed record Position(Instrument Instrument, int Quantity, decimal Price)
{
    public decimal Value => Quantity * Price;
}

public sealed record Portfolio(Position[] Positions)
{
    public decimal TotalValue => Positions.Sum(p => p.Value);
}

// <snippet id="C09-domain-generators">
/// <summary>
/// 도메인 생성기 라이브러리입니다. 테스트마다 새로 쓰지 않고 여기서 가져다 씁니다.
/// 제약(유일한 종목 코드, 양수 수량, 소수 둘째 자리 가격)은 거르지 않고 구성으로 만족시킵니다.
/// </summary>
public static class DomainGen
{
    static readonly string[] Tickers = ["AAPL", "MSFT", "SMSN", "TSLA", "NVDA", "KAKAO", "NAVER", "SAP"];

    public static readonly Gen<Currency> Currency = Gen.Enum<Currency>();

    /// <summary>가격: 0.01 ~ 10,000.00. 센트 단위 정수로 만들어 소수 둘째 자리를 보장합니다.</summary>
    public static readonly Gen<decimal> Price = Gen.Int[1, 1_000_000].Select(cents => cents / 100m);

    public static readonly Gen<int> Quantity = Gen.Int[1, 1_000];

    /// <summary>포트폴리오: 종목 코드를 섞어 앞에서 n개를 고르므로 코드가 항상 유일합니다.</summary>
    public static readonly Gen<Portfolio> Portfolio =
        from tickers in Gen.Shuffle(Tickers, 0, Tickers.Length)
        from positions in Gen.Select(Currency, Quantity, Price).Array[tickers.Length]
        select new Portfolio([.. tickers.Zip(positions, (t, p) => new Position(new Instrument(t, p.Item1), p.Item2, p.Item3))]);
}
// </snippet>
