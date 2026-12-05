using System.Collections.Concurrent;
using OrderFlow.Application;

namespace OrderFlow.Infrastructure;

/// <summary>메모리 주문 저장소입니다. 호출 수를 세어 캐시 테스트가 확인합니다.</summary>
public sealed class InMemoryOrderRepository(TimeSpan latency) : IOrderRepository
{
    readonly ConcurrentDictionary<Guid, OrderSnapshot> orders = [];
    int finds;

    public int Finds => Volatile.Read(ref finds);

    public async Task SaveAsync(OrderSnapshot order, CancellationToken ct = default)
    {
        await Task.Delay(latency, ct);
        orders[order.Id] = order;
    }

    public async Task<OrderSnapshot?> FindAsync(Guid id, CancellationToken ct = default)
    {
        Interlocked.Increment(ref finds);
        await Task.Delay(latency, ct);
        return orders.GetValueOrDefault(id);
    }
}

/// <summary>
/// 같은 키로 동시에 들어온 조회를 한 번의 저장소 호출로 합칩니다(single-flight, BR-031).
/// 진행 중인 호출만 공유하고, 끝난 결과는 들고 있지 않습니다.
/// </summary>
public sealed class SingleFlightOrderReader(IOrderRepository inner)
{
    readonly ConcurrentDictionary<Guid, Lazy<Task<OrderSnapshot?>>> inFlight = [];

    public async Task<OrderSnapshot?> FindAsync(Guid id)
    {
        var lazy = inFlight.GetOrAdd(id, key => new(() => inner.FindAsync(key)));
        try
        {
            return await lazy.Value;
        }
        finally
        {
            inFlight.TryRemove(new(id, lazy));
        }
    }
}
