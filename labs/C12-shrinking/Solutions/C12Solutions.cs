using System.Globalization;
using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.C12.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C12.Solutions;

public partial class C12Solutions
{
    static string Last(CsCheckException e) => e.Message.TrimEnd().Split('\n')[^1].TrimEnd('\r');

    [Test, Property("Exercise", "C12-E1"), Property("Objective", "C12-O3")]
    public async Task Shrinking_challenge_minimums()
    {
        // [900]이 나올 확률은 길이 1(1/11) × 값 900(1/1001), 약 1/11,000입니다. 200,000번이면 놓칠 확률이 1e-7 아래입니다.
        var list = ShouldFail.With(() => Gen.Int[0, 1_000].Array[0, 10].Sample(ShrinkTargets.AllBelow900, iter: 200_000));
        await Assert.That(Last(list)).IsEqualTo("[900]");

        // (10, 9)가 나올 확률은 1/10,201입니다.
        var diff = ShouldFail.With(() => Gen.Int[0, 100].Select(Gen.Int[0, 100]).Sample(ShrinkTargets.DifferenceIsNotOne, iter: 300_000));
        await Assert.That(Last(diff)).IsEqualTo("(10, 9)");
    }

    [Test, Property("Exercise", "C12-E2"), Property("Objective", "C12-O1"), Property("Objective", "C12-O3")]
    public async Task Continue_shrinking_with_the_seed()
    {
        var gen = Gen.Int[0, 1_000].Array[0, 10];
        int[] first = [], second = [];
        var e = ShouldFail.With(() => gen.Sample(ShrinkTargets.AllBelow900, iter: 50, print: a => { first = a; return Check.Print(a); }));
        ShouldFail.With(() => gen.Sample(ShrinkTargets.AllBelow900, seed: ShouldFail.SeedOf(e), iter: 200_000, print: a => { second = a; return Check.Print(a); }));

        // 이어 간 축소는 시작점보다 크지 않습니다: 길이가 같거나 짧고, 길이가 같으면 값의 합이 같거나 작습니다.
        await Assert.That(second.Length).IsLessThanOrEqualTo(first.Length);
        await Assert.That(second.Length < first.Length || second.Sum() <= first.Sum()).IsTrue();
        await Assert.That(second).IsEquivalentTo([900]);
    }

    [Test, Property("Exercise", "C12-E3"), Property("Objective", "C12-O2")]
    public async Task Generator_shape_changes_the_minimum()
    {
        // 정수 하나: 크기는 값이므로 25까지 줄어듭니다.
        var single = ShouldFail.With(() => Gen.Int[0, 1_000].Sample(i => ShrinkTargets.TotalBelow25([i]), iter: 100_000));
        await Assert.That(Last(single)).IsEqualTo("25");

        // 배열: 길이가 먼저 줄어듭니다. 원소가 10 이하라 길이 3이 최소이고, 그 안에서 합 25까지 줄어듭니다.
        int[] parts = [];
        ShouldFail.With(() => Gen.Int[0, 10].Array[0, 10].Sample(ShrinkTargets.TotalBelow25, iter: 200_000,
            print: a => { parts = a; return Check.Print(a); }));
        await Assert.That(parts.Length).IsEqualTo(3);
        await Assert.That(parts.Sum()).IsEqualTo(25);
    }
}
