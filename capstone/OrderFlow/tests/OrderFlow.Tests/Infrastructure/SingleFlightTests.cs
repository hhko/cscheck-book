using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Application;
using OrderFlow.Infrastructure;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Infrastructure;

[Property("Chapter", "C32")]
public class SingleFlightTests
{
    static readonly TimeSpan Latency = TimeSpan.FromMilliseconds(20);

    [Test, Property("Objective", "C32-O3")]
    public async Task Async_store_returns_what_was_saved()
    {
        await OrderGen.Any.SampleAsync(async order =>
        {
            var store = new InMemoryOrderRepository(TimeSpan.Zero);
            await store.SaveAsync(order);
            return (await store.FindAsync(order.Id))?.SameAs(order) == true && await store.FindAsync(Guid.NewGuid()) is null;
        });
    }

    // <snippet id="C32-single-flight">
    [Test, Property("Objective", "C32-O3"), Property("Rule", "BR-031")]
    public async Task Concurrent_reads_of_one_order_call_the_store_once()
    {
        // 동시 조회 n개가 저장소 호출 하나를 함께 기다리고, 모두 같은 주문을 받습니다.
        // 저장소가 조회를 붙잡고 있는 동안 n개를 모두 시작한 뒤 풀어 주므로, 조회가 겹친다는 것을 시간에 맡기지 않습니다.
        await Gen.Select(Gen.Int[2, 20], OrderGen.Any).SampleAsync(async x =>
        {
            var (n, order) = x;
            var store = new GatedOrderRepository();
            await store.SaveAsync(order);
            var reader = new SingleFlightOrderReader(store);
            Task<OrderSnapshot?>[] reads = [.. Enumerable.Range(0, n).Select(_ => reader.FindAsync(order.Id))];
            store.Release();
            var results = await Task.WhenAll(reads);
            return store.Finds == 1 && results.All(r => r?.SameAs(order) == true);
        });
    }

    [Test, Property("Objective", "C32-O3")]
    public async Task Without_single_flight_every_read_hits_the_store()
    {
        var e = await ShouldFail.WithAsync(() => Gen.Int[2, 20].SampleAsync(async n =>
        {
            var store = new InMemoryOrderRepository(Latency);
            await Task.WhenAll(Enumerable.Range(0, n).Select(_ => store.FindAsync(Guid.Empty)));
            return store.Finds == 1;
        }));
        await Assert.That(e.Message).Contains("to reproduce");
    }

    [Test, Property("Objective", "C32-O3")]
    public async Task Finished_reads_are_not_cached()
    {
        // 진행 중인 호출만 합칩니다. 끝난 뒤의 조회는 저장소를 다시 부르므로 오래된 값을 돌려주지 않습니다.
        var store = new InMemoryOrderRepository(TimeSpan.Zero);
        var reader = new SingleFlightOrderReader(store);
        _ = await reader.FindAsync(Guid.Empty);
        _ = await reader.FindAsync(Guid.Empty);
        await Assert.That(store.Finds).IsEqualTo(2);
    }
    // </snippet>
}
