using CsCheck;
using CsCheckBook.Common;
using OrderFlow.Domain;
using OrderFlow.Testing;
using OrderFlow.Tests.Performance;

namespace OrderFlow.Tests.Domain;

/// <summary>
/// BR-053: 가격 계산 시간은 라인 수에 대해 선형 이하로 늘어납니다(D-028, D-030). 평균이 아니라 최악에도입니다.
/// 소계, 내림 배분, 세금은 라인마다 한 번 도는 반복이고, 선형을 넘을 수 있는 단계는 남은 센트를 받을 라인을 고르는 것뿐입니다.
/// 그 단계의 비용(라인끼리 비교한 횟수)을 셉니다. 실행 시간은 decimal 나눗셈 같은 선형 작업이 대부분이라 n과 n log n을 가르지 못합니다.
/// </summary>
[Property("Chapter", "C34")]
public class AllocationWorkTests
{
    /// <summary>
    /// 어떤 순서에서도 지켜야 하는 라인당 비교 상한입니다. 퀵셀렉트 단계(예산 4n을 넘기 직전 한 번 더 나눠 5n 미만)와 BFPRT 30n의 합입니다(<see cref="Selection"/>).
    /// 실측: 무작위 주문은 평균 약 2번(4만 표본 최대 9.3, 크기 16,000에서 10.1), 적대적 최악 순서는 12번 안팎입니다.
    /// </summary>
    const long WorstPerLine = 35;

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
        // 주문 하나에 거는 상한은 알고리즘이 증명하는 최악 상한(35)입니다. 무작위 주문도 가끔 BFPRT로 넘어가 10 안팎까지 오르므로
        // 그보다 작은 경험값을 걸면 맞는 구현이 떨어집니다. 정렬과 가르는 일은 평균을 보는 Sorting_breaks_the_linear_bound가 맡고,
        // 최악은 아래 Allocation_stays_linear_on_the_worst_order가 적대적 순서로 확인합니다.
        // 하한도 봅니다. 남은 센트가 없으면 고를 것이 없어 비교하지 않고, 있으면 모든 라인을 한 번은 봐야 하므로 n - 1번 이상입니다.
        // 하한이 없으면 셈을 빠뜨린 구현(비교 0번)도 상한을 통과합니다(C34 뮤턴트 스윕에서 찾은 갭).
        Orders.Sample(o =>
        {
            Pricing.Allocate(o.Discount, o.Lines, out var comparisons);
            var n = o.Lines.Length;
            return Leftover(o.Discount, o.Lines) == 0 ? comparisons == 0 : comparisons >= n - 1 && comparisons <= WorstPerLine * n;
        });
    }
    // </snippet>

    /// <summary>평균으로 본 지금 구현의 라인당 비교 상한입니다. 선택은 주문 5개 평균이 1.5~3.9, 정렬은 4,000라인에서도 12.7 이상입니다(40번 실측).</summary>
    const double MeanPerLine = 6;

    [Test, Property("Objective", "C34-O2"), Property("Rule", "BR-053")]
    public async Task Sorting_breaks_the_linear_bound()
    {
        // 같은 주문을 정렬(대조군)과 지금 구현(선택)으로 고르고 라인당 비교를 크기별로 잽니다.
        // 주문 하나의 선택 비용은 퀵셀렉트 예산을 넘어 BFPRT로 바뀌면 10 안팎까지 튀므로(주문 하나에 거는 상한은 증명된 35뿐입니다),
        // 크기마다 주문 5개의 평균을 봅니다. 평균은 튀는 주문 하나에 흔들리지 않습니다(40번 실측: 선택 최대 3.9, 정렬 ÷ 선택 최소 3.95).
        // 비교 횟수에 Check.BigO를 써도 점 네 개로는 n과 n log n을 가끔 잘못 가르므로(실측 15번 중 1번 Linear), 증가를 직접 봅니다.
        const int orders = 5;
        int[] sizes = [4_000, 16_000, 64_000];
        var line = DomainGen.Line("KRW");
        var discount = Money.Of("KRW", 1_000m);
        var measured = sizes.Select(n =>
        {
            double sorted = 0, selected = 0;
            foreach (var lines in line.Array[n].Array[orders].Single())
            {
                SortedAllocation.Allocate(discount, lines, out var bySort);
                Pricing.Allocate(discount, lines, out var bySelection);
                sorted += (double)bySort / n;
                selected += (double)bySelection / n;
            }
            return (Sorted: sorted / orders, Selected: selected / orders);
        }).ToArray();
        Out.WriteLine("평균 비교/라인(정렬, 선택): " + string.Join(", ", measured.Zip(sizes, (m, n) => $"{n}:{m.Sorted:0.0}, {m.Selected:0.0}")));
        foreach (var (sorted, selected) in measured)
        {
            // 지금 구현은 어느 크기에서도 라인당 평균 6번 미만입니다. 정렬로 되돌리면 가장 작은 크기에서도 넘습니다.
            await Assert.That(selected).IsLessThan(MeanPerLine);
            // 같은 주문에서 정렬은 선택보다 3배 넘게 비교합니다.
            await Assert.That(sorted).IsGreaterThan(3 * selected);
        }
        // 정렬의 라인당 비교는 라인 수와 함께 늘어납니다(log n). 어떤 상수로도 묶이지 않으므로 선형이 아닙니다.
        await Assert.That(measured[^1].Sorted - measured[0].Sorted).IsGreaterThan(2.0);
    }

    [Test, Property("Objective", "C34-O2")]
    public void Selection_gives_the_same_shares_as_sorting()
    {
        // 최적화가 답을 바꾸지 않았는지 정렬 구현을 오라클로 확인합니다. 동점이 많은 주문에서 선택의 경계 처리가 드러납니다.
        Orders.Sample(o => Pricing.Allocate(o.Discount, o.Lines).SequenceEqual(SortedAllocation.Allocate(o.Discount, o.Lines, out _)));
    }

    /// <summary>적대적 비교자로 선택을 돌려, 그 선택이 가장 많이 비교하게 되는 순위와 그때의 비교 수를 얻습니다.</summary>
    static (int[] Ranks, long Comparisons) Attack(Action<int[], int, Func<int, int, int>> select, int n)
    {
        var adversary = new Adversary(n);
        select([.. Enumerable.Range(0, n)], n / 2, adversary.Compare);
        return (adversary.Ranks(), adversary.Comparisons);
    }

    /// <summary>순위대로 SKU가 정렬되는, 나머지와 금액이 모두 같은 주문입니다. 남은 센트 n/2개를 받을 라인은 SKU 순서로만 정해집니다.</summary>
    static (OrderLine[] Lines, Money Discount) OrderFor(int[] ranks)
    {
        const string digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        static string Code(int rank)
        {
            var chars = new char[8];
            for (var i = 7; i >= 0; i--, rank /= digits.Length) chars[i] = digits[rank % digits.Length];
            return new string(chars);
        }
        OrderLine[] lines = [.. ranks.Select(r => new OrderLine(Sku.Parse(Code(r)), Money.Of("KRW", 1m), Quantity.Of(1)))];
        return (lines, Money.Of("KRW", ranks.Length / 2 / 100m));
    }

    // <snippet id="C34-worst-case">
    [Test, Property("Objective", "C34-O2"), Property("Rule", "BR-053")]
    public async Task Allocation_stays_linear_on_the_worst_order()
    {
        // 평균만 보면 나쁜 순서를 놓칩니다. 적대적 비교자가 찾은 최악의 순서를 SKU로 만든 실제 주문에서도 라인당 35번 이하여야 합니다.
        foreach (var n in new[] { 500, 2_000, 8_000 })
        {
            var (ranks, attacked) = Attack(Selection.SelectFirst, n);
            var (lines, discount) = OrderFor(ranks);
            var shares = Pricing.Allocate(discount, lines, out var comparisons);
            Out.WriteLine($"n={n}: 최악 순서 비교/라인 {(double)comparisons / n:0.0}");
            // 같은 알고리즘이 같은 답을 받으므로 공격 때와 비교 수가 정확히 같습니다. 최악을 실제 입력으로 재현했다는 뜻입니다.
            await Assert.That(comparisons).IsEqualTo(attacked);
            await Assert.That(comparisons).IsLessThanOrEqualTo(WorstPerLine * n);
            // 결과도 맞아야 합니다(BFPRT 경로의 정확성): SKU 순위가 앞선 n/2 라인이 1센트씩 받습니다.
            await Assert.That(ranks.Zip(shares).All(p => p.Second.Amount == (p.First < n / 2 ? 0.01m : 0m))).IsTrue();
        }
    }
    // </snippet>

    [Test, Property("Objective", "C34-O2")]
    public async Task The_worst_order_makes_middle_pivot_selection_quadratic()
    {
        // 대조군: D-028의 퀵셀렉트는 같은 공격에서 라인당 비교가 라인 수에 비례해 늘어납니다(이차). 위 테스트가 이것을 걸러 냅니다.
        var perLine = new[] { 500, 2_000 }.Select(n => (double)Attack(MiddlePivotSelection.SelectFirst, n).Comparisons / n).ToArray();
        Out.WriteLine($"가운데 피벗 최악 비교/라인: 500:{perLine[0]:0.0}, 2000:{perLine[1]:0.0}");
        await Assert.That(perLine[0]).IsGreaterThan(WorstPerLine);
        await Assert.That(perLine[1] / perLine[0]).IsGreaterThan(3.0);
    }

    [Test, Property("Objective", "C34-O2")]
    public void Selection_picks_the_first_items_for_any_order_and_count()
    {
        // 값이 자주 겹치는 임의 순서와 임의 개수에서 고른 집합이 정렬 결과와 같아야 합니다. BFPRT 경로는 최악 순서 테스트와 피벗 테스트가 확인합니다.
        Gen.Int[0, 50].Array[1, 400].Select(Gen.Int[0, 400], (values, c) => (values, count: Math.Min(c, values.Length))).Sample(x =>
        {
            int Before(int i, int j) => x.values[i] != x.values[j] ? x.values[i].CompareTo(x.values[j]) : i.CompareTo(j);
            int[] items = [.. Enumerable.Range(0, x.values.Length)];
            Selection.SelectFirst(items, x.count, Before);
            int[] expected = [.. Enumerable.Range(0, x.values.Length).OrderBy(i => x.values[i]).ThenBy(i => i).Take(x.count).Order()];
            return items.Take(x.count).Order().SequenceEqual(expected);
        });
    }

    [Test, Property("Objective", "C34-O2")]
    public async Task Nothing_to_choose_costs_no_comparisons()
    {
        // 남은 센트가 없거나(0개) 모두가 받으면(전부) 고를 것이 없습니다. 비교하지 않고 순서도 건드리지 않습니다.
        foreach (var count in new[] { -1, 0, 7, 8 })
        {
            long compared = 0;
            int[] items = [6, 2, 5, 0, 3, 1, 4];
            Selection.SelectFirst(items, count, (i, j) => { compared++; return i.CompareTo(j); });
            await Assert.That(compared).IsEqualTo(0L);
            await Assert.That(items.SequenceEqual([6, 2, 5, 0, 3, 1, 4])).IsTrue();
        }
    }

    // <snippet id="C34-median-of-medians">
    [Test, Property("Objective", "C34-O2"), Property("Rule", "BR-053")]
    public void Median_of_medians_leaves_enough_on_each_side()
    {
        // 최악 선형의 근거입니다. 묶음이 g개면 피벗 앞에 3⌈g/2⌉ - 1개, 뒤에 3(⌊g/2⌋ + 1) - 1개 이상이 남아야 합니다.
        // 그래야 나눈 뒤 남는 쪽이 7/10 남짓으로 줄어 BFPRT 비교가 30n을 넘지 않습니다. 묶음 정렬이나 중앙값 선택을 빼면 깨집니다.
        Gen.Int[1, 60].SelectMany(g => Gen.Int[0, 1_000].Array[5 * g]).Sample(values =>
        {
            var (n, g) = (values.Length, values.Length / 5);
            int Before(int i, int j) => values[i] != values[j] ? values[i].CompareTo(values[j]) : i.CompareTo(j);
            int[] items = [.. Enumerable.Range(0, n)];
            var pivot = items[Selection.MedianOfMedians(items, 0, n - 1, Before)];
            var ahead = Enumerable.Range(0, n).Count(i => Before(i, pivot) < 0);
            return items.Order().SequenceEqual(Enumerable.Range(0, n))
                && ahead >= 3 * ((g + 1) / 2) - 1
                && n - 1 - ahead >= 3 * (g / 2 + 1) - 1;
        });
    }
    // </snippet>

    [Test, Property("Objective", "C34-O2")]
    public async Task Random_orders_finish_on_the_quick_path()
    {
        // BFPRT는 나쁜 순서를 막는 보험입니다. 무작위 순서는 퀵셀렉트로 끝나 라인당 평균 3번 남짓 비교합니다(실측 3.1~3.6).
        // 처음부터 BFPRT를 타면 결과와 선형은 같지만 평균 7.5번 안팎으로 두 배가 넘습니다(실측 7.2~7.8).
        const int n = 2_000, runs = 100;
        var orders = Gen.Int[0, 1_000_000].Array[n].Select(Gen.Int[1, n - 1]).Array[runs].Single();
        var perLine = orders.Average(o =>
        {
            var (values, count) = o;
            long compared = 0;
            Selection.SelectFirst([.. Enumerable.Range(0, n)], count, (i, j) =>
            {
                compared++;
                return values[i] != values[j] ? values[i].CompareTo(values[j]) : i.CompareTo(j);
            });
            return (double)compared / n;
        });
        Out.WriteLine($"무작위 순서 평균 비교/라인: {perLine:0.00}");
        await Assert.That(perLine).IsLessThan(5.0);
    }
}
