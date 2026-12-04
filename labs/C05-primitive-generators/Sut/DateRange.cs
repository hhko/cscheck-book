namespace CsCheckBook.C05.Sut;

/// <summary>두 날짜 사이에 꽉 찬 해의 수(만 나이 계산)입니다. 2월 29일의 기념일은 평년에 2월 28일로 봅니다.</summary>
public static class DateRange
{
    public static int YearsBetween(DateOnly from, DateOnly to)
    {
        var years = to.Year - from.Year;
        if (to < from.AddYears(years)) years--;
        return years;
    }
}

/// <summary>(월, 일)만 비교합니다. 2월 29일생은 평년 2월 28일에 한 해가 차지 않는다고 판단합니다.</summary>
public static class DateRangeBug1
{
    public static int YearsBetween(DateOnly from, DateOnly to)
    {
        var years = to.Year - from.Year;
        if ((to.Month, to.Day).CompareTo((from.Month, from.Day)) < 0) years--;
        return years;
    }
}
