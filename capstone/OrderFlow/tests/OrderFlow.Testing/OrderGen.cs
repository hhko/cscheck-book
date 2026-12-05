using CsCheck;
using OrderFlow.Application;
using OrderFlow.Domain;

namespace OrderFlow.Testing;

/// <summary>저장된 주문(OrderSnapshot) 생성기입니다. 영속성, 캐시 테스트가 씁니다.</summary>
public static class OrderGen
{
    // <snippet id="C32-wide-amount">
    /// <summary>
    /// 저장 계층은 도메인이 허용하는 값 전체를 다뤄야 합니다. 가격 테스트용 금액에 16~18자리 금액을 섞습니다.
    /// double은 유효 숫자 15자리까지만 되돌려 주므로, 이 범위가 금액을 double로 저장하는 실수를 드러냅니다.
    /// </summary>
    public static readonly Gen<decimal> WideAmount = Gen.Frequency(
        (3, DomainGen.Amount),
        (1, Gen.Long[1_000_000_000_000_000L, 999_999_999_999_999_999L].Select(c => c / 100m)));
    // </snippet>

    /// <summary>오프셋이 0인 시각입니다. 오프셋 문제와 금액 문제를 따로 보여 줄 때 씁니다.</summary>
    public static readonly Gen<DateTimeOffset> UtcTime =
        Gen.DateTime[new DateTime(1800, 1, 1), new DateTime(2200, 1, 1)].Select(d => new DateTimeOffset(d, TimeSpan.Zero));

    public static Gen<OrderSnapshot> Snapshot(Gen<decimal> amount, Gen<DateTimeOffset> createdAt) =>
        DomainGen.Currency.SelectMany(c => Gen.Select(
            Gen.Select(DomainGen.Sku, amount, DomainGen.Quantity, (s, p, q) => new OrderLine(s, Money.Of(c, p), q)).Array[1, 5],
            amount, DomainGen.TaxRate, createdAt, Gen.Enum<OrderState>(), Gen.Bool, Gen.Guid,
            (lines, d, t, at, state, paid, id) => new OrderSnapshot(id, lines, Money.Of(c, d), t, at, state, paid)));

    /// <summary>모든 값을 섞은 주문입니다. 시각은 1800~2200년, 오프셋은 ±14시간입니다.</summary>
    public static readonly Gen<OrderSnapshot> Any = Snapshot(WideAmount, Gen.DateTimeOffset);
}
