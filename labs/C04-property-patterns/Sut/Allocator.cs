namespace CsCheckBook.C04.Sut;

/// <summary>정수 금액을 가중치 비율대로 나눕니다(최대 잔여 방식). 합계는 항상 원래 금액입니다.</summary>
public static class Allocator
{
    public static long[] Allocate(long total, double[] weights)
    {
        var sum = weights.Sum();
        var exact = weights.Select(w => total * (w / sum)).ToArray();
        long[] result = [.. exact.Select(x => (long)Math.Floor(x))];
        var remaining = total - result.Sum();
        foreach (var i in Enumerable.Range(0, weights.Length).OrderByDescending(i => exact[i] - result[i]).ThenBy(i => i))
        {
            if (remaining == 0) break;
            result[i]++;
            remaining--;
        }
        return result;
    }
}
