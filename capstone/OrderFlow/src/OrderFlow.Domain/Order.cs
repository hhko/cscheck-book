namespace OrderFlow.Domain;

/// <summary>주문 상태입니다(BR-040~BR-046).</summary>
public enum OrderState { Created, PaymentPending, Paid, PaymentFailed, Shipped, Completed, Cancelled, Refunded }
