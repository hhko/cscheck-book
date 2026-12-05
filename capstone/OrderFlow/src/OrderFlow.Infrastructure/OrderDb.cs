using Microsoft.EntityFrameworkCore;
using OrderFlow.Application;
using OrderFlow.Domain;

namespace OrderFlow.Infrastructure;

public sealed class OrderRow
{
    public Guid Id { get; set; }
    public string Currency { get; set; } = "";
    public decimal Discount { get; set; }
    public decimal TaxRate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public OrderState State { get; set; }
    public bool WasPaid { get; set; }
    public List<LineRow> Lines { get; set; } = [];
}

public sealed class LineRow
{
    public int Id { get; set; }
    public int Position { get; set; }
    public string Sku { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

/// <summary>EF Core 주문 저장소 모델입니다. SQLite는 decimal과 DateTimeOffset을 텍스트로 저장해 값과 오프셋을 그대로 돌려줍니다.</summary>
public class OrderDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<OrderRow> Orders => Set<OrderRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderRow>().HasMany(o => o.Lines).WithOne().OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderRow>().Navigation(o => o.Lines).AutoInclude();
    }
}

/// <summary>버그 매핑: 금액을 double로, 시각을 UTC로 바꿔 저장합니다. 큰 금액의 자릿수와 시각의 오프셋을 잃습니다.</summary>
public sealed class LossyOrderDbContext(DbContextOptions options) : OrderDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<OrderRow>().Property(o => o.Discount).HasConversion(v => (double)v, v => (decimal)v);
        modelBuilder.Entity<OrderRow>().Property(o => o.CreatedAt).HasConversion(v => v.UtcDateTime, v => new DateTimeOffset(v, TimeSpan.Zero));
        modelBuilder.Entity<LineRow>().Property(l => l.UnitPrice).HasConversion(v => (double)v, v => (decimal)v);
    }
}

/// <summary>EF Core 주문 저장소입니다(BR-030).</summary>
public sealed class EfOrderRepository(OrderDbContext db) : IOrderRepository
{
    public async Task SaveAsync(OrderSnapshot order, CancellationToken ct = default)
    {
        var row = await db.Orders.FindAsync([order.Id], ct);
        if (row is null)
        {
            row = new OrderRow { Id = order.Id };
            db.Orders.Add(row);
        }
        row.Currency = order.Discount.Currency;
        row.Discount = order.Discount.Amount;
        row.TaxRate = order.TaxRate;
        row.CreatedAt = order.CreatedAt;
        row.State = order.State;
        row.WasPaid = order.WasPaid;
        row.Lines = [.. order.Lines.Select((l, i) => new LineRow { Position = i, Sku = l.Sku.Code, UnitPrice = l.UnitPrice.Amount, Quantity = l.Quantity.Value })];
        await db.SaveChangesAsync(ct);
        db.ChangeTracker.Clear();
    }

    public async Task<OrderSnapshot?> FindAsync(Guid id, CancellationToken ct = default)
    {
        var row = await db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id, ct);
        return row is null ? null : new OrderSnapshot(
            row.Id,
            [.. row.Lines.OrderBy(l => l.Position).Select(l => new OrderLine(Sku.Parse(l.Sku), Money.Of(row.Currency, l.UnitPrice), Quantity.Of(l.Quantity)))],
            Money.Of(row.Currency, row.Discount), row.TaxRate, row.CreatedAt, row.State, row.WasPaid);
    }
}
