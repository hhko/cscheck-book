using CsCheck;
using OrderFlow.Domain;

namespace OrderFlow.Tests.Specs;

/// <summary>명세의 모델 상태입니다. Refunds는 환불 횟수로, "한 번"을 검사하려고 둡니다.</summary>
public sealed record Life(OrderState State, bool WasPaid, int Refunds)
{
    /// <summary>상태도에 쓰는 이름입니다. 취소만 결제 전후가 갈리므로 그것만 구분합니다.</summary>
    public override string ToString() => State == OrderState.Cancelled && WasPaid ? "Cancelled (paid)" : State.ToString();
}

/// <summary>
/// 규칙서(docs/business-rules.md)의 주문 수명주기 규칙을 명세로 옮깁니다. 요구사항 이름은 BR 번호, 인용문은 규칙 문장 그대로입니다(tool rules가 확인).
/// 동작의 가드는 OrderService와 같은 규칙이고, 요구사항은 그 가드와 독립으로 "무엇이 참이어야 하는지"를 씁니다.
/// </summary>
public static class LifecycleSpec
{
    public static readonly Life Initial = new(OrderState.Created, false, 0);

    public static readonly bool[] PaymentOutcomes = [true, false];

    public static bool CanRequestPayment(Life s) => s.State == OrderState.Created;
    public static bool CanCompletePayment(Life s) => s.State == OrderState.PaymentPending;
    public static bool CanShip(Life s) => s.State == OrderState.Paid;
    public static bool CanComplete(Life s) => s.State == OrderState.Shipped;
    public static bool CanCancel(Life s) => s.State is OrderState.Created or OrderState.Paid or OrderState.PaymentFailed;
    public static bool CanRefund(Life s) => s.State == OrderState.Cancelled && s.WasPaid;

    // <snippet id="C33-spec">
    public static Spec<Life> Create() => Spec.From(Initial)
        .Print(s => s.ToString())
        .Action("RequestPayment", CanRequestPayment, s => s with { State = OrderState.PaymentPending })
        .Action("CompletePayment", PaymentOutcomes, (s, _) => CanCompletePayment(s),
            (s, ok) => ok ? s with { State = OrderState.Paid, WasPaid = true } : s with { State = OrderState.PaymentFailed })
        .Action("Ship", CanShip, s => s with { State = OrderState.Shipped })
        .Action("Complete", CanComplete, s => s with { State = OrderState.Completed })
        .Action("Cancel", CanCancel, s => s with { State = OrderState.Cancelled })
        .Action("Refund", CanRefund, s => s with { State = OrderState.Refunded, Refunds = s.Refunds + 1 })
        .Terminal(s => s.State is OrderState.Completed or OrderState.Refunded || s is { State: OrderState.Cancelled, WasPaid: false })

        // 첫 전이의 전 상태가 생성됨이어야 그 뒤의 모든 전이가 허용됩니다.
        .Precedes("BR-040", "주문은 생성됨 상태에서 시작한다.",
            first: (b, _) => b.State == OrderState.Created, second: (_, _) => true)
        .Rule("BR-041", "결제는 생성된 주문에만 할 수 있다.", on: "RequestPayment",
            then: (b, _) => b.State == OrderState.Created)
        .Never("BR-042", "출고는 결제가 끝난 주문만 할 수 있다.",
            (_, a) => a.State is OrderState.Shipped or OrderState.Completed && !a.WasPaid)
        .NeverAfter("BR-043", "출고된 주문은 취소할 수 없다.",
            after: (_, a) => a.State == OrderState.Shipped, never: (_, a) => a.State == OrderState.Cancelled)
        .Rule("BR-044", "환불은 결제 후 취소된 주문에만 한 번 할 수 있다.", on: "Refund",
            then: (b, a) => b is { State: OrderState.Cancelled, WasPaid: true, Refunds: 0 } && a.Refunds == 1)
        // 결제 대기에 들어가면 다음 단계에 결제 결과가 와야 합니다(Response는 유한 기한만 증명합니다).
        .Response("BR-045", "결제 요청이 오면 주문은 결국 결제됨 또는 결제 실패 상태가 된다.",
            trigger: (b, a) => b.State != OrderState.PaymentPending && a.State == OrderState.PaymentPending,
            response: (_, a) => a.State is OrderState.Paid or OrderState.PaymentFailed, within: 1)
        .Never("BR-046", "완료되거나 환불된 주문은 더 이상 상태가 바뀌지 않는다.",
            (b, a) => b.State is OrderState.Completed or OrderState.Refunded && a != b);
    // </snippet>

    // <snippet id="C33-faults">
    /// <summary>요구사항이 충분한지 보려고 넣어 보는 결함입니다. 결함마다 잡아야 할 요구사항이 정해져 있습니다.</summary>
    public static Spec<Life> WithFaults() => Create()
        .Fault("paid without money", on: "RequestPayment", (_, a) => a with { State = OrderState.Paid })
        .Fault("cancel after shipping", on: "Complete", (_, a) => a with { State = OrderState.Cancelled })
        .Fault("refund keeps it refundable", on: "Refund", (_, a) => a with { State = OrderState.Cancelled })
        .Fault("payment never answers", on: "CompletePayment", (b, _) => b);
    // </snippet>
}
