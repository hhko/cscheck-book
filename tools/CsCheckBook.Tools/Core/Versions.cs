namespace CsCheckBook.Tools.Core;

internal static class Versions
{
    public static int Compare(string a, string b)
    {
        var (an, ap) = Split(a);
        var (bn, bp) = Split(b);
        var c = an.CompareTo(bn);
        if (c != 0) return c;
        if (ap == bp) return 0;
        if (ap.Length == 0) return 1;
        if (bp.Length == 0) return -1;
        return string.CompareOrdinal(ap, bp);
    }

    static (Version, string) Split(string v)
    {
        var dash = v.IndexOf('-', StringComparison.Ordinal);
        var core = dash < 0 ? v : v[..dash];
        return (Version.TryParse(core, out var parsed) ? parsed : new Version(0, 0), dash < 0 ? "" : v[(dash + 1)..]);
    }
}
