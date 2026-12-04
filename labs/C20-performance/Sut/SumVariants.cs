namespace CsCheckBook.C20.Sut;

/// <summary>정수 배열 합계의 세 구현입니다. 결과는 모두 같고 속도만 다릅니다.</summary>
public static class SumVariants
{
    /// <summary>for 루프: 원소마다 덧셈 한 번.</summary>
    public static long Loop(int[] xs)
    {
        long sum = 0;
        for (var i = 0; i < xs.Length; i++) sum += xs[i];
        return sum;
    }

    /// <summary>LINQ: 원소마다 선택자 대리자를 호출합니다.</summary>
    public static long Linq(int[] xs) => xs.Sum(x => (long)x);

    /// <summary>첫 원소와 나머지의 합으로 재귀합니다. 나머지를 매번 새 배열로 복사해 O(n²)이고 할당도 많습니다.</summary>
    public static long Naive(int[] xs) => xs.Length == 0 ? 0 : xs[0] + Naive(xs[1..]);
}
