namespace CsCheckBook.C06.Sut;

/// <summary>처음 나온 순서를 지키며 중복을 지웁니다.</summary>
public static class Dedupe
{
    public static T[] Apply<T>(IEnumerable<T> items)
    {
        HashSet<T> seen = [];
        List<T> result = [];
        foreach (var item in items)
            if (seen.Add(item)) result.Add(item);
        return [.. result];
    }
}
