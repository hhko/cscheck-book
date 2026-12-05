using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Domain;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Performance;

/// <summary>시간을 재는 테스트끼리 CPU를 다투지 않게 묶고, 전체 실행(test.ps1)에서는 다른 테스트가 끝난 뒤 하나씩 돌립니다(D-023).</summary>
[Property("Chapter", "C34"), Category("Timing"), NotInParallel("Timing")]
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
    [Test, Property("Objective", "C34-O2")]
    public async Task Pricing_time_does_not_grow_quadratically()
    {
        // 라인 수를 늘리며 시간을 재고 복잡도 등급을 맞춥니다. 이전 O(n²) 배분으로 되돌리면 Quadratic이 나와 실패합니다.
        // 시간으로는 Linear와 Linearithmic을 가르지 못합니다(정렬 구현도 Linear로, 선택 구현도 가끔 Linearithmic으로 나옵니다).
        // BR-053(선형 이하)은 비교 횟수를 세는 AllocationWorkTests가 확인합니다(D-028).
        var grade = Check.BigO([1_000, 2_000, 4_000, 8_000], Orders, o => Pricing.Quote(o.Lines, o.Discount, 0.1m), iter: 20);
        Out.WriteLine("Pricing.Quote: " + grade);
        await Assert.That(grade is BigO.Quadratic or BigO.Cubic or BigO.Quartic or BigO.Exponential).IsFalse();
    }
    // </snippet>
}
