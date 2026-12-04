using System.Globalization;

namespace CsCheckBook.C11.Sut;

/// <summary>시맨틱 버전(MAJOR.MINOR.PATCH[-프리릴리스])입니다. 빌드 메타데이터는 다루지 않습니다.</summary>
public sealed record SemVer(int Major, int Minor, int Patch, string[] PreRelease)
{
    public override string ToString() =>
        $"{Major}.{Minor}.{Patch}" + (PreRelease.Length == 0 ? "" : "-" + string.Join('.', PreRelease));

    public static SemVer Parse(string text)
    {
        var dash = text.IndexOf('-');
        var core = (dash < 0 ? text : text[..dash]).Split('.');
        string[] pre = dash < 0 ? [] : text[(dash + 1)..].Split('.');
        return new(Int(core[0]), Int(core[1]), Int(core[2]), pre);
    }

    static int Int(string s) => int.Parse(s, NumberStyles.None, CultureInfo.InvariantCulture);

    /// <summary>SemVer 2.0 우선순위: 코어를 숫자로 비교하고, 같으면 프리릴리스가 없는 쪽이 큽니다.
    /// 프리릴리스는 식별자별로 비교합니다(숫자는 수로, 문자는 서수로, 숫자 &lt; 문자, 앞이 같으면 짧은 쪽이 작음).</summary>
    public static int Compare(SemVer a, SemVer b) => SemVerRules.Compare(a, b, SemVerRules.Correct);
}

/// <summary>비교 규칙의 스위치입니다. 정상 구현은 모두 true이고, 뮤턴트는 하나씩 뒤집습니다.</summary>
internal readonly record struct SemVerRules(bool ReleaseIsGreater, bool NumericAsNumber, bool ShorterIsSmaller, bool NumericBeforeAlpha)
{
    public static SemVerRules Correct => new(true, true, true, true);

    public static int Compare(SemVer a, SemVer b, SemVerRules r)
    {
        var core = (a.Major, a.Minor, a.Patch).CompareTo((b.Major, b.Minor, b.Patch));
        if (core != 0) return core;
        var (pa, pb) = (a.PreRelease, b.PreRelease);
        if (pa.Length == 0 || pb.Length == 0)
        {
            var releaseFirst = pa.Length.CompareTo(pb.Length) * -1; // 프리릴리스가 없는 쪽이 큽니다.
            return pa.Length == pb.Length ? 0 : r.ReleaseIsGreater ? releaseFirst : -releaseFirst;
        }
        for (var i = 0; i < Math.Min(pa.Length, pb.Length); i++)
        {
            var c = Identifier(pa[i], pb[i], r);
            if (c != 0) return c;
        }
        var byLength = pa.Length.CompareTo(pb.Length);
        return r.ShorterIsSmaller ? byLength : -byLength;
    }

    static int Identifier(string x, string y, SemVerRules r)
    {
        var (xn, yn) = (IsNumeric(x), IsNumeric(y));
        return (xn, yn) switch
        {
            (true, true) => r.NumericAsNumber ? long.Parse(x, CultureInfo.InvariantCulture).CompareTo(long.Parse(y, CultureInfo.InvariantCulture)) : string.CompareOrdinal(x, y),
            (true, false) => r.NumericBeforeAlpha ? -1 : 1,
            (false, true) => r.NumericBeforeAlpha ? 1 : -1,
            (false, false) => Math.Sign(string.CompareOrdinal(x, y)),
        };
    }

    static bool IsNumeric(string s) => s.Length > 0 && s.All(char.IsAsciiDigit);
}

/// <summary>프리릴리스 비교 규칙을 하나씩 뒤집은 뮤턴트입니다.</summary>
public static class SemVerMutants
{
    public static IReadOnlyList<(string Name, Func<SemVer, SemVer, int> Compare)> All { get; } =
    [
        ("릴리스가 프리릴리스보다 작음", (a, b) => SemVerRules.Compare(a, b, SemVerRules.Correct with { ReleaseIsGreater = false })),
        ("숫자 식별자를 문자열로 비교", (a, b) => SemVerRules.Compare(a, b, SemVerRules.Correct with { NumericAsNumber = false })),
        ("짧은 프리릴리스가 더 큼", (a, b) => SemVerRules.Compare(a, b, SemVerRules.Correct with { ShorterIsSmaller = false })),
        ("숫자 식별자가 문자 식별자보다 큼", (a, b) => SemVerRules.Compare(a, b, SemVerRules.Correct with { NumericBeforeAlpha = false })),
    ];
}
