using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Domain;
using OrderFlow.Testing;
using OrderFlow.Tests.Performance;

namespace OrderFlow.Tests.Domain;

/// <summary>
/// BR-053: 가격 계산 시간은 라인 수에 대해 선형 이하로 늘어납니다(D-028).
/// 소계, 내림 배분, 세금은 라인마다 한 번 도는 반복이고, 선형을 넘을 수 있는 단계는 남은 센트를 받을 라인을 고르는 것뿐입니다.
/// 그 단계의 비용(라인끼리 비교한 횟수)을 셉니다. 실행 시간은 decimal 나눗셈 같은 선형 작업이 대부분이라 n과 n log n을 가르지 못합니다.
/// </summary>
[Property("Chapter", "C34")]
public class AllocationWorkTests
{
    /// <summary>라인당 비교 상한입니다. 선택은 평균 약 2번(실측 최대 4.5), 정렬은 4,000라인에서 12번 안팎입니다.</summary>
    const long PerLine = 8;

    /// <summary>라인 수를 1~4,096에 고루 퍼뜨리고, 금액이 몇 가지뿐이라 나머지 동점이 많은 주문을 절반 섞습니다.</summary>
    static readonly Gen<(OrderLine[] Lines, Money Discount)> Orders =
        Gen.Int[0, 12].SelectMany(k => Gen.Int[1, 1 << k])
            .SelectMany(n => Gen.Frequency(
                (1, DomainGen.Line("KRW")),
                (1, Gen.Select(DomainGen.Sku, Gen.Int[1, 3], DomainGen.Quantity, (s, p, q) => new OrderLine(s, Money.Of("KRW", p), q)))).Array[n])
            .Select(Gen.Int[0, 100_000], (lines, c) => (lines, Money.Of("KRW", Math.Min(c / 100m, Pricing.Subtotal(lines).Amount))));

    /// <summary>내림 배분 뒤 남는 센트 수입니다(BR-012 정의를 그대로 계산).</summary>
    static long Leftover(Money discount, OrderLine[] lines)
    {
        var subtotal = lines.Sum(l => l.Amount.Amount);
        if (subtotal == 0m) return 0;
        var cents = (long)(discount.Amount * 100);
        return cents - lines.Sum(l => (long)decimal.Floor(cents * l.Amount.Amount / subtotal));
    }

    // <snippet id="C34-linear-work">
    [Test, Property("Objective", "C34-O2"), Property("Rule", "BR-053")]
    public void Allocation_work_grows_at_most_linearly()
    {
        // O(n)의 정의 그대로입니다: 라인당 비용이 라인 수와 무관한 상수 이하입니다. 셈이라 부하나 잡음에 흔들리지 않습니다.
        // 하한도 봅니다. 남은 센트가 없으면 고를 것이 없어 비교하지 않고, 있으면 모든 라인을 한 번은 봐야 하므로 n - 1번 이상입니다.
        // 하한이 없으면 셈을 빠뜨린 구현(비교 0번)도 상한을 통과합니다(C34 뮤턴트 스윕에서 찾은 갭).
        Orders.Sample(o =>
        {
            Pricing.Allocate(o.Discount, o.Lines, out var comparisons);
            var n = o.Lines.Length;
            return Leftover(o.Discount, o.Lines) == 0 ? comparisons == 0 : comparisons >= n - 1 && comparisons <= PerLine * n;
        });
    }
    // </snippet>

    [Test, Property("Objective", "C34-O2")]
    public async Task Sorting_breaks_the_linear_bound()
    {
        // 대조군: 정렬로 되돌리면 같은 상한을 넘고, 라인당 비교가 라인 수와 함께 늘어납니다(log n). 위 테스트가 n log n을 걸러 냅니다.
        // 비교 횟수에 Check.BigO를 써도 점 네 개로는 n과 n log n을 가끔 잘못 가르므로(실측 15번 중 1번 Linear), 상한과 증가를 직접 봅니다.
        int[] sizes = [4_000, 16_000, 64_000];
        var line = DomainGen.Line("KRW");
        var perLine = sizes.Select(n =>
        {
            SortedAllocation.Allocate(Money.Of("KRW", 1_000m), line.Array[n].Single(), out var c);
            return (double)c / n;
        }).ToArray();
        Out.WriteLine("정렬 비교/라인: " + string.Join(", ", perLine.Zip(sizes, (r, n) => $"{n}:{r:0.0}")));
        foreach (var r in perLine)
            await Assert.That(r).IsGreaterThan(PerLine);
        await Assert.That(perLine[^1] - perLine[0]).IsGreaterThan(2.0);
    }

    [Test, Property("Objective", "C34-O2")]
    public void Selection_gives_the_same_shares_as_sorting()
    {
        // 최적화가 답을 바꾸지 않았는지 정렬 구현을 오라클로 확인합니다. 동점이 많은 주문에서 선택의 경계 처리가 드러납니다.
        Orders.Sample(o => Pricing.Allocate(o.Discount, o.Lines).SequenceEqual(SortedAllocation.Allocate(o.Discount, o.Lines, out _)));
    }
}
