namespace CsCheckBook.C28.Sut;

/// <summary>안티패턴 시연 대상입니다.</summary>
public static class AntiPatternTargets
{
    /// <summary>total을 parts칸에 고르게 나눕니다. 칸끼리 차이는 1 이하이고 앞 칸이 큽니다. 음수 합계도 내림으로 나눕니다.</summary>
    public static int[] Split(int total, int parts)
    {
        int q = total / parts, r = total % parts;
        if (r < 0)
        {
            q--;
            r += parts;
        }
        return [.. Enumerable.Range(0, parts).Select(i => q + (i < r ? 1 : 0))];
    }

    /// <summary>해피아워는 17시부터 19시 전까지입니다.</summary>
    public static bool IsHappyHour(int hour) => hour is >= 17 and < 19;

    /// <summary>안티패턴: 시계를 직접 읽습니다. 테스트는 지금 시각 하나만 확인할 수 있습니다.</summary>
    public static bool IsHappyHourNow() => IsHappyHour(DateTime.Now.Hour);

    /// <summary>고친 버전: 시계를 인자로 받습니다.</summary>
    public static bool IsHappyHour(TimeProvider clock) => IsHappyHour(clock.GetLocalNow().Hour);
}

/// <summary>정해 둔 시각을 돌려주는 시계입니다.</summary>
public sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now.ToUniversalTime();
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}

/// <summary>더한 값을 모으는 집계기입니다. 인스턴스마다 상태가 있습니다.</summary>
public sealed class Tally
{
    public long Total { get; private set; }
    public void Add(int x) => Total += x;
}

/// <summary>약한 테스트가 놓치는 Split 변형입니다.</summary>
public static class WeakSuiteMutants
{
    public static readonly (string Name, Func<int, int, int[]> Split)[] All =
    [
        ("음수 합계에서 나머지 잃음", (t, n) => [.. Enumerable.Range(0, n).Select(i => t / n + (i < t % n ? 1 : 0))]),
        ("나머지를 첫 칸에 몰아줌", (t, n) =>
        {
            var parts = AntiPatternTargets.Split(t - (((t % n) + n) % n), n);
            parts[0] += ((t % n) + n) % n;
            return parts;
        }),
        ("나머지 버림", (t, n) => [.. Enumerable.Repeat((int)Math.Floor((double)t / n), n)]),
        ("뒤 칸부터 나머지 분배", (t, n) => [.. AntiPatternTargets.Split(t, n).Reverse()]),
    ];
}
