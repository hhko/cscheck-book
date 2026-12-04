using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.C16.Sut;

namespace CsCheckBook.C16.Examples;

/// <summary>여러 예제가 함께 쓰는 연산과 도우미입니다.</summary>
public static partial class ParallelOps
{
    public static readonly GenOperation<Counter> Inc = Gen.Operation<Counter>("Inc", c => c.Increment());

    public static bool SameValue(Counter a, Counter b) => a.Value == b.Value;

    public static string Print(Counter c) => c.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);

    public static Gen<Counter> Counters(Func<Counter> create) => Gen.Const(create);

    /// <summary>실패 메시지의 "On Threads: [0, 1]"을 시드 접미사 "[0,1]"로 바꿉니다.</summary>
    public static string ThreadSuffix(CsCheckException e) => "[" + ThreadsLine.Match(e.Message).Groups["ids"].Value.Replace(" ", "", StringComparison.Ordinal) + "]";

    [GeneratedRegex(@"On Threads: \[(?<ids>[^\]]*)\]")]
    private static partial Regex ThreadsLine { get; }
}
