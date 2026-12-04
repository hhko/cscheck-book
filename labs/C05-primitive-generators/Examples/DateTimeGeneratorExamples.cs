using CsCheck;
using CsCheckBook.C05.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C05.Examples;

/// <summary>날짜, 시간 생성기입니다.</summary>
[Property("Chapter", "C05")]
public class DateTimeGeneratorExamples
{
    static readonly DateTime Start = new(2000, 1, 1), End = new(2030, 12, 31);

    // <snippet id="C05-dates">
    [Test, Property("Objective", "C05-O4")]
    public void Date_and_time_generators_with_ranges()
    {
        Gen.Date.Sample(d => d.TimeOfDay == TimeSpan.Zero);                         // 자정만
        Gen.Date[Start, End].Sample(d => d >= Start && d <= End && d.TimeOfDay == TimeSpan.Zero);
        Gen.DateOnly[new(2024, 1, 1), new(2024, 12, 31)].Sample(d => d.Year == 2024);
        Gen.DateOnly.Sample(d => d >= DateOnly.MinValue);
        Gen.TimeOnly[new(9, 0), new(18, 0)].Sample(t => t >= new TimeOnly(9, 0) && t <= new TimeOnly(18, 0));
        Gen.TimeOnly.Sample(t => t <= TimeOnly.MaxValue);
        Gen.DateTime[Start, End].Sample(d => d >= Start && d <= End);
        Gen.DateTime.Sample(d => d.Kind == DateTimeKind.Unspecified);
        Gen.TimeSpan[TimeSpan.Zero, TimeSpan.FromHours(1)].Sample(t => t >= TimeSpan.Zero && t <= TimeSpan.FromHours(1));
        Gen.TimeSpan.Sample(t => t >= TimeSpan.MinValue);
    }
    // </snippet>

    [Test, Property("Objective", "C05-O4")]
    public void Utc_and_Local_set_the_kind()
    {
        // 5.0부터 Utc, Local은 Kind가 정해진 DateTime을 냅니다.
        Gen.DateTime.Utc.Sample(d => d.Kind == DateTimeKind.Utc);
        Gen.DateTime.Local.Sample(d => d.Kind == DateTimeKind.Local);
        Gen.DateTime.Utc[Start, End].Sample(d => d.Kind == DateTimeKind.Utc && d >= Start && d <= End);
        Gen.DateTime.Local[Start, End].Sample(d => d.Kind == DateTimeKind.Local && d >= Start && d <= End);
    }

    // <snippet id="C05-no-range-type">
    [Test, Property("Objective", "C05-O4")]
    public void DateTimeOffset_has_no_range_so_build_one_with_Select()
    {
        // DateTimeOffset에는 범위 인덱서가 없습니다. 범위가 있는 생성기 두 개를 조합해 만듭니다.
        Gen.DateTimeOffset.Sample(d => d.Offset.Ticks % TimeSpan.TicksPerMinute == 0);
        var inRange = Gen.DateTime[Start, End].Select(Gen.Int[-14 * 60, 14 * 60],
            (local, minutes) => new DateTimeOffset(local, TimeSpan.FromMinutes(minutes)));
        inRange.Sample(d => d.DateTime >= Start && d.DateTime <= End);
    }
    // </snippet>

    [Test, Property("Objective", "C05-O4")]
    public async Task Leap_day_generator_finds_the_date_range_bug()
    {
        // 2월 29일 시작은 일반 날짜 생성기에서 드뭅니다. 윤년의 2월 29일을 직접 만들어 집중합니다.
        var leapDay = Gen.Int[1, 2399].Where(DateTime.IsLeapYear).Select(y => new DateOnly(y, 2, 29));
        var cases = Gen.Select(leapDay, Gen.Int[0, 8], Gen.Int[-3, 3],
            (from, years, days) => (From: from, To: from.AddYears(years).AddDays(days)));
        static bool Rule(Func<DateOnly, DateOnly, int> between, (DateOnly From, DateOnly To) c)
        {
            if (c.To < c.From) return true;
            var n = between(c.From, c.To);
            return c.From.AddYears(n) <= c.To && c.To < c.From.AddYears(n + 1);
        }
        cases.Sample(c => Rule(DateRange.YearsBetween, c));
        var e = ShouldFail.With(() => cases.Sample(c => Rule(DateRangeBug1.YearsBetween, c)));
        await Assert.That(e.Message).IsNotEmpty();
    }
}
