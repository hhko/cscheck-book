using OrderFlow.Domain;

namespace OrderFlow.Application;

/// <summary>저장된 주문입니다. 영속성 왕복(BR-030)의 단위입니다.</summary>
public sealed record OrderSnapshot(Guid Id, OrderLine[] Lines, Money Discount, decimal TaxRate, DateTimeOffset CreatedAt, OrderState State, bool WasPaid)
{
    public PriceQuote Quote() => Pricing.Quote(Lines, Discount, TaxRate);

    public bool SameAs(OrderSnapshot other) =>
        Id == other.Id && Lines.SequenceEqual(other.Lines) && Discount == other.Discount && TaxRate == other.TaxRate
        && CreatedAt.EqualsExact(other.CreatedAt) && State == other.State && WasPaid == other.WasPaid;
}

/// <summary>주문 저장소 포트입니다.</summary>
public interface IOrderRepository
{
    Task SaveAsync(OrderSnapshot order, CancellationToken ct = default);
    Task<OrderSnapshot?> FindAsync(Guid id, CancellationToken ct = default);
}

/// <summary>
/// 주문 수명주기입니다(BR-040~BR-046). 허용되지 않는 전이는 false를 돌려주고 상태를 바꾸지 않습니다.
/// 생성됨 → 결제 대기 → 결제됨 또는 결제 실패 → 출고됨 → 완료, 그리고 취소와 환불입니다.
/// </summary>
public sealed class OrderService(TimeProvider clock)
{
    readonly Lock gate = new();
    readonly Dictionary<Guid, OrderSnapshot> orders = [];

    public Guid Create(OrderLine[] lines, Money discount, decimal taxRate)
    {
        _ = Pricing.Quote(lines, discount, taxRate);   // 규칙에 맞지 않는 주문은 만들지 않습니다.
        var order = new OrderSnapshot(Guid.NewGuid(), lines, discount, taxRate, clock.GetUtcNow(), OrderState.Created, false);
        lock (gate) orders[order.Id] = order;
        return order.Id;
    }

    public OrderSnapshot Get(Guid id)
    {
        lock (gate) return orders[id];
    }

    public OrderState State(Guid id) => Get(id).State;

    bool Move(Guid id, Func<OrderSnapshot, bool> allowed, Func<OrderSnapshot, OrderSnapshot> next)
    {
        lock (gate)
        {
            var order = orders[id];
            if (!allowed(order)) return false;
            orders[id] = next(order);
            return true;
        }
    }

    public bool RequestPayment(Guid id) =>
        Move(id, o => o.State == OrderState.Created, o => o with { State = OrderState.PaymentPending });

    public bool CompletePayment(Guid id, bool succeeded) =>
        Move(id, o => o.State == OrderState.PaymentPending,
            o => succeeded ? o with { State = OrderState.Paid, WasPaid = true } : o with { State = OrderState.PaymentFailed });

    public bool Ship(Guid id) => Move(id, o => o.State == OrderState.Paid, o => o with { State = OrderState.Shipped });

    public bool Complete(Guid id) => Move(id, o => o.State == OrderState.Shipped, o => o with { State = OrderState.Completed });

    public bool Cancel(Guid id) =>
        Move(id, o => o.State is OrderState.Created or OrderState.Paid or OrderState.PaymentFailed, o => o with { State = OrderState.Cancelled });

    public bool Refund(Guid id) =>
        Move(id, o => o.State == OrderState.Cancelled && o.WasPaid, o => o with { State = OrderState.Refunded });
}
