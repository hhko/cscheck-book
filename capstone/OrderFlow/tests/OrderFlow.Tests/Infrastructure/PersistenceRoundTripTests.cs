using CsCheck;
using CsCheckBook.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Application;
using OrderFlow.Infrastructure;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Infrastructure;

[Property("Chapter", "C32")]
public class PersistenceRoundTripTests
{
    // <snippet id="C32-json">
    [Test, Property("Objective", "C32-O4"), Property("Rule", "BR-030")]
    public void Json_round_trip_keeps_amounts_quantities_and_time()
    {
        // 왕복: 쓰고 다시 읽으면 같은 값이어야 합니다. 시각은 오프셋까지 같아야 합니다(EqualsExact).
        OrderGen.Any.Sample(o => OrderJson.Deserialize(OrderJson.Serialize(o)).SameAs(o));
    }
    // </snippet>

    /// <summary>주문마다 새 메모리 SQLite 데이터베이스에 저장하고 다시 읽습니다.</summary>
    static async Task<OrderSnapshot?> SaveAndLoad(OrderSnapshot order, Func<DbContextOptions, OrderDbContext> create)
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();
        await using var db = create(new DbContextOptionsBuilder().UseSqlite(connection).Options);
        await db.Database.EnsureCreatedAsync();
        var repository = new EfOrderRepository(db);
        await repository.SaveAsync(order);
        return await repository.FindAsync(order.Id);
    }

    // <snippet id="C32-sqlite">
    [Test, Property("Objective", "C32-O4"), Property("Rule", "BR-030")]
    public async Task Sqlite_round_trip_keeps_amounts_quantities_and_time()
    {
        await OrderGen.Any.SampleAsync(async o => (await SaveAndLoad(o, options => new OrderDbContext(options)))?.SameAs(o) == true);
    }

    [Test, Property("Objective", "C32-O4")]
    public async Task Double_columns_lose_digits_of_large_amounts()
    {
        // 금액을 double로 저장하면 유효 숫자 15자리를 넘는 금액이 바뀝니다. 오프셋 문제를 빼려고 UTC 시각만 씁니다.
        var e = await ShouldFail.WithAsync(() => OrderGen.Snapshot(OrderGen.WideAmount, OrderGen.UtcTime)
            .SampleAsync(async o => (await SaveAndLoad(o, options => new LossyOrderDbContext(options)))?.SameAs(o) == true));
        await Assert.That(e.Message).Contains("to reproduce");
    }

    [Test, Property("Objective", "C32-O4")]
    public async Task Utc_columns_lose_the_offset()
    {
        // 시각을 UTC DateTime으로 저장하면 같은 순간이지만 오프셋을 잃습니다. 금액 문제를 빼려고 15자리 이하 금액만 씁니다.
        var e = await ShouldFail.WithAsync(() => OrderGen.Snapshot(DomainGen.Amount, Gen.DateTimeOffset)
            .SampleAsync(async o => (await SaveAndLoad(o, options => new LossyOrderDbContext(options)))?.SameAs(o) == true));
        await Assert.That(e.Message).Contains("to reproduce");
    }
    // </snippet>
}
