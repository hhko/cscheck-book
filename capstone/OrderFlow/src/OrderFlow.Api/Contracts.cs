using OrderFlow.Application;
using OrderFlow.Domain;

namespace OrderFlow.Api;

public sealed record LineRequest(string Sku, decimal UnitPrice, int Quantity);

public sealed record CreateOrderRequest(string Currency, LineRequest[]? Lines, decimal Discount, decimal TaxRate);

/// <summary>주문 조회 응답입니다. 요청 필드를 그대로 담으므로 이 JSON을 다시 생성 요청으로 보낼 수 있습니다(BR-052).</summary>
public sealed record OrderResponse(
    Guid Id, string Currency, LineRequest[] Lines, decimal Discount, decimal TaxRate,
    decimal Subtotal, decimal AppliedDiscount, decimal Tax, decimal Total, string State)
{
    public static OrderResponse From(OrderSnapshot o)
    {
        var q = o.Quote();
        return new(o.Id, o.Discount.Currency,
            [.. o.Lines.Select(l => new LineRequest(l.Sku.Code, l.UnitPrice.Amount, l.Quantity.Value))],
            o.Discount.Amount, o.TaxRate, q.Subtotal.Amount, q.Discount.Amount, q.Tax.Amount, q.Total.Amount, o.State.ToString());
    }
}

/// <summary>요청을 도메인 값으로 바꾸고, 실패한 필드를 모두 모읍니다(BR-051).</summary>
public static class RequestValidation
{
    public static (OrderLine[] Lines, Money Discount, decimal TaxRate)? Validate(CreateOrderRequest r, Dictionary<string, string[]> errors)
    {
        T? Try<T>(string name, Func<T> make) where T : struct
        {
            try
            {
                return make();
            }
            catch (DomainException e)
            {
                errors[name] = [e.Message];
                return null;
            }
        }

        if (r.Lines is not { Length: > 0 }) errors["lines"] = ["주문 라인이 없습니다"];
        var discount = Try("discount", () => r.Discount >= 0 ? Money.Of(r.Currency, r.Discount) : throw new DomainException("discount", "할인은 0 이상입니다"));
        if (r.TaxRate is < 0m or > 1m) errors["taxRate"] = ["세율은 0 이상 1 이하입니다"];
        List<OrderLine> lines = [];
        foreach (var (line, i) in (r.Lines ?? []).Select((l, i) => (l, i)))
        {
            var sku = Try($"lines[{i}].sku", () => Sku.Parse(line.Sku ?? ""));
            var price = Try($"lines[{i}].unitPrice", () => Money.Of(r.Currency, line.UnitPrice));
            var quantity = Try($"lines[{i}].quantity", () => Quantity.Of(line.Quantity));
            if (sku is { } s && price is { } p && quantity is { } q) lines.Add(new(s, p, q));
        }
        return errors.Count == 0 && discount is { } d ? ([.. lines], d, r.TaxRate) : null;
    }
}
