namespace CsCheckBook.C21.Sut;

/// <summary>처음 나온 순서를 지키는 중복 제거의 두 구현입니다. 결과는 같고 복잡도만 다릅니다.</summary>
public static class DedupeComplexity
{
    /// <summary>본 값을 HashSet에 기록합니다: O(n).</summary>
    public static int[] Linear(int[] xs)
    {
        HashSet<int> seen = [];
        List<int> result = [];
        foreach (var x in xs)
            if (seen.Add(x)) result.Add(x);
        return [.. result];
    }

    /// <summary>지금까지의 결과를 처음부터 훑어 확인합니다: O(n²).</summary>
    public static int[] Quadratic(int[] xs)
    {
        List<int> result = [];
        foreach (var x in xs)
        {
            var found = false;
            for (var i = 0; i < result.Count; i++)
            {
                if (result[i] == x)
                {
                    found = true;
                    break;
                }
            }
            if (!found) result.Add(x);
        }
        return [.. result];
    }
}

/// <summary>
/// 두 작업을 두 스레드에서 동시에 실행하는 작은 파이프라인입니다. 전체 시간은 더 긴 작업(Long)이 정합니다.
/// region은 각 작업을 감싸는 고리입니다. Sut는 CsCheck를 참조하지 않으므로, 측정 영역 표시는 호출하는 쪽이 넣습니다.
/// </summary>
public static class TwoStagePipeline
{
    public static void Run(double longMs, double shortMs, Action<string, Action> region)
    {
        var a = new Thread(() => region("Long", () => Spin(longMs)));
        var b = new Thread(() => region("Short", () => Spin(shortMs)));
        a.Start();
        b.Start();
        a.Join();
        b.Join();
    }

    public static void Run(double longMs, double shortMs) => Run(longMs, shortMs, static (_, work) => work());

    /// <summary>CPU를 쓰며 기다립니다(Sleep은 해상도가 거칠어 측정에 맞지 않습니다).</summary>
    static void Spin(double ms)
    {
        var until = System.Diagnostics.Stopwatch.GetTimestamp() + (long)(ms * System.Diagnostics.Stopwatch.Frequency / 1000);
        while (System.Diagnostics.Stopwatch.GetTimestamp() < until) { }
    }
}
