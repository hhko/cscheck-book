using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Domain;
using OrderFlow.Testing;
using OrderFlow.Tests.Overview;

namespace OrderFlow.Tests.Regression;

[Property("Chapter", "C34")]
public class PromotedCounterexampleTests
{
    /// <summary>한때의 버그: 세금을 일반 반올림(0에서 멀리)으로 계산했습니다.</summary>
    static decimal TaxAwayFromZero(decimal amount, decimal rate) => decimal.Round(amount * rate, 2, MidpointRounding.AwayFromZero);

    static bool SameTax(decimal amount, decimal rate) => TaxAwayFromZero(amount, rate) == Pricing.Tax(Money.Of("USD", amount), rate).Amount;

    // <snippet id="C34-replay">
    [Test, Property("Objective", "C34-O3")]
    public async Task Ci_failure_replays_from_its_seed()
    {
        // 1. CI 로그의 실패: 시드와 축소된 반례가 메시지에 있습니다. 반올림 방식이 갈리는 입력은 표본당 약 2%라 반복을 늘립니다.
        var ci = ShouldFail.With(() => Gen.Select(DomainGen.Amount, DomainGen.TaxRate).Sample(SameTax, iter: 10_000));
        // 2. 재현: 시드를 seed:(또는 환경변수 CsCheck_Seed)로 넘기면 한 번 실행으로 같은 반례가 나옵니다.
        var seed = ShouldFail.SeedOf(ci);
        var local = ShouldFail.With(() => Gen.Select(DomainGen.Amount, DomainGen.TaxRate).Sample(SameTax, seed: seed, iter: 1));
        await Assert.That(local.Message.TrimEnd().Split('\n')[^1]).IsEqualTo(ci.Message.TrimEnd().Split('\n')[^1]);
    }
    // </snippet>

    // <snippet id="C34-promoted">
    /// <summary>3. 승격: 축소된 반례를 값 그대로 예제 테스트로 남깁니다. 생성기를 바꿔도 이 경우는 계속 검사됩니다.</summary>
    [Test, Property("Objective", "C34-O3")]
    [Arguments("0.25", "0.1", "0.02")]
    [Arguments("0.35", "0.1", "0.04")]
    [Arguments("0.15", "0.1", "0.02")]
    [Arguments("0.01", "0.5", "0.00")]
    public async Task Promoted_tax_counterexamples(string amount, string rate, string expected)
    {
        var tax = Pricing.Tax(Money.Of("USD", decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture)), decimal.Parse(rate, System.Globalization.CultureInfo.InvariantCulture));
        await Assert.That(tax.Amount).IsEqualTo(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture));
    }

    [Test, Property("Objective", "C34-O3")]
    public async Task Promoted_allocation_counterexample()
    {
        // C31의 "라인마다 반올림" 구현이 축소된 반례: 같은 금액 라인 셋에 1센트 할인. 센트는 정확히 한 라인에만 갑니다.
        OrderLine line = new(Sku.Parse("AAAA0001"), Money.Of("KRW", 1m), Quantity.Of(1));
        var shares = Pricing.Allocate(Money.Of("KRW", 0.01m), [line, line, line]);
        await Assert.That(shares.Select(s => s.Amount)).IsEquivalentTo([0.01m, 0m, 0m]);
    }
    // </snippet>

    [Test, Property("Objective", "C34-O3")]
    public async Task Runbook_lists_the_replay_steps()
    {
        var runbook = OrderFlowRoot.Read("docs", "runbook.md");
        foreach (var step in new[] { "CsCheck_Seed", "CsCheck_Time", "승격", "Regression/" })
            await Assert.That(runbook).Contains(step);
    }
}
