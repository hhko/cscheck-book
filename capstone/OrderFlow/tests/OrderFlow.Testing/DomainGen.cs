using CsCheck;
using OrderFlow.Domain;

namespace OrderFlow.Testing;

/// <summary>
/// OrderFlow 도메인 생성기 라이브러리입니다. 테스트 프로젝트들이 이 프로젝트를 참조해 같은 생성기를 씁니다.
/// 값마다 흔한 값과 경계 값을 Gen.Frequency로 섞어, 경계가 드물게만 나오지 않게 합니다.
/// </summary>
public static class DomainGen
{
    public static readonly Gen<string> Currency = Gen.OneOf("KRW", "USD", "EUR");

    const string SkuChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    // <snippet id="C30-sku-gen">
    /// <summary>8자리 SKU입니다. 소문자로도 만들어 대소문자를 구분하지 않는 비교(BR-004)를 시험합니다.</summary>
    public static readonly Gen<string> SkuText =
        Gen.Int[0, SkuChars.Length - 1].Array[8].Select(Gen.Bool, (ix, lower) =>
        {
            var code = new string([.. ix.Select(i => SkuChars[i])]);
            return lower ? code.ToLowerInvariant() : code;
        });
    // </snippet>

    public static readonly Gen<Sku> Sku = SkuText.Select(Domain.Sku.Parse);

    // <snippet id="C30-frequency">
    /// <summary>센트 단위 금액입니다. 보통 값이 대부분이고, 1센트와 아주 큰 금액이 경계로 섞여 나옵니다.</summary>
    public static readonly Gen<decimal> Amount = Gen.Frequency(
        (8, Gen.Int[1, 100_000].Select(c => c / 100m)),
        (1, Gen.Const(0.01m)),
        (1, Gen.Long[1_000_000_000L, 9_999_999_999_999L].Select(c => c / 100m)));

    /// <summary>수량입니다(BR-003). 1과 999 경계를 자주 냅니다.</summary>
    public static readonly Gen<Quantity> Quantity = Gen.Frequency(
        (8, Gen.Int[1, 10]),
        (1, Gen.Const(1)),
        (1, Gen.Int[990, 999])).Select(Domain.Quantity.Of);
    // </snippet>

    public static Gen<Money> Money(string currency) => Amount.Select(a => Domain.Money.Of(currency, a));

    // <snippet id="C30-select">
    /// <summary>주문 라인입니다. 독립인 세 생성기를 Gen.Select로 묶어 함께 축소되게 합니다.</summary>
    public static Gen<OrderLine> Line(string currency) =>
        Gen.Select(Sku, Money(currency), Quantity, (s, p, q) => new OrderLine(s, p, q));
    // </snippet>

    /// <summary>라인 1~8개의 주문입니다. 모든 라인이 같은 통화입니다.</summary>
    public static readonly Gen<(string Currency, OrderLine[] Lines)> Lines =
        Currency.SelectMany(c => Line(c).Array[1, 8].Select(ls => (c, ls)));

    public static readonly Gen<decimal> TaxRate = Gen.Frequency(
        (3, Gen.OneOf(0m, 0.05m, 0.075m, 0.1m)),
        (1, Gen.Int[0, 1000].Select(p => p / 1000m)));

    /// <summary>가격 계산 입력입니다. 할인은 소계보다 클 때도 있어 상한 규칙(BR-011)을 시험합니다.</summary>
    public static readonly Gen<(OrderLine[] Lines, Money Discount, decimal TaxRate)> QuoteInput =
        Lines.SelectMany(o => Gen.Select(
            Gen.Frequency((3, Gen.Int[0, 10_000].Select(c => c / 100m)), (1, Gen.Const(0m)), (1, Amount)).Select(a => Domain.Money.Of(o.Currency, a)),
            TaxRate,
            (d, t) => (o.Lines, d, t)));
}
