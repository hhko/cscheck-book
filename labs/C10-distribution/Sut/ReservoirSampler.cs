namespace CsCheckBook.C10.Sut;

/// <summary>저수지 표본 추출(Algorithm R): 길이를 모르는 흐름에서 원소 k개를 고르게 뽑습니다.</summary>
public static class ReservoirSampler
{
    public static T[] Sample<T>(IEnumerable<T> source, int k, Random random) => Core(source, k, random, inclusive: true);

    internal static T[] Core<T>(IEnumerable<T> source, int k, Random random, bool inclusive)
    {
        List<T> reservoir = [];
        var i = 0;
        foreach (var item in source)
        {
            if (i < k)
            {
                reservoir.Add(item);
            }
            else
            {
                // i번째(0부터) 원소는 확률 k/(i+1)로 들어와야 하므로 j를 [0, i]에서 뽑습니다.
                var j = random.Next(0, inclusive ? i + 1 : i);
                if (j < k) reservoir[j] = item;
            }
            i++;
        }
        return [.. reservoir];
    }
}

/// <summary>j를 [0, i)에서 뽑는 off-by-one 때문에 뒤쪽 원소가 더 자주 뽑힙니다.</summary>
public static class ReservoirSamplerBug1
{
    public static T[] Sample<T>(IEnumerable<T> source, int k, Random random) => ReservoirSampler.Core(source, k, random, inclusive: false);
}
