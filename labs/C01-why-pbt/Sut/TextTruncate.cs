namespace CsCheckBook.C01.Sut;

/// <summary>문자열을 최대 길이(UTF-16 코드 단위)로 자릅니다. 서로게이트 쌍은 가르지 않습니다.</summary>
public static class TextTruncate
{
    public static string Apply(string text, int maxLength)
    {
        if (text.Length <= maxLength) return text;
        var cut = maxLength;
        if (cut > 0 && char.IsSurrogatePair(text[cut - 1], text[cut])) cut--;
        return text[..cut];
    }
}

/// <summary>서로게이트 쌍 중간에서도 그대로 자릅니다.</summary>
public static class TextTruncateBug1
{
    public static string Apply(string text, int maxLength) => text.Length <= maxLength ? text : text[..maxLength];
}

/// <summary>경계 비교와 자르는 위치를 한 군데씩 바꾼 뮤턴트입니다.</summary>
public static class TextTruncateMutants
{
    public static IReadOnlyList<(string Name, Func<string, int, string> Apply)> All { get; } =
    [
        ("길이 비교 <= 를 < 로", LessThan),
        ("cut > 0 을 cut >= 0 으로", CutAtLeastZero),
        ("서로게이트 보정 삭제", TextTruncateBug1.Apply),
        ("cut-- 를 cut++ 로", CutForward),
        ("자르는 위치 하나 앞으로", OffByOne),
    ];

    static string LessThan(string text, int maxLength)
    {
        if (text.Length < maxLength) return text;
        var cut = maxLength;
        if (cut > 0 && char.IsSurrogatePair(text[cut - 1], text[cut])) cut--;
        return text[..cut];
    }

    static string CutAtLeastZero(string text, int maxLength)
    {
        if (text.Length <= maxLength) return text;
        var cut = maxLength;
        if (cut >= 0 && char.IsSurrogatePair(text[cut - 1], text[cut])) cut--;
        return text[..cut];
    }

    static string CutForward(string text, int maxLength)
    {
        if (text.Length <= maxLength) return text;
        var cut = maxLength;
        if (cut > 0 && char.IsSurrogatePair(text[cut - 1], text[cut])) cut++;
        return text[..cut];
    }

    static string OffByOne(string text, int maxLength)
    {
        if (text.Length <= maxLength) return text;
        var cut = maxLength;
        if (cut > 0 && char.IsSurrogatePair(text[cut - 1], text[cut])) cut--;
        return text[..Math.Max(0, cut - 1)];
    }
}
