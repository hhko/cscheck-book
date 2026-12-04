using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.C20.Sut;

namespace CsCheckBook.C20.Examples;

/// <summary>C20 예제와 정답이 함께 쓰는 입력과 도우미입니다.</summary>
public static partial class Perf
{
    /// <summary>한 번의 측정에 충분한 일이 되도록 수백 개 원소의 배열을 씁니다(Windows Stopwatch 해상도는 100ns).</summary>
    public static readonly Gen<int[]> Arrays = Gen.Int[0, 1000].Array[500, 1000];

    /// <summary>결과 줄의 "1.34x[1.31x..1.37x]"에서 배율 중앙값을 꺼냅니다.</summary>
    public static double Ratio(string line) => double.Parse(RatioText.Match(line).Groups["r"].Value, System.Globalization.CultureInfo.InvariantCulture);

    [GeneratedRegex(@"(?<r>[0-9.]+)x\[")]
    private static partial Regex RatioText { get; }

    public static readonly int[] Fixed = [.. Enumerable.Range(0, 800)];
}

/// <summary>대리자 호출 없이 측정하는 구조체 호출자입니다. 아주 빠른 코드에서 대리자 호출 비용이 결과를 가리지 않게 합니다.</summary>
public readonly struct LoopSum : IInvoke<int[], long>
{
    public long Invoke(int[] t) => SumVariants.Loop(t);
}

public readonly struct NaiveSum : IInvoke<int[], long>
{
    public long Invoke(int[] t) => SumVariants.Naive(t);
}

/// <summary>입력 없는 고정 작업용 호출자(IInvoke).</summary>
public readonly struct LoopFixed : IInvoke
{
    public void Invoke() => SumVariants.Loop(Perf.Fixed);
}

public readonly struct NaiveFixed : IInvoke
{
    public void Invoke() => SumVariants.Naive(Perf.Fixed);
}
