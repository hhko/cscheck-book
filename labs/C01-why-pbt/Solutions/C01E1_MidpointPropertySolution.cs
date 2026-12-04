using CsCheck;
using CsCheckBook.C01.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C01.Solutions;

public class C01E1_MidpointPropertySolution
{
    static bool Between(int m, int a, int b) => Math.Min(a, b) <= m && m <= Math.Max(a, b);

    [Test, Property("Exercise", "C01-E1"), Property("Objective", "C01-O2")]
    public void Midpoint_lies_between_its_inputs()
    {
        var pairs = Gen.Int.Select(Gen.Int);
        pairs.Sample((a, b) => Between(Midpoint.Of(a, b), a, b), iter: 10_000);

        // 같은 속성이 (a + b) / 2 구현에서는 오버플로 반례를 찾습니다. 극값이 드물어 반복을 늘립니다.
        ShouldFail.With(() => pairs.Sample((a, b) => Between(MidpointBug1.Of(a, b), a, b), iter: 10_000));
    }
}
