namespace OrderFlow.Tests.Performance;

/// <summary>
/// McIlroy의 적대적 비교자("A Killer Adversary for Quicksort", 1999)를 선택에 쓴 것입니다. 원소 값을 미리 정하지 않고(gas),
/// 비교할 때마다 알고리즘이 피벗으로 고를 법한 원소를 작게 굳혀(solid) 나누기가 가장 나쁘게 되도록 답합니다.
/// 답은 끝까지 하나의 전순서와 모순되지 않으므로, 실행 뒤 <see cref="Ranks"/>로 그 순서를 꺼내 실제 입력으로 만들 수 있습니다.
/// </summary>
public sealed class Adversary(int n)
{
    readonly int[] value = [.. Enumerable.Repeat(n, n)];
    int solid;
    int candidate = -1;

    public long Comparisons { get; private set; }

    public int Compare(int x, int y)
    {
        Comparisons++;
        if (value[x] == n && value[y] == n) Freeze(x == candidate ? x : y);
        if (value[x] == n) candidate = x;
        else if (value[y] == n) candidate = y;
        return value[x].CompareTo(value[y]);
    }

    void Freeze(int z) => value[z] = solid++;

    /// <summary>원소마다 순위(0이 가장 앞)입니다. 끝까지 굳지 않은 원소는 굳은 원소보다 뒤라는 답만 받았으므로 그 뒤에 차례로 둡니다.</summary>
    public int[] Ranks()
    {
        var next = solid;
        return [.. value.Select(v => v == n ? next++ : v)];
    }
}
