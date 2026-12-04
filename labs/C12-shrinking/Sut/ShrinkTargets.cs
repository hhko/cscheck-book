namespace CsCheckBook.C12.Sut;

/// <summary>
/// Shrinking Challenge(upstream Tests/ShrinkingChallengeTests.cs)에서 가져온 판정 함수입니다.
/// 모두 일부 입력에서 일부러 false를 돌려줍니다. 축소가 얼마나 작은 반례까지 가는지 보는 데 씁니다.
/// </summary>
public static class ShrinkTargets
{
    /// <summary>No5 LengthList: 모든 원소가 900 미만인지. 최소 반례는 [900]입니다.</summary>
    public static bool AllBelow900(int[] values) => values.All(v => v < 900);

    /// <summary>No6 Difference_MustNotBeOne: a가 10 이상이면 두 수의 차가 1이 아니어야 합니다.</summary>
    public static bool DifferenceIsNotOne(int a, int b) => a < 10 || Math.Abs(a - b) != 1;

    /// <summary>세 수가 모두 같고 3 이상이면 실패합니다. 한 축씩 줄이는 축소기는 여기서 멈춥니다.</summary>
    public static bool NotAllEqualFromThree(int a, int b, int c) => !(a == b && b == c && a >= 3);

    /// <summary>합이 25 미만인지. 같은 규칙을 정수 하나로 표현할 때와 배열로 표현할 때 최소 반례 모양이 다릅니다.</summary>
    public static bool TotalBelow25(IEnumerable<int> parts) => parts.Sum() < 25;
}
