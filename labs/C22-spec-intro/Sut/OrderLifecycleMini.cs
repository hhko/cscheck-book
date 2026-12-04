namespace CsCheckBook.C22.Sut;

public enum OrderStatus { New, Paid, Shipped, Delivered, Cancelled }

/// <summary>
/// 주문 상태입니다. 전수 탐색은 상태를 비교, 해시해 이미 본 상태를 알아보므로, 값 동등성이 있는 불변 타입(record struct)이어야 합니다.
/// 금액은 1단위로 줄여 Paid, Refunded가 0 또는 1입니다. 요구사항은 금액이 아니라 둘의 관계에 관한 것이기 때문입니다.
/// </summary>
public readonly record struct OrderState(OrderStatus Status, int Paid, int Refunded)
{
    public bool Settled => Refunded == Paid;

    public override string ToString() => $"{Status} paid={Paid} refunded={Refunded}";
}

/// <summary>위키 표에 있을 법한 주문 상태 기계를 그대로 옮긴 구현입니다. 각 전이는 가능 조건(Can…)과 결과(…) 쌍입니다.</summary>
public static class OrderLifecycleMini
{
    public static readonly OrderState Initial = new(OrderStatus.New, 0, 0);

    public static bool CanPay(OrderState o) => o.Status == OrderStatus.New;
    public static OrderState Pay(OrderState o) => o with { Status = OrderStatus.Paid, Paid = 1 };

    public static bool CanShip(OrderState o) => o.Status == OrderStatus.Paid;
    public static OrderState Ship(OrderState o) => o with { Status = OrderStatus.Shipped };

    public static bool CanDeliver(OrderState o) => o.Status == OrderStatus.Shipped;
    public static OrderState Deliver(OrderState o) => o with { Status = OrderStatus.Delivered };

    public static bool CanCancel(OrderState o) => o.Status is OrderStatus.New or OrderStatus.Paid;
    public static OrderState Cancel(OrderState o) => o with { Status = OrderStatus.Cancelled };

    public static bool CanRefund(OrderState o) => o.Status == OrderStatus.Cancelled && o.Refunded < o.Paid;
    public static OrderState Refund(OrderState o) => o with { Refunded = o.Refunded + 1 };

    /// <summary>주문이 끝나야 하는 곳: 배송 완료, 또는 정산된(받은 만큼 돌려준) 취소.</summary>
    public static bool IsFinished(OrderState o) => o.Status == OrderStatus.Delivered || (o.Status == OrderStatus.Cancelled && o.Settled);
}
