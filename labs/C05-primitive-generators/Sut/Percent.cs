namespace CsCheckBook.C05.Sut;

/// <summary>백분율 계산입니다. 계산할 수 없으면(0으로 나눔, NaN, 무한대, 결과 넘침) false를 돌려줍니다.</summary>
public static class Percent
{
    public static bool TryOf(double part, double whole, out double percent)
    {
        percent = 0;
        if (!double.IsFinite(part) || !double.IsFinite(whole) || whole == 0) return false;
        var result = part / whole * 100;
        if (!double.IsFinite(result)) return false;
        percent = result;
        return true;
    }
}

/// <summary>0으로 나누는 경우만 막습니다. NaN, 무한대 입력과 결과 넘침을 그대로 통과시킵니다.</summary>
public static class PercentBug1
{
    public static bool TryOf(double part, double whole, out double percent)
    {
        percent = 0;
        if (whole == 0) return false;
        percent = part / whole * 100;
        return true;
    }
}
