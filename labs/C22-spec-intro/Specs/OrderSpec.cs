using CsCheck;
using CsCheckBook.C22.Sut;

namespace CsCheckBook.C22.Specs;

/// <summary>주문 요구사항을 명세로 옮깁니다. 동작(Action)은 무엇이 언제 일어날 수 있는지, 요구사항은 그때 무엇이 참이어야 하는지 말합니다.</summary>
public static class OrderSpec
{
    // <snippet id="C22-spec">
    public static Spec<OrderState> Create(bool refundable = true, Func<OrderState, bool>? canCancel = null)
        => Spec.From(OrderLifecycleMini.Initial)
        .Print(o => o.ToString())

        // 동작: 가드가 곧 상태 기계입니다. 따로 전이 표를 두지 않습니다.
        .Action("Pay", OrderLifecycleMini.CanPay, OrderLifecycleMini.Pay)
        .Action("Ship", OrderLifecycleMini.CanShip, OrderLifecycleMini.Ship)
        .Action("Deliver", OrderLifecycleMini.CanDeliver, OrderLifecycleMini.Deliver)
        .Action("Cancel", canCancel ?? OrderLifecycleMini.CanCancel, OrderLifecycleMini.Cancel)
        .Action("Refund", o => refundable && OrderLifecycleMini.CanRefund(o), OrderLifecycleMini.Refund)

        // 의도한 끝. 할 일이 없는 그 밖의 상태는 교착(deadlock)으로 보고됩니다.
        .Terminal(OrderLifecycleMini.IsFinished)

        // Invariant: 도달 가능한 모든 상태에서 참.
        .Invariant("NO-OVER-REFUND", "받은 금액보다 많이 환불하지 않는다.", o => o.Refunded <= o.Paid)

        // Reachable: 적어도 한 상태에서 참. 너무 묶인 모델(아무 일도 못 일어나 다 통과하는 모델)을 잡습니다.
        .Reachable("CAN-DELIVER", "결제, 배송, 배송 완료로 가는 길이 있다.", o => o.Status == OrderStatus.Delivered)
        .Reachable("CAN-REFUND", "결제한 주문을 취소하고 돈을 돌려받을 수 있다.",
            o => o.Status == OrderStatus.Cancelled && o.Paid == 1 && o.Refunded == 1)

        // Never: 어떤 전이에서도 참이면 안 됨. 전과 후 상태를 함께 봅니다.
        .Never("NO-SHIP-UNPAID", "돈이 들어오기 전에는 물건이 나가지 않는다.",
            (_, after) => after.Status is OrderStatus.Shipped or OrderStatus.Delivered && after.Paid == 0)
        .Never("NO-CANCEL-AFTER-SHIP", "물건이 나간 뒤에는 취소가 아니라 반품이다.",
            (before, after) => before.Status is OrderStatus.Shipped or OrderStatus.Delivered && after.Status == OrderStatus.Cancelled)

        // Rule: 이 동작이 일어날 때마다 그 전이에서 참.
        .Rule("REFUND-IS-ONE-STEP", "환불은 돈을 한 번 움직여 주문을 정산한다.", on: "Refund",
            then: (before, after) => after.Refunded == before.Refunded + 1 && after.Settled);
    // </snippet>
}
