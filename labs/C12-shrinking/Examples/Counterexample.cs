using System.Globalization;
using System.Text.RegularExpressions;
using CsCheck;

namespace CsCheckBook.C12.Examples;

/// <summary>실패 메시지에서 반례와 숫자 정보를 꺼냅니다(C03에서 배운 형식).</summary>
public static partial class Counterexample
{
    public static string LastLine(CsCheckException e) => e.Message.TrimEnd().Split('\n')[^1].TrimEnd('\r');

    public static (long Shrinks, long Skipped, long Total) Counts(CsCheckException e)
    {
        var m = Header.Match(e.Message);
        static long N(Group g) => long.Parse(g.Value, NumberStyles.AllowThousands, CultureInfo.InvariantCulture);
        return (N(m.Groups["shrinks"]), N(m.Groups["skipped"]), N(m.Groups["total"]));
    }

    [GeneratedRegex("""\((?<shrinks>[\d,]+) shrinks, (?<skipped>[\d,]+) skipped, (?<total>[\d,]+) total\)""")]
    private static partial Regex Header { get; }
}
