using CsCheck;
using CsCheckBook.C29.Sut;

namespace CsCheckBook.C29.Examples;

/// <summary>갭 측정에 쓰는 두 테스트 묶음입니다. 기존 예제 테스트와, 갭을 메우려고 더한 속성입니다.</summary>
public static class GapSuites
{
    static readonly DateOnly Monday = new(2026, 1, 5);
    static readonly DateOnly Friday = new(2026, 1, 9);

    // <snippet id="C29-existing-suite">
    /// <summary>프로젝트에 원래 있던 예제 테스트 셋입니다. 모두 앞으로 가는 경우만 봅니다.</summary>
    public static void Examples(GapTarget c)
    {
        if (c.AddBusinessDays(Monday, 1) != Monday.AddDays(1)) throw new InvalidOperationException("월요일 + 1 = 화요일");
        if (c.AddBusinessDays(Friday, 1) != Friday.AddDays(3)) throw new InvalidOperationException("금요일 + 1 = 다음 월요일");
        if (c.CountBusinessDays(Monday, Friday) != 4) throw new InvalidOperationException("월요일 다음 날부터 금요일까지 4일");
    }
    // </snippet>

    /// <summary>2026년부터 10년 안의 아무 날(주말 포함)입니다.</summary>
    public static readonly Gen<DateOnly> Day = Gen.Int[0, 3650].Select(i => new DateOnly(2026, 1, 1).AddDays(i));

    public static readonly Gen<DateOnly> BusinessDay = Day.Where(d => d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday));

    // <snippet id="C29-closing-properties">
    /// <summary>살아남은 뮤턴트를 보고 더한 속성 넷입니다. 기대값을 코드에서 가져오지 않고 영업일의 성질만 봅니다.</summary>
    public static void Properties(GapTarget c)
    {
        // 영업일에서 n일 갔다가 n일 돌아오면 제자리다(왕복).
        BusinessDay.Select(Gen.Int[-30, 30]).Sample((d, n) => c.AddBusinessDays(c.AddBusinessDays(d, n), -n) == d, iter: 1_000);
        // 아무 날에서 n일(0 이상) 간 곳까지 세면 n이다.
        Day.Select(Gen.Int[0, 30]).Sample((d, n) => c.CountBusinessDays(d, c.AddBusinessDays(d, n)) == n, iter: 1_000);
        // 방향을 바꿔 세면 부호만 바뀐다(반대칭).
        Day.Select(Day).Sample((a, b) => c.CountBusinessDays(a, b) == -c.CountBusinessDays(b, a), iter: 1_000);
        // 0일 옮기면 그대로이고, 0이 아니면 주말에 닿지 않는다.
        Day.Select(Gen.Int[-30, 30]).Sample((d, n) =>
        {
            var r = c.AddBusinessDays(d, n);
            return n == 0 ? r == d : !c.IsWeekend(r) && r.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
        }, iter: 1_000);
    }
    // </snippet>
}
