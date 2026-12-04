using CsCheck;
using CsCheckBook.C21.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C21.Examples;

[Property("Chapter", "C21")]
public class BigOExamples
{
    // <snippet id="C21-bigo-exact">
    [Test, Property("Objective", "C21-O1")]
    public async Task BigO_fits_times_to_a_complexity_class()
    {
        // 크기 n과 측정 시간을 주면 회귀로 가장 잘 맞는 복잡도를 고릅니다. 시간 단위는 상관없습니다.
        double[] n = [1, 2, 3];
        await Assert.That(Check.BigO(n, [5, 5, 5])).IsEqualTo(BigO.Constant);
        await Assert.That(Check.BigO(n, [1, 1 + Math.Log(2), 1 + Math.Log(3)])).IsEqualTo(BigO.Logarithmic);
        await Assert.That(Check.BigO(n, [5, 6, 7])).IsEqualTo(BigO.Linear);
        await Assert.That(Check.BigO(n, [1, 1 + 2 * Math.Log(2), 1 + 3 * Math.Log(3)])).IsEqualTo(BigO.Linearithmic);
        await Assert.That(Check.BigO(n, [5, 8, 13])).IsEqualTo(BigO.Quadratic);
        await Assert.That(Check.BigO(n, [1, 8, 27])).IsEqualTo(BigO.Cubic);
        await Assert.That(Check.BigO(n, [1, 16, 81])).IsEqualTo(BigO.Quartic);
        await Assert.That(Check.BigO(n, [4, 8, 16])).IsEqualTo(BigO.Exponential);
    }
    // </snippet>

    static readonly int[] Sizes = [250, 500, 1000, 2000];
    static Gen<int[]> Input(int n) => Gen.Int[0, n].Array[n];

    // <snippet id="C21-bigo-measured">
    [Test, Property("Objective", "C21-O1"), Category("Timing"), NotInParallel("Timing")]
    public async Task BigO_measures_the_dedupe_implementations()
    {
        // 크기마다 입력을 만들어 action 시간을 재고(중앙값), 그 시간으로 복잡도를 고릅니다. 입력 생성 시간은 재지 않습니다.
        var quadratic = Check.BigO(Sizes, Input, xs => DedupeComplexity.Quadratic(xs), iter: 30);
        var linear = Check.BigO(Sizes, Input, xs => DedupeComplexity.Linear(xs), iter: 30);
        Out.WriteLine($"Quadratic: {quadratic}, Linear: {linear}");

        await Assert.That(quadratic).IsEqualTo(BigO.Quadratic);
        // 빠른 코드는 잡음과 캐시 효과로 이웃 등급(Linearithmic 등)이 나올 수 있어, 이차보다 낮은지만 확인합니다.
        BigO[] belowQuadratic = [BigO.Constant, BigO.Logarithmic, BigO.Linear, BigO.Linearithmic];
        await Assert.That(belowQuadratic).Contains(linear);
    }
    // </snippet>

    [Test, Property("Objective", "C21-O1")]
    public void Both_implementations_agree()
    {
        Gen.Int[0, 50].Array[0, 200].Sample(xs => DedupeComplexity.Linear(xs).SequenceEqual(DedupeComplexity.Quadratic(xs)));
    }
}
