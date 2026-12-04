using System.Globalization;

namespace CsCheckBook.C03.Sut;

/// <summary>major.minor.patch 버전입니다. 구성 요소를 숫자로 차례대로 비교합니다.</summary>
public readonly record struct VersionTriple(int Major, int Minor, int Patch)
{
    public static int Compare(VersionTriple x, VersionTriple y) =>
        (x.Major, x.Minor, x.Patch).CompareTo((y.Major, y.Minor, y.Patch));

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Major}.{Minor}.{Patch}");
}

/// <summary>버전 문자열을 서수 비교합니다. "1.10.0"이 "1.9.0"보다 작다고 판단합니다.</summary>
public static class VersionTripleBug1
{
    public static int Compare(VersionTriple x, VersionTriple y) =>
        Math.Sign(string.CompareOrdinal(x.ToString(), y.ToString()));
}
