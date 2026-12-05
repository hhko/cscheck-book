namespace CsCheckBook.C29.Sut;

/// <summary>테스트 갭 측정 대상: 영업일(월~금) 계산입니다.</summary>
public class GapTarget
{
    public virtual bool IsWeekend(DateOnly d) => d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    /// <summary>start에서 영업일 days개만큼 옮깁니다. 음수면 뒤로 갑니다. 0이면 start 그대로입니다(주말이어도).</summary>
    public virtual DateOnly AddBusinessDays(DateOnly start, int days)
    {
        var step = Math.Sign(days);
        var d = start;
        for (var left = Math.Abs(days); left > 0;)
        {
            d = d.AddDays(step);
            if (!IsWeekend(d)) left--;
        }
        return d;
    }

    /// <summary>from 다음 날부터 to까지(to 포함)의 영업일 수입니다. to가 from보다 앞이면 반대 방향 수의 음수입니다.</summary>
    public virtual int CountBusinessDays(DateOnly from, DateOnly to)
    {
        if (to < from) return -CountBusinessDays(to, from);
        var n = 0;
        for (var d = from.AddDays(1); d <= to; d = d.AddDays(1))
            if (!IsWeekend(d)) n++;
        return n;
    }
}

/// <summary>갭 측정용 손으로 쓴 뮤턴트입니다. finding-test-gaps 스킬의 mutants.cs가 소스를 바꿔 다시 컴파일하는 것을 하위 클래스로 흉내 냅니다.</summary>
public static class GapTargetMutants
{
    sealed class SaturdayOnly : GapTarget
    {
        public override bool IsWeekend(DateOnly d) => d.DayOfWeek is DayOfWeek.Saturday;
    }

    sealed class AlwaysForward : GapTarget
    {
        public override DateOnly AddBusinessDays(DateOnly start, int days)
        {
            var d = start;
            for (var left = Math.Abs(days); left > 0;)
            {
                d = d.AddDays(1);
                if (!IsWeekend(d)) left--;
            }
            return d;
        }
    }

    sealed class CountExcludesEnd : GapTarget
    {
        public override int CountBusinessDays(DateOnly from, DateOnly to)
        {
            if (to < from) return -CountBusinessDays(to, from);
            var n = 0;
            for (var d = from; d < to; d = d.AddDays(1))
                if (!IsWeekend(d)) n++;
            return n;
        }
    }

    sealed class CountDropsSign : GapTarget
    {
        public override int CountBusinessDays(DateOnly from, DateOnly to) =>
            to < from ? base.CountBusinessDays(to, from) : base.CountBusinessDays(from, to);
    }

    sealed class ZeroMovesOffWeekend : GapTarget
    {
        public override DateOnly AddBusinessDays(DateOnly start, int days) =>
            days == 0 && IsWeekend(start) ? base.AddBusinessDays(start, 1) : base.AddBusinessDays(start, days);
    }

    sealed class OneStepTooMany : GapTarget
    {
        public override DateOnly AddBusinessDays(DateOnly start, int days)
        {
            var step = Math.Sign(days);
            var d = start;
            for (var left = Math.Abs(days); left >= 0 && days != 0;)
            {
                d = d.AddDays(step);
                if (!IsWeekend(d)) left--;
            }
            return d;
        }
    }

    public static readonly (string Name, GapTarget Impl)[] All =
    [
        ("M1 토요일만 주말", new SaturdayOnly()),
        ("M2 뒤로 갈 때도 앞으로", new AlwaysForward()),
        ("M3 Count가 시작일을 넣고 끝 날을 뺌", new CountExcludesEnd()),
        ("M4 Count가 음수 부호를 잃음", new CountDropsSign()),
        ("M5 0일이면 주말에서 다음 영업일로", new ZeroMovesOffWeekend()),
        ("M6 한 칸 더 감", new OneStepTooMany()),
    ];
}
