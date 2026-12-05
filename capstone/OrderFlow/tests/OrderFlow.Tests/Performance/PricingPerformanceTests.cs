using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Domain;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Performance;

/// <summary>시간을 재는 테스트끼리 CPU를 다투지 않게 묶습니다.</summary>
[Property("Chapter", "C34"), NotInParallel("Timing")]
public class PricingPerformanceTests
{
    /// <summary>라인 n개 주문과 소계 이하의 할인입니다.</summary>
    static Gen<(OrderLine[] Lines, Money Discount)> Orders(int n) =>
        DomainGen.Line("KRW").Array[n].Select(Gen.Int[0, 100_000], (lines, c) => (lines, Money.Of("KRW", Math.Min(c / 100m, Pricing.Subtotal(lines).Amount))));

    // <snippet id="C34-faster">
    [Test, Property("Objective", "C34-O2")]
    public void New_allocation_is_faster_and_gives_the_same_shares()
    {
        // Faster는 같은 입력으로 두 구현을 번갈아 재고, 결과가 같은지도 확인합니다. 최적화가 답을 바꾸지 않았다는 증거입니다.
        Orders(2_000).Faster(
            o => Pricing.Allocate(o.Discount, o.Lines),
            o => LegacyAllocation.Allocate(o.Discount, o.Lines),
            equal: (a, b) => a.SequenceEqual(b), threads: 1, writeLine: Out.WriteLine);
    }
    // </snippet>

    // <snippet id="C34-bigo">
    [Test, Property("Objective", "C34-O2"), Property("Rule", "BR-053")]
    public async Task Pricing_grows_no_faster_than_n_log_n()
    {
        // 라인 수를 두 배씩 늘리며 시간을 재고 복잡도 등급을 맞춥니다. 이전 구현으로 되돌리면 Quadratic이 나와 실패합니다.
        var grade = Check.BigO([1_000, 2_000, 4_000, 8_000], Orders, o => Pricing.Quote(o.Lines, o.Discount, 0.1m), iter: 20);
        Out.WriteLine("Pricing.Quote: " + grade);
        await Assert.That(grade is BigO.Quadratic or BigO.Cubic or BigO.Quartic or BigO.Exponential).IsFalse();
    }
    // </snippet>
}
