using System.Collections.Concurrent;
using OrderFlow.Application;

namespace OrderFlow.Testing;

/// <summary>
/// 조회를 Release()까지 붙잡아 두는 테스트용 저장소입니다. 호출 수를 셉니다.
/// "동시에 들어온 조회"(BR-031)를 지연 시간이 아니라 순서로 만듭니다. 조회를 모두 시작한 뒤 Release()를 부르면,
/// 어느 조회도 저장소 응답 전에 들어왔다는 것이 보장됩니다. 지연 시간에 맡기면 CPU가 붐빌 때 첫 호출이 먼저 끝나
/// 늦은 조회가 새 호출을 만들 수 있습니다(Linux CI에서 실제로 일어남, D-041).
/// </summary>
public sealed class GatedOrderRepository : IOrderRepository
{
    readonly ConcurrentDictionary<Guid, OrderSnapshot> orders = [];
    readonly TaskCompletionSource gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
    int finds;

    public int Finds => Volatile.Read(ref finds);

    public Task SaveAsync(OrderSnapshot order, CancellationToken ct = default)
    {
        orders[order.Id] = order;
        return Task.CompletedTask;
    }

    public async Task<OrderSnapshot?> FindAsync(Guid id, CancellationToken ct = default)
    {
        Interlocked.Increment(ref finds);
        await gate.Task.WaitAsync(ct);
        return orders.GetValueOrDefault(id);
    }

    /// <summary>붙잡아 둔 조회를 모두 풀어 줍니다. 이후 조회는 바로 끝납니다.</summary>
    public void Release() => gate.TrySetResult();
}
