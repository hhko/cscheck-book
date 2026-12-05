using CsCheck;
using OrderFlow.Application;
using OrderFlow.Domain;

namespace OrderFlow.Tests.Specs;

/// <summary>적합성 검사의 구현 쪽입니다. 주문 서비스 하나와 그 안의 주문 하나를 명세의 전이대로 움직입니다.</summary>
public sealed class LifecycleProbe(OrderService service)
{
    static readonly OrderLine[] Lines = [new(Sku.Parse("SPEC0001"), Money.Of("KRW", 10m), Quantity.Of(1))];

    public OrderService Service => service;
    public Guid Id { get; } = service.Create(Lines, Money.Zero("KRW"), 0.1m);

    static readonly (string Name, Func<Life, bool> Allowed, Func<OrderService, Guid, bool> Run)[] Operations =
    [
        ("RequestPayment", LifecycleSpec.CanRequestPayment, (s, id) => s.RequestPayment(id)),
        ("CompletePayment(True)", LifecycleSpec.CanCompletePayment, (s, id) => s.CompletePayment(id, true)),
        ("CompletePayment(False)", LifecycleSpec.CanCompletePayment, (s, id) => s.CompletePayment(id, false)),
        ("Ship", LifecycleSpec.CanShip, (s, id) => s.Ship(id)),
        ("Complete", LifecycleSpec.CanComplete, (s, id) => s.Complete(id)),
        ("Cancel", LifecycleSpec.CanCancel, (s, id) => s.Cancel(id)),
        ("Refund", LifecycleSpec.CanRefund, (s, id) => s.Refund(id)),
    ];

    // <snippet id="C33-apply">
    /// <summary>
    /// 명세의 전이 하나를 서비스에 적용하고, 서비스 상태가 모델의 후 상태와 같은지 봅니다.
    /// 이어서 후 상태에서 허용되지 않는 동작을 모두 시도해 서비스가 거절하고 상태를 그대로 두는지 확인합니다.
    /// </summary>
    public static string? Apply(LifecycleProbe p, Transition<Life> t)
    {
        var accepted = t.Action switch
        {
            "RequestPayment" => p.Service.RequestPayment(p.Id),
            "CompletePayment" => p.Service.CompletePayment(p.Id, LifecycleSpec.PaymentOutcomes[t.ArgIndex]),
            "Ship" => p.Service.Ship(p.Id),
            "Complete" => p.Service.Complete(p.Id),
            "Cancel" => p.Service.Cancel(p.Id),
            "Refund" => p.Service.Refund(p.Id),
            _ => false,
        };
        var order = p.Service.Get(p.Id);
        if (!accepted || order.State != t.After.State || order.WasPaid != t.After.WasPaid)
            return $"accepted={accepted} state={order.State} paid={order.WasPaid}";
        foreach (var (name, allowed, run) in Operations.Where(o => !o.Allowed(t.After)))
            if (run(p.Service, p.Id) || p.Service.Get(p.Id) != order)
                return $"{name} was accepted in {order.State}";
        return null;
    }
    // </snippet>
}
