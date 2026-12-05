using OrderFlow.Domain;

namespace OrderFlow.Application;

/// <summary>재고 예약 포트입니다. 모델 기반, 동시성 테스트가 정상 구현과 버그 구현을 같은 방법으로 다룹니다.</summary>
public interface IInventory
{
    /// <summary>예약에 성공하면 예약 번호, 재고가 모자라면 null입니다(BR-020).</summary>
    int? Reserve(Sku sku, Quantity quantity);

    /// <summary>예약을 취소해 그 수량을 돌려놓습니다(BR-021). 없는 번호면 false입니다.</summary>
    bool Cancel(int reservation);

    int Available(Sku sku);
}

/// <summary>재고 예약 서비스입니다. 확인과 차감을 한 잠금 안에서 해 동시 요청도 하나씩 처리한 결과와 같습니다(BR-022).</summary>
public sealed class InventoryService(IReadOnlyDictionary<Sku, int> stock) : IInventory
{
    readonly Lock gate = new();
    readonly Dictionary<Sku, int> available = [with(stock)];
    readonly Dictionary<int, (Sku Sku, int Quantity)> reservations = [];
    int next;

    public int? Reserve(Sku sku, Quantity quantity)
    {
        lock (gate)
        {
            if (available.GetValueOrDefault(sku) < quantity.Value) return null;
            available[sku] -= quantity.Value;
            reservations[++next] = (sku, quantity.Value);
            return next;
        }
    }

    public bool Cancel(int reservation)
    {
        lock (gate)
        {
            if (!reservations.Remove(reservation, out var r)) return false;
            available[r.Sku] += r.Quantity;
            return true;
        }
    }

    public int Available(Sku sku)
    {
        lock (gate) return available.GetValueOrDefault(sku);
    }
}

/// <summary>버그: 남은 재고를 확인한 뒤 잠금 없이 차감합니다. 동시에 들어온 예약이 둘 다 확인을 통과하면 재고보다 많이 예약합니다.</summary>
public sealed class UnsafeInventoryService(IReadOnlyDictionary<Sku, int> stock) : IInventory
{
    readonly System.Collections.Concurrent.ConcurrentDictionary<Sku, int> available = new(stock);
    readonly System.Collections.Concurrent.ConcurrentDictionary<int, (Sku Sku, int Quantity)> reservations = [];
    int next;

    public int? Reserve(Sku sku, Quantity quantity)
    {
        var left = available.GetValueOrDefault(sku);
        if (left < quantity.Value) return null;
        Thread.Yield();   // 확인과 차감 사이의 창을 넓혀 경쟁을 드러냅니다.
        available[sku] = left - quantity.Value;
        var id = Interlocked.Increment(ref next);
        reservations[id] = (sku, quantity.Value);
        return id;
    }

    public bool Cancel(int reservation)
    {
        if (!reservations.TryRemove(reservation, out var r)) return false;
        available.AddOrUpdate(r.Sku, r.Quantity, (_, v) => v + r.Quantity);
        return true;
    }

    public int Available(Sku sku) => available.GetValueOrDefault(sku);
}
