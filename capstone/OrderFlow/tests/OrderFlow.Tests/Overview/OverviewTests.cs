using System.Reflection;
using CsCheck;
using OrderFlow.Application;
using OrderFlow.Domain;
using OrderFlow.Infrastructure;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Overview;

[Property("Chapter", "C30")]
public class OverviewTests
{
    static string[] OrderFlowReferences(Assembly a) =>
        [.. a.GetReferencedAssemblies().Select(n => n.Name ?? "").Where(n => n.StartsWith("OrderFlow.", StringComparison.Ordinal)).Order(StringComparer.Ordinal)];

    // <snippet id="C30-layers">
    [Test, Property("Objective", "C30-O1")]
    public async Task Layers_depend_only_downward()
    {
        // 의존 방향: Domain ← Application ← Infrastructure ← Api. 아래 계층은 위 계층을 모릅니다.
        await Assert.That(OrderFlowReferences(typeof(Money).Assembly)).IsEmpty();
        await Assert.That(OrderFlowReferences(typeof(OrderService).Assembly)).IsEquivalentTo(["OrderFlow.Domain"]);
        await Assert.That(OrderFlowReferences(typeof(OrderJson).Assembly).Except(["OrderFlow.Domain", "OrderFlow.Application"])).IsEmpty();
    }
    // </snippet>

    [Test, Property("Objective", "C30-O1")]
    public async Task Rule_book_assigns_every_rule_to_one_chapter()
    {
        var rules = OrderFlowRoot.Rules();
        await Assert.That(rules.Count).IsEqualTo(26);
        await Assert.That(rules.Select(r => r.Id).Distinct().Count()).IsEqualTo(rules.Count);
        await Assert.That(rules.All(r => r.Chapter is "C31" or "C32" or "C33" or "C34")).IsTrue();
    }

    // <snippet id="C30-strategy">
    [Test, Property("Objective", "C30-O2")]
    public async Task Strategy_table_covers_every_rule()
    {
        // 규칙서와 전략 표가 어긋나면 실패합니다. 규칙을 더하면 기법부터 정하게 됩니다.
        var ids = OrderFlowRoot.Rules().Select(r => r.Id).Order(StringComparer.Ordinal).ToArray();
        await Assert.That(TestStrategy.Techniques.Keys.Order(StringComparer.Ordinal).ToArray()).IsEquivalentTo(ids);
    }
    // </snippet>

    [Test, Property("Objective", "C30-O3")]
    public void Generators_make_only_valid_domain_values()
    {
        // 생성기는 도메인 규칙을 지키는 값만 만듭니다. 생성 중 예외가 나면 생성기 버그입니다.
        DomainGen.QuoteInput.Sample(q => q.Lines.Length is >= 1 and <= 8 && q.Lines.All(l => l.UnitPrice.Currency == q.Discount.Currency));
    }

    // <snippet id="C30-distribution">
    [Test, Property("Objective", "C30-O3")]
    public async Task Frequency_makes_the_edges_common()
    {
        // Gen.Frequency 가중치대로 경계 값이 나오는지 잽니다. 수량 990~999는 약 10%, 1은 약 18%(1~10 구간 포함)입니다.
        int high = 0, one = 0, all = 0;
        DomainGen.Quantity.Sample(q =>
        {
            all++;
            if (q.Value >= 990) high++;
            if (q.Value == 1) one++;
        }, iter: 10_000, threads: 1);
        await Assert.That(high / (double)all).IsBetween(0.07, 0.13);
        await Assert.That(one / (double)all).IsBetween(0.14, 0.22);
    }
    // </snippet>

    [Test, Property("Objective", "C30-O4")]
    public async Task Ci_plan_has_fast_nightly_and_replay_jobs()
    {
        // 빠른 스위트는 기본 반복, 야간은 CsCheck_Time, 재현은 CsCheck_Seed로 같은 테스트를 다르게 돌립니다.
        var ci = OrderFlowRoot.Read("ci", "orderflow.yml");
        await Assert.That(ci).Contains("  fast:");
        await Assert.That(ci).Contains("  nightly:");
        await Assert.That(ci).Contains("CsCheck_Time:");
        await Assert.That(ci).Contains("CsCheck_Seed:");
        if (Environment.GetEnvironmentVariable("CsCheck_Iter") is null && Environment.GetEnvironmentVariable("CsCheck_Time") is null)
            await Assert.That(Check.Iter).IsEqualTo(100L);
    }
}
