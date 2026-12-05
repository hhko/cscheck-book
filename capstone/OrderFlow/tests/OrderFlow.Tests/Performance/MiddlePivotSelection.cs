namespace OrderFlow.Tests.Performance;

/// <summary>
/// D-028 시절의 선택입니다. 구간 가운데를 피벗으로 쓰는 퀵셀렉트라 평균은 선형이지만, 나쁜 순서에서는 이차입니다.
/// BR-053이 최악을 보장해야 하는 이유를 보이는 대조군입니다(D-030).
/// </summary>
public static class MiddlePivotSelection
{
    public static void SelectFirst(int[] items, int count, Func<int, int, int> before)
    {
        var (lo, hi) = (0, items.Length - 1);
        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;
            var pivot = items[mid];
            (items[mid], items[hi]) = (items[hi], items[mid]);
            var store = lo;
            for (var i = lo; i < hi; i++)
                if (before(items[i], pivot) < 0)
                {
                    (items[i], items[store]) = (items[store], items[i]);
                    store++;
                }
            (items[store], items[hi]) = (items[hi], items[store]);
            if (store == count) return;
            if (store < count) lo = store + 1;
            else hi = store - 1;
        }
    }
}
