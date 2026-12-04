namespace CsCheckBook.C08.Sut;

/// <summary>닫힌 정수 구간 [Start, End]입니다. Start &lt;= End입니다.</summary>
public readonly record struct Interval(int Start, int End)
{
    public override string ToString() => $"[{Start}, {End}]";
}

/// <summary>겹치거나 끝점이 맞닿은 구간을 합쳐 시작점 순으로 돌려줍니다.</summary>
public static class IntervalMerge
{
    public static Interval[] Merge(IEnumerable<Interval> intervals) =>
        Core(intervals, sort: true, touching: true, keepLongerEnd: true, dropLast: false);

    internal static Interval[] Core(IEnumerable<Interval> intervals, bool sort, bool touching, bool keepLongerEnd, bool dropLast)
    {
        var items = sort ? intervals.OrderBy(i => i.Start).ToList() : [.. intervals];
        List<Interval> result = [];
        foreach (var next in items)
        {
            if (result.Count > 0 && (touching ? next.Start <= result[^1].End : next.Start < result[^1].End))
                result[^1] = result[^1] with { End = keepLongerEnd ? Math.Max(result[^1].End, next.End) : next.End };
            else
                result.Add(next);
        }
        if (dropLast && result.Count > 0) result.RemoveAt(result.Count - 1);
        return [.. result];
    }
}

/// <summary>끝점이 같은 구간(맞닿은 구간)을 합치지 않습니다.</summary>
public static class IntervalMergeBug1
{
    public static Interval[] Merge(IEnumerable<Interval> intervals) =>
        IntervalMerge.Core(intervals, sort: true, touching: false, keepLongerEnd: true, dropLast: false);
}

/// <summary>비교, 끝점, 정렬, 경계를 한 군데씩 바꾼 뮤턴트입니다.</summary>
public static class IntervalMergeMutants
{
    public static IReadOnlyList<(string Name, Func<IEnumerable<Interval>, Interval[]> Merge)> All { get; } =
    [
        ("겹침 비교 <= 를 < 로", xs => IntervalMerge.Core(xs, sort: true, touching: false, keepLongerEnd: true, dropLast: false)),
        ("끝점 Max 대신 다음 구간 끝", xs => IntervalMerge.Core(xs, sort: true, touching: true, keepLongerEnd: false, dropLast: false)),
        ("정렬 생략", xs => IntervalMerge.Core(xs, sort: false, touching: true, keepLongerEnd: true, dropLast: false)),
        ("마지막 구간 누락", xs => IntervalMerge.Core(xs, sort: true, touching: true, keepLongerEnd: true, dropLast: true)),
    ];
}
