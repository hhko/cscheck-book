using CsCheck;
using OrderFlow.Domain;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Domain;

/// <summary>
/// C34 회고: mutation/sweep.ps1이 C31 도메인 테스트로 가격 엔진 뮤턴트를 돌렸을 때 살아남은 것을 잡으려고 더한 테스트입니다.
/// 무엇이 살아남았고 왜인지는 docs/retrospective.md에 있습니다.
/// </summary>
[Property("Chapter", "C34")]
public class PricingGapTests
{
    static readonly OrderLine[] OneLine = [new(Sku.Parse("GAPS0001"), Money.Of("KRW", 10m), Quantity.Of(1))];

    static bool Rejects(Action make, string field)
    {
        try
        {
            make();
            return false;
        }
        catch (DomainException e)
        {
            return e.Field == field;
        }
    }

    // <snippet id="C34-guards">
    [Test, Property("Objective", "C34-O4")]
    public async Task Pricing_guards_its_own_inputs()
    {
        // 생존: Quote.cond2, operand1, operand2, boundary2. API가 먼저 막으므로 도메인 검사는 아무 테스트도 시험하지 않았습니다.
        Gen.Frequency((4, Gen.Int[-2_000, 2_000].Select(p => p / 1000m)), (1, Gen.OneOf(0m, 1m))).Sample(rate =>
            Rejects(() => Pricing.Quote(OneLine, Money.Zero("KRW"), rate), "taxRate") == rate is < 0m or > 1m);
        // 생존: Quote.cond4. 음수 할인도 마찬가지입니다.
        Gen.Int[-1_000, 1_000].Sample(c =>
            Rejects(() => Pricing.Quote(OneLine, Money.Of("KRW", c / 100m), 0.1m), "discount") == c < 0);
        // 생존: Subtotal.cond2. 검사를 지워도 빈 배열에서 다른 예외가 나므로, 어떤 필드 오류인지까지 확인해야 잡힙니다.
        await Assert.That(Rejects(() => Pricing.Subtotal([]), "lines")).IsTrue();
    }
    // </snippet>

    [Test, Property("Objective", "C34-O4")]
    public void Free_items_get_no_discount()
    {
        // 생존: Allocate.cond2. 생성기의 금액이 0.01 이상이라 소계 0을 만든 적이 없습니다. 0원 상품만 있는 주문입니다.
        Gen.Select(DomainGen.Sku, DomainGen.Quantity, (s, q) => new OrderLine(s, Money.Zero("KRW"), q)).Array[1, 5].Sample(lines =>
        {
            var quote = Pricing.Quote(lines, Money.Of("KRW", 5m), 0.1m);
            return quote.Total.Amount == 0m && quote.Allocations.All(a => a.Amount == 0m);
        });
    }

    /// <summary>라인 순서대로 쓴 몫입니다. 순서를 보지 않는 비교(IsEquivalentTo)로는 어느 라인이 받았는지 가리지 못합니다.</summary>
    static string Shares(decimal discount, params OrderLine[] lines) =>
        string.Join(" ", Pricing.Allocate(Money.Of("KRW", discount), lines).Select(m => m.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)));

    static OrderLine Line(string sku, decimal price, int quantity) => new(Sku.Parse(sku), Money.Of("KRW", price), Quantity.Of(quantity));

    // <snippet id="C34-tie-break">
    [Test, Property("Objective", "C34-O4")]
    public async Task Tie_break_policy_is_pinned()
    {
        // 생존: Allocate.sibling5~7. 나머지가 같을 때의 순서는 문서에 적힌 정책인데 고정한 테스트가 없었습니다.
        // 고정 해시(C31) 입력에는 동점이 없어서 해시로도 잡히지 않았습니다. 라인 순서를 바꿔도 같은 라인이 받아야 합니다.
        // 금액이 큰 라인 먼저: 1.00과 3.00에 2센트면 정확한 몫은 0.5, 1.5센트로 나머지가 같습니다.
        await Assert.That(Shares(0.02m, Line("AAAA0001", 1m, 1), Line("BBBB0001", 3m, 1))).IsEqualTo("0.00 0.02");
        await Assert.That(Shares(0.02m, Line("BBBB0001", 3m, 1), Line("AAAA0001", 1m, 1))).IsEqualTo("0.02 0.00");
        // 금액도 같으면 SKU 순.
        await Assert.That(Shares(0.01m, Line("BBBB0001", 1m, 1), Line("AAAA0001", 1m, 1))).IsEqualTo("0.00 0.01");
        // SKU도 같으면 수량이 적은 라인 먼저(2.00 × 1과 1.00 × 2).
        await Assert.That(Shares(0.01m, Line("AAAA0001", 1m, 2), Line("AAAA0001", 2m, 1))).IsEqualTo("0.00 0.01");
    }
    // </snippet>

    [Test, Property("Objective", "C34-O4")]
    public void Identical_lines_take_leftover_cents_in_line_order()
    {
        // 생존(선택 구현): Allocate.cond13, swap8. 나머지, 금액, SKU, 수량이 모두 같으면 앞 라인이 먼저 받습니다.
        // 같은 라인만 있는 주문이면 몫이 라인 순서대로 줄지 않아야 합니다(앞쪽이 1센트씩 더 받음).
        Gen.Select(DomainGen.Line("KRW"), Gen.Int[2, 40], Gen.Int[1, 10_000], (line, n, c) => (Lines: Enumerable.Repeat(line, n).ToArray(), Cents: c))
            .Sample(o =>
            {
                var discount = Money.Of("KRW", Math.Min(o.Cents / 100m, Pricing.Subtotal(o.Lines).Amount));
                var shares = Pricing.Allocate(discount, o.Lines);
                return shares.Zip(shares.Skip(1)).All(p => p.First.Amount >= p.Second.Amount);
            });
    }
}
