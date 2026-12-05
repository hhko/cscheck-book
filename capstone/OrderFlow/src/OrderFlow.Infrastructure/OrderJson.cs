using System.Text.Json;
using OrderFlow.Application;
using OrderFlow.Domain;

namespace OrderFlow.Infrastructure;

public sealed record LineDto(string Sku, decimal UnitPrice, int Quantity);

public sealed record OrderDto(Guid Id, string Currency, LineDto[] Lines, decimal Discount, decimal TaxRate, DateTimeOffset CreatedAt, string State, bool WasPaid);

/// <summary>주문의 JSON 표현입니다. decimal은 숫자 그대로, DateTimeOffset은 오프셋을 포함한 ISO 8601로 씁니다.</summary>
public static class OrderJson
{
    static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static OrderDto ToDto(OrderSnapshot o) => new(
        o.Id, o.Discount.Currency,
        [.. o.Lines.Select(l => new LineDto(l.Sku.Code, l.UnitPrice.Amount, l.Quantity.Value))],
        o.Discount.Amount, o.TaxRate, o.CreatedAt, o.State.ToString(), o.WasPaid);

    public static OrderSnapshot FromDto(OrderDto d) => new(
        d.Id,
        [.. d.Lines.Select(l => new OrderLine(Sku.Parse(l.Sku), Money.Of(d.Currency, l.UnitPrice), Quantity.Of(l.Quantity)))],
        Money.Of(d.Currency, d.Discount), d.TaxRate, d.CreatedAt, Enum.Parse<OrderState>(d.State), d.WasPaid);

    public static string Serialize(OrderSnapshot o) => JsonSerializer.Serialize(ToDto(o), Options);

    public static OrderSnapshot Deserialize(string json) =>
        FromDto(JsonSerializer.Deserialize<OrderDto>(json, Options) ?? throw new JsonException("빈 JSON입니다"));
}
