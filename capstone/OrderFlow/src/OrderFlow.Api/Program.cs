using System.Collections.Concurrent;
using OrderFlow.Api;
using OrderFlow.Application;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<OrderService>();
builder.Services.AddSingleton<ConcurrentDictionary<string, Lazy<Guid>>>();
var app = builder.Build();

app.MapGet("/health", () => Results.Ok("ok"));

// BR-050: 같은 멱등 키로 다시 보낸 요청은 처음 만든 주문을 돌려줍니다. BR-051: 잘못된 요청은 400과 문제 필드 목록입니다.
app.MapPost("/orders", (CreateOrderRequest request, HttpRequest http, OrderService orders, ConcurrentDictionary<string, Lazy<Guid>> keys) =>
{
    Dictionary<string, string[]> errors = [];
    if (RequestValidation.Validate(request, errors) is not { } valid) return Results.ValidationProblem(errors);
    var create = () => orders.Create(valid.Lines, valid.Discount, valid.TaxRate);
    var id = http.Headers.TryGetValue("Idempotency-Key", out var key) && key.ToString() is { Length: > 0 } k
        ? keys.GetOrAdd(k, _ => new(create)).Value
        : create();
    return Results.Created($"/orders/{id}", OrderResponse.From(orders.Get(id)));
});

app.MapGet("/orders/{id:guid}", (Guid id, OrderService orders) =>
{
    try
    {
        return Results.Ok(OrderResponse.From(orders.Get(id)));
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
});

app.Run();

/// <summary>WebApplicationFactory&lt;Program&gt;가 진입점을 찾도록 공개한다.</summary>
public partial class Program;
