namespace CsCheckBook.C06.Sut;

/// <summary>큰 값부터 k개를 고릅니다. 같은 값(동점)도 각각 한 자리를 차지합니다.</summary>
public static class TopK
{
    public static int[] Of(int[] items, int k)
    {
        int[] sorted = [.. items];
        Array.Sort(sorted, (x, y) => y.CompareTo(x));
        return sorted[..Math.Min(k, sorted.Length)];
    }
}

/// <summary>SortedSet으로 고릅니다. 동점이 하나로 합쳐져 k개보다 적게 돌려줄 수 있습니다.</summary>
public static class TopKBug1
{
    public static int[] Of(int[] items, int k)
    {
        SortedSet<int> set = [.. items];
        return [.. set.Reverse().Take(k)];
    }
}
