namespace CsCheckBook.C03.Sut;

/// <summary>두 정수 사이의 거리입니다. 64비트로 빼서 int 범위를 넘는 차이도 정확히 냅니다.</summary>
public static class AbsDistance
{
    public static long Of(int a, int b) => Math.Abs((long)a - b);
}

/// <summary>32비트로 뺍니다. 차이가 int 범위를 넘으면 값이 돌거나 Math.Abs가 OverflowException을 던집니다.</summary>
public static class AbsDistanceBug1
{
    public static long Of(int a, int b) => Math.Abs(a - b);
}
