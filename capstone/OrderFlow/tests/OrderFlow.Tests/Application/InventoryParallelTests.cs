using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Application;
using OrderFlow.Domain;

namespace OrderFlow.Tests.Application;

[Property("Chapter", "C32")]
public class InventoryParallelTests
{
    static readonly Sku Item = InventoryModelTests.Skus[0];

    // <snippet id="C32-parallel">
    static Gen<IInventory> Fresh(Func<IReadOnlyDictionary<Sku, int>, IInventory> create) =>
        Gen.Const(() => create(InventoryModelTests.Stock([10, 0])));

    static readonly GenOperation<IInventory> Reserve =
        Gen.Int[1, 4].Operation<IInventory>(q => $"Reserve({q})", (inventory, q) => inventory.Reserve(Item, Quantity.Of(q)));

    static bool SameStock(IInventory a, IInventory b) => a.Available(Item) == b.Available(Item);

    static string Print(IInventory i) => "available " + i.Available(Item);

    [Test, Property("Objective", "C32-O2"), Property("Rule", "BR-022")]
    public void Concurrent_reservations_are_linearizable()
    {
        // 병렬로 실행한 예약의 결과가 어떤 순차 순서의 결과와 같아야 합니다.
        Fresh(s => new InventoryService(s)).SampleParallel(Reserve, equal: SameStock, print: Print, iter: 1_000);
    }

    [Test, Property("Objective", "C32-O2")]
    public async Task Check_then_act_without_a_lock_oversells()
    {
        // 남은 재고 확인과 차감 사이에 다른 예약이 끼면 둘 다 통과해 재고보다 많이 예약합니다.
        var e = ShouldFail.With(() => Fresh(s => new UnsafeInventoryService(s)).SampleParallel(Reserve, equal: SameStock, print: Print, iter: 5_000));
        await Assert.That(e.Message).Contains("Reserve(");
    }
    // </snippet>
}
