using CsCheck;

namespace CsCheckBook.C10.Examples;

/// <summary>값을 칸(bucket)별로 셉니다. 카이제곱 검정의 실제 도수(actual)를 만듭니다.</summary>
public static class Tally
{
    public static int[] Of(int buckets, IEnumerable<int> values)
    {
        var counts = new int[buckets];
        foreach (var v in values) counts[v]++;
        return counts;
    }

    /// <summary>
    /// 표본 추출기를 trials번 돌려 원소별로 뽑힌 횟수를 셉니다. 생성기는 시드 하나만 만들고, 한 Random으로 모든 시행을 이어 돌립니다.
    /// 시행마다 시드를 따로 만들면 Gen.Int가 자주 내는 특수값(0, -1 등)이 겹쳐 같은 시행이 반복되고, 분포가 치우칩니다.
    /// </summary>
    public static Gen<int[]> Inclusions(Func<IEnumerable<int>, int, Random, int[]> sampler, int n, int k, int trials) =>
        Gen.Int.Select(seed =>
        {
            var random = new Random(seed);
            return Of(n, Enumerable.Range(0, trials).SelectMany(_ => sampler(Enumerable.Range(0, n), k, random)));
        });
}
