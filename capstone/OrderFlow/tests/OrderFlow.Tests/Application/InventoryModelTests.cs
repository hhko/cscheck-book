using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Application;
using OrderFlow.Domain;

namespace OrderFlow.Tests.Application;

[Property("Chapter", "C32")]
public class InventoryModelTests
{
    internal static readonly Sku[] Skus = [Sku.Parse("AAAA0001"), Sku.Parse("BBBB0002")];

    internal static IReadOnlyDictionary<Sku, int> Stock(int[] counts) => Skus.Zip(counts).ToDictionary(p => p.First, p => p.Second);

    /// <summary>실제 구현과 마지막 결과입니다. 결과도 모델과 비교합니다.</summary>
    public sealed class Probe(IInventory inventory)
    {
        public IInventory Inventory => inventory;
        public string Last { get; set; } = "";
    }

    /// <summary>재고 모델: SKU별 남은 수량과 예약 목록입니다. 예약 번호는 구현처럼 1부터 차례로 붙입니다.</summary>
    public sealed class Model(int[] stock)
    {
        readonly int[] available = [.. stock];
        readonly Dictionary<int, (int Sku, int Quantity)> reservations = [];
        int next;

        public int Available(int sku) => available[sku];
        public string Last { get; private set; } = "";

        public void Reserve(int sku, int quantity)
        {
            if (available[sku] < quantity)
            {
                Last = "none";
                return;
            }
            available[sku] -= quantity;
            reservations[++next] = (sku, quantity);
            Last = next.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        public void Cancel(int id)
        {
            var found = reservations.Remove(id, out var r);
            if (found) available[r.Sku] += r.Quantity;
            Last = found ? "cancelled" : "unknown";
        }
    }

    /// <summary>버그: 취소한 예약을 목록에서 지우지 않습니다. 같은 예약을 두 번 취소하면 재고가 두 번 돌아옵니다.</summary>
    sealed class LeakyInventory(IReadOnlyDictionary<Sku, int> stock) : IInventory
    {
        readonly Dictionary<Sku, int> available = [with(stock)];
        readonly Dictionary<int, (Sku Sku, int Quantity)> reservations = [];
        int next;

        public int? Reserve(Sku sku, Quantity quantity)
        {
            if (available[sku] < quantity.Value) return null;
            available[sku] -= quantity.Value;
            reservations[++next] = (sku, quantity.Value);
            return next;
        }

        public bool Cancel(int reservation)
        {
            if (!reservations.TryGetValue(reservation, out var r)) return false;
            available[r.Sku] += r.Quantity;
            return true;
        }

        public int Available(Sku sku) => available.GetValueOrDefault(sku);
    }

    // <snippet id="C32-model">
    static Gen<(Probe, Model)> Initial(Func<IReadOnlyDictionary<Sku, int>, IInventory> create) =>
        Gen.Int[0, 6].Array[2].Select(stock => (new Probe(create(Stock(stock))), new Model(stock)));

    static readonly GenOperation<Probe, Model> Reserve =
        Gen.Select(Gen.Int[0, 1], Gen.Int[1, 4]).Operation<Probe, Model>(x => $"Reserve(sku{x.Item1}, {x.Item2})",
            (a, x) => a.Last = a.Inventory.Reserve(Skus[x.Item1], Quantity.Of(x.Item2)) is { } id ? id.ToString(System.Globalization.CultureInfo.InvariantCulture) : "none",
            (m, x) => m.Reserve(x.Item1, x.Item2));

    static readonly GenOperation<Probe, Model> Cancel =
        Gen.Int[1, 6].Operation<Probe, Model>(id => $"Cancel({id})",
            (a, id) => a.Last = a.Inventory.Cancel(id) ? "cancelled" : "unknown",
            (m, id) => m.Cancel(id));

    static bool Same(Probe a, Model m) =>
        a.Last == m.Last && Enumerable.Range(0, Skus.Length).All(i => a.Inventory.Available(Skus[i]) == m.Available(i) && m.Available(i) >= 0);

    [Test, Property("Objective", "C32-O1"), Property("Rule", "BR-020")]
    public void Reservations_follow_the_model()
    {
        // 예약, 취소를 섞은 연산열마다 남은 재고와 반환값이 모델과 같아야 합니다. 모델의 남은 재고는 음수가 되지 않습니다.
        Initial(s => new InventoryService(s)).SampleModelBased(Reserve, Cancel, equal: Same);
    }

    [Test, Property("Objective", "C32-O1")]
    public async Task Double_cancel_returns_stock_twice()
    {
        // 축소된 반례는 보통 Reserve 하나와 같은 번호의 Cancel 두 번입니다.
        var e = ShouldFail.With(() => Initial(s => new LeakyInventory(s)).SampleModelBased(Reserve, Cancel, equal: Same, iter: 10_000));
        await Assert.That(e.Message).Contains("Cancel(");
    }
    // </snippet>

    [Test, Property("Objective", "C32-O1"), Property("Rule", "BR-021")]
    public void Cancelled_quantity_can_be_reserved_again()
    {
        Gen.Int[1, 50].SelectMany(stock => Gen.Int[1, stock].Select(q => (stock, q))).Sample(x =>
        {
            var inventory = new InventoryService(Stock([x.stock, 0]));
            var id = inventory.Reserve(Skus[0], Quantity.Of(x.q))!.Value;
            var blocked = inventory.Reserve(Skus[0], Quantity.Of(x.stock - x.q + 1)) is null;
            var cancelled = inventory.Cancel(id) && !inventory.Cancel(id);
            return blocked && cancelled && inventory.Reserve(Skus[0], Quantity.Of(x.stock - x.q + 1)) is not null;
        });
    }
}
