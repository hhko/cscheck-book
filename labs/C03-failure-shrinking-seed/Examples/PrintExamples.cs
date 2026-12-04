using CsCheck;
using CsCheckBook.C03.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C03.Examples;

[Property("Chapter", "C03")]
public class PrintExamples
{
    internal static readonly Gen<VersionTriple> Versions =
        Gen.Select(Gen.Int[0, 20], Gen.Int[0, 20], Gen.Int[0, 20], (major, minor, patch) => new VersionTriple(major, minor, patch));

    // <snippet id="C03-print">
    [Test, Property("Objective", "C03-O3")]
    public async Task Print_controls_how_the_counterexample_is_shown()
    {
        // print: 를 주면 마지막 줄이 그 함수의 결과입니다. 버전은 v1.2.3 형식으로 보이게 합니다.
        var e = ShouldFail.With(() => Versions.Sample(
            v => VersionTripleBug1.Compare(v, v with { Patch = v.Patch + 1 }) < 0,
            print: v => "v" + v));
        await Assert.That(FailureMessageExamples.CounterexampleOf(e)).StartsWith("v");
    }
    // </snippet>

    [Test, Property("Objective", "C03-O3")]
    public async Task Check_Print_is_the_default_formatter()
    {
        // 기본 출력은 Check.Print입니다. 튜플은 (a, b), 짧은 목록은 [a, b] 형식입니다.
        await Assert.That(Check.Print((1, -2))).IsEqualTo("(1, -2)");
        await Assert.That(Check.Print<int[]>([1, 2, 3])).IsEqualTo("[1, 2, 3]");

        var e = ShouldFail.With(() => FailureMessageExamples.Pairs.Sample(
            (a, b) => FailureMessageExamples.DistanceRule(AbsDistanceBug1.Of, a, b),
            iter: 10_000,
            print: t => Check.Print(t)));
        await Assert.That(FailureMessageExamples.PairLine.IsMatch(FailureMessageExamples.CounterexampleOf(e))).IsTrue();
    }

    // <snippet id="C03-inner-exception">
    [Test, Property("Objective", "C03-O3")]
    public async Task InnerException_holds_the_original_exception()
    {
        // 차이가 정확히 int.MinValue가 되는 쌍만 고르면 Math.Abs가 OverflowException을 던집니다.
        var e = ShouldFail.With(() => Gen.Int[0, 1000].Sample(
            a => AbsDistanceBug1.Of(-a, int.MaxValue - a + 1) >= 0));

        // 원래 예외는 InnerException에 있고, 메시지에는 다시 적지 않습니다.
        await Assert.That(e.InnerException).IsTypeOf<OverflowException>();
        await Assert.That(e.Message).DoesNotContain(e.InnerException!.Message);
    }
    // </snippet>
}
