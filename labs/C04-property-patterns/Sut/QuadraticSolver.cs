namespace CsCheckBook.C04.Sut;

/// <summary>실근이 있는 이차 방정식 ax² + bx + c = 0의 두 근(작은 근, 큰 근)을 구합니다.</summary>
public static class QuadraticSolver
{
    public static (double Low, double High) Roots(double a, double b, double c)
    {
        // 중근 근처에서는 반올림 때문에 판별식이 아주 작은 음수가 될 수 있어 0으로 자릅니다.
        var discriminant = Math.Sqrt(Math.Max(0, b * b - 4 * a * c));
        // 상쇄 오차를 피하려고 부호가 같은 항끼리 더한 q로 두 근을 구합니다.
        var q = -0.5 * (b + Math.CopySign(discriminant, b));
        var x1 = q / a;
        var x2 = q == 0 ? x1 : c / q;
        return x1 <= x2 ? (x1, x2) : (x2, x1);
    }
}
