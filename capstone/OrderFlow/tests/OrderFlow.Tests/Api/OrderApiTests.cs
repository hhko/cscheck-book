using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CsCheck;
using Microsoft.AspNetCore.Mvc.Testing;
using OrderFlow.Api;
using OrderFlow.Domain;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Api;

[Property("Chapter", "C34")]
public class OrderApiTests
{
    /// <summary>메모리 안에서 띄운 API입니다. 테스트 전체가 함께 쓰고, 멱등 키는 실행마다 새로 만들어 서로 섞이지 않게 합니다.</summary>
    static readonly WebApplicationFactory<Program> Factory = new();
    static readonly HttpClient Client = Factory.CreateClient();

    internal static CreateOrderRequest ToRequest((OrderLine[] Lines, Money Discount, decimal TaxRate) q) =>
        new(q.Discount.Currency, [.. q.Lines.Select(l => new LineRequest(l.Sku.Code, l.UnitPrice.Amount, l.Quantity.Value))], q.Discount.Amount, q.TaxRate);

    static async Task<(HttpStatusCode Status, string Body)> Post(CreateOrderRequest request, string? key = null)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, "/orders") { Content = JsonContent.Create(request) };
        if (key is not null) message.Headers.Add("Idempotency-Key", key);
        using var response = await Client.SendAsync(message);
        return (response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    static OrderResponse Order(string body) => JsonSerializer.Deserialize<OrderResponse>(body, Web)!;

    static bool SameOrder(OrderResponse a, OrderResponse b) =>
        a.Currency == b.Currency && a.Lines.SequenceEqual(b.Lines) && a.Discount == b.Discount && a.TaxRate == b.TaxRate
        && a.Subtotal == b.Subtotal && a.AppliedDiscount == b.AppliedDiscount && a.Tax == b.Tax && a.Total == b.Total;

    // <snippet id="C34-api-round-trip">
    [Test, Property("Objective", "C34-O1"), Property("Rule", "BR-052")]
    public async Task Fetched_order_json_recreates_the_same_order()
    {
        // 생성 → 조회 → 조회한 JSON으로 다시 생성. 금액은 도메인 계산(오라클)과도 같아야 합니다.
        await DomainGen.QuoteInput.SampleAsync(async q =>
        {
            var (created, body) = await Post(ToRequest(q));
            var first = Order(body);
            var fetched = (await Client.GetFromJsonAsync<OrderResponse>($"/orders/{first.Id}", Web))!;
            var (recreated, copyBody) = await Post(new(fetched.Currency, fetched.Lines, fetched.Discount, fetched.TaxRate));
            var copy = Order(copyBody);
            return created == HttpStatusCode.Created && recreated == HttpStatusCode.Created
                && copy.Id != first.Id && SameOrder(first, fetched) && SameOrder(first, copy)
                && first.Total == Pricing.Quote(q.Lines, q.Discount, q.TaxRate).Total.Amount;
        }, iter: 50);
    }
    // </snippet>

    // <snippet id="C34-idempotency">
    [Test, Property("Objective", "C34-O1"), Property("Rule", "BR-050")]
    public async Task Same_idempotency_key_returns_the_first_order()
    {
        // 같은 키로 동시에 2~5번 보내도, 다른 내용으로 다시 보내도 처음 만든 주문 하나만 돌려줍니다.
        await Gen.Select(DomainGen.QuoteInput, DomainGen.QuoteInput, Gen.Int[2, 5]).SampleAsync(async (q, other, n) =>
        {
            var key = Guid.NewGuid().ToString("N");
            var bodies = await Task.WhenAll(Enumerable.Range(0, n).Select(_ => Post(ToRequest(q), key)));
            var retried = await Post(ToRequest(other), key);
            var ids = bodies.Append(retried).Select(r => Order(r.Body).Id).Distinct().Count();
            return ids == 1 && bodies.All(r => r.Status == HttpStatusCode.Created);
        }, iter: 30);
    }
    // </snippet>

    /// <summary>요청 하나를 망가뜨리는 방법과, 그때 오류 목록에 나와야 할 필드 이름입니다.</summary>
    static readonly (string Field, Func<CreateOrderRequest, CreateOrderRequest> Break)[] Corruptions =
    [
        ("lines[0].sku", r => r with { Lines = [r.Lines![0] with { Sku = "BAD-SKU" }, .. r.Lines[1..]] }),
        ("lines[0].quantity", r => r with { Lines = [r.Lines![0] with { Quantity = 1000 }, .. r.Lines[1..]] }),
        ("lines[0].unitPrice", r => r with { Lines = [r.Lines![0] with { UnitPrice = 1.234m }, .. r.Lines[1..]] }),
        ("taxRate", r => r with { TaxRate = 1.5m }),
        ("discount", r => r with { Discount = -1m }),
    ];

    // <snippet id="C34-validation">
    [Test, Property("Objective", "C34-O1"), Property("Rule", "BR-051")]
    public async Task Invalid_requests_list_every_broken_field()
    {
        // 올바른 요청에서 필드 1~3개를 망가뜨립니다. 400과 함께 망가뜨린 필드가 모두 오류 목록에 있어야 합니다.
        var broken = Gen.Int[1, 3].SelectMany(n => Gen.Shuffle(Corruptions, n));
        await Gen.Select(DomainGen.QuoteInput, broken).SampleAsync(async (q, corruptions) =>
        {
            var request = corruptions.Aggregate(ToRequest(q), (r, c) => c.Break(r));
            var (status, body) = await Post(request);
            var errors = JsonDocument.Parse(body).RootElement.GetProperty("errors").EnumerateObject().Select(p => p.Name).ToHashSet();
            return status == HttpStatusCode.BadRequest && corruptions.All(c => errors.Contains(c.Field));
        }, iter: 50);

        var (empty, emptyBody) = await Post(new("KRW", [], 0m, 0.1m));
        await Assert.That(empty).IsEqualTo(HttpStatusCode.BadRequest);
        await Assert.That(emptyBody).Contains("\"lines\"");
    }
    // </snippet>
}
