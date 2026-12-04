namespace CsCheckBook.C01.Sut;

/// <summary>두 정수의 중간값(0 쪽으로 내림)입니다. 64비트로 더해 오버플로가 없습니다.</summary>
public static class Midpoint
{
    public static int Of(int a, int b) => (int)(((long)a + b) / 2);
}

/// <summary>예제 테스트는 모두 통과하지만, 큰 값에서 32비트 덧셈이 넘칩니다.</summary>
public static class MidpointBug1
{
    public static int Of(int a, int b) => (a + b) / 2;
}
