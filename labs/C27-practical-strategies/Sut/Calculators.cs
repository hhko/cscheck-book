namespace CsCheckBook.C27.Sut;

/// <summary>구버전 계산기입니다. 느리지만 오래 써 온 동작이 곧 정답입니다.</summary>
public static class LegacyCalculator
{
    /// <summary>a부터 b까지(양 끝 포함) 정수의 합입니다. a가 b보다 크면 0입니다.</summary>
    public static long RangeSum(int a, int b)
    {
        long sum = 0;
        for (long i = a; i <= b; i++) sum += i;
        return sum;
    }
}

/// <summary>신버전 계산기입니다. 반복문을 가우스 공식으로 바꿨습니다.</summary>
public static class ModernCalculator
{
    public static long RangeSum(int a, int b) => a > b ? 0 : ((long)a + b) * ((long)b - a + 1) / 2;
}

/// <summary>공식으로 옮기는 리팩터링 중 생길 만한 변형입니다. 안전망은 이것을 모두 잡아야 합니다.</summary>
public static class ModernCalculatorMutants
{
    public static readonly (string Name, Func<int, int, long> RangeSum)[] All =
    [
        ("개수에서 +1 빠짐", (a, b) => a > b ? 0 : ((long)a + b) * ((long)b - a) / 2),
        ("a > b 검사 누락", (a, b) => ((long)a + b) * ((long)b - a + 1) / 2),
        ("int로 곱해 오버플로", (a, b) => a > b ? 0 : (a + b) * (b - a + 1) / 2),
        ("a == b를 빈 범위로 처리", (a, b) => a >= b ? 0 : ((long)a + b) * ((long)b - a + 1) / 2),
        ("나누기를 먼저 해 내림 오차", (a, b) => a > b ? 0 : ((long)a + b) / 2 * ((long)b - a + 1)),
    ];
}
