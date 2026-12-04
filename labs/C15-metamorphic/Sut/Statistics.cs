namespace CsCheckBook.C15.Sut;

public static class Statistics
{
    /// <summary>중앙값. 개수가 짝수면 가운데 두 값의 평균입니다.</summary>
    public static double Median(int[] values)
    {
        var sorted = values.Order().ToArray();
        var mid = sorted.Length / 2;
        return sorted.Length % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + (double)sorted[mid]) / 2;
    }
}
