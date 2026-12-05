namespace OrderFlow.Domain;

/// <summary>
/// BR-053: 앞선 몇 개를 고르는 선택입니다. 최악에도 비교가 라인 수에 선형입니다(D-030).
/// 평소에는 구간 가운데를 피벗으로 쓰는 퀵셀렉트로 빠르게 고르고(무작위 입력에서 비교 약 2n), 나누는 비교가 4n을 넘으면
/// 나머지를 중앙값의 중앙값(BFPRT) 피벗으로 고릅니다. 퀵셀렉트는 나쁜 순서에서 이차가 되지만, 4n 뒤에는 BFPRT가 구간을 매번
/// 7/10 이하로 줄입니다. BFPRT 비교는 T(n) ≤ 3n + T(n/5) + T(7n/10)이라 30n 이하입니다. 퀵셀렉트 단계는 예산을 넘기 직전에
/// 한 번 더 나눌 수 있어 5n 미만이므로, 전체는 35n 남짓입니다.
/// </summary>
public static class Selection
{
    /// <summary>퀵셀렉트에 허용하는 비교 수(구간 크기의 배수)입니다. 무작위 입력은 거의 넘지 않습니다.</summary>
    public const int QuickBudget = 4;

    /// <summary>
    /// items의 앞 count개가 순서 before로 가장 앞선 count개가 되게 재배치합니다(그 안의 순서는 정하지 않습니다).
    /// before(i, j)가 음수면 i가 j보다 앞섭니다. 전순서여야 합니다.
    /// </summary>
    public static void SelectFirst(int[] items, int count, Func<int, int, int> before)
    {
        if (count <= 0 || count >= items.Length) return;
        Select(items, 0, items.Length - 1, count, before, guaranteed: false);
    }

    /// <summary>items[lo..hi]를 재배치해 k 자리에 k번째 원소를 두고, 그 앞은 모두 그보다 앞서게 합니다(lo ≤ k ≤ hi).</summary>
    static void Select(int[] items, int lo, int hi, int k, Func<int, int, int> before, bool guaranteed)
    {
        var budget = guaranteed ? 0L : (long)QuickBudget * (hi - lo + 1);
        var spent = 0L;
        while (hi - lo >= 5)
        {
            var pivotAt = spent < budget ? lo + (hi - lo) / 2 : MedianOfMedians(items, lo, hi, before);
            spent += hi - lo;
            var store = Partition(items, lo, hi, pivotAt, before);
            if (store == k) return;
            if (store < k) lo = store + 1;
            else hi = store - 1;
        }
        InsertionSort(items, lo, hi, before);
    }

    /// <summary>피벗보다 앞서는 원소를 앞으로 모으고 피벗의 최종 자리를 돌려줍니다. 비교는 구간 크기 - 1번입니다.</summary>
    static int Partition(int[] items, int lo, int hi, int pivotAt, Func<int, int, int> before)
    {
        var pivot = items[pivotAt];
        (items[pivotAt], items[hi]) = (items[hi], items[pivotAt]);
        var store = lo;
        for (var i = lo; i < hi; i++)
            if (before(items[i], pivot) < 0)
            {
                (items[i], items[store]) = (items[store], items[i]);
                store++;
            }
        (items[store], items[hi]) = (items[hi], items[store]);
        return store;
    }

    /// <summary>
    /// 중앙값의 중앙값 피벗: items[lo..hi]를 다섯 개씩 묶어 묶음마다 중앙값을 구간 앞에 모으고, 그 중앙값들의 (아래) 중앙값 자리를 돌려줍니다.
    /// 묶음이 g개면 피벗보다 앞서는 원소가 3⌈g/2⌉ - 1개 이상, 뒤지는 원소가 3(⌊g/2⌋ + 1) - 1개 이상이라(묶음 중앙값과 그 아래 둘)
    /// 나눈 뒤 남는 쪽이 7/10 남짓 이하입니다. 이 보장이 최악 선형의 근거라 공개해 따로 확인합니다.
    /// </summary>
    public static int MedianOfMedians(int[] items, int lo, int hi, Func<int, int, int> before)
    {
        var medians = lo;
        for (var group = lo; group <= hi; group += 5)
        {
            var end = Math.Min(group + 4, hi);
            InsertionSort(items, group, end, before);
            var median = group + (end - group) / 2;
            (items[median], items[medians]) = (items[medians], items[median]);
            medians++;
        }
        var middle = lo + (medians - 1 - lo) / 2;
        Select(items, lo, medians - 1, middle, before, guaranteed: true);
        return middle;
    }

    /// <summary>다섯 개 이하의 작은 구간을 정렬합니다(비교 10번 이하).</summary>
    static void InsertionSort(int[] items, int lo, int hi, Func<int, int, int> before)
    {
        for (var i = lo + 1; i <= hi; i++)
            for (var j = i; j > lo && before(items[j], items[j - 1]) < 0; j--)
                (items[j], items[j - 1]) = (items[j - 1], items[j]);
    }
}
