using CsCheck;
using CsCheckBook.C01.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C01.Examples;

[Property("Chapter", "C01")]
public class MidpointExamples
{
    static bool Between(int m, int a, int b) => Math.Min(a, b) <= m && m <= Math.Max(a, b);

    // <snippet id="C01-examples-pass-on-bug">
    [Test, Property("Objective", "C01-O1")]
    public async Task Hand_picked_examples_pass_on_the_buggy_midpoint()
    {
        // 작성자가 떠올린 작은 값만 고르면(선택 편향) 오버플로가 나는 큰 값은 검사하지 않습니다.
        (int A, int B, int Expected)[] examples = [(2, 4, 3), (-3, 3, 0), (0, 0, 0), (10, 11, 10)];
        foreach (var (a, b, expected) in examples)
        {
            await Assert.That(MidpointBug1.Of(a, b)).IsEqualTo(expected);
            await Assert.That(Midpoint.Of(a, b)).IsEqualTo(expected);
        }
    }
    // </snippet>

    // <snippet id="C01-property-finds-overflow">
    [Test, Property("Objective", "C01-O2")]
    public async Task Property_finds_the_overflow_that_examples_miss()
    {
        var pairs = Gen.Int.Select(Gen.Int);

        // 규칙: 중간값은 두 입력 사이에 있습니다. 정상 구현은 통과합니다.
        pairs.Sample((a, b) => Between(Midpoint.Of(a, b), a, b), iter: 10_000);

        // 같은 규칙이 버그 구현에서는 반례를 찾아 CsCheckException으로 실패합니다.
        // 넘치는 입력은 Gen.Int가 약 64번에 1번 내는 극값 근처라, 기본 100회로는 놓칠 수 있어 반복을 늘립니다.
        CsCheckException e = ShouldFail.With(() => pairs.Sample((a, b) => Between(MidpointBug1.Of(a, b), a, b), iter: 10_000));
        await Assert.That(e.Message).IsNotEmpty();
    }
    // </snippet>

    [Test, Property("Objective", "C01-O4")]
    public async Task Failure_reports_a_seed_that_reproduces_it()
    {
        var pairs = Gen.Int.Select(Gen.Int);
        bool Rule(int a, int b) => Between(MidpointBug1.Of(a, b), a, b);

        var first = ShouldFail.With(() => pairs.Sample(Rule, iter: 10_000));
        var seed = ShouldFail.SeedOf(first);

        // 같은 시드로 다시 실행하면 같은 반례에서 시작하므로 실패가 그대로 재현됩니다.
        var again = ShouldFail.With(() => pairs.Sample(Rule, seed: seed, iter: 1));
        await Assert.That(first.Message).Contains(seed);
        await Assert.That(again).IsNotNull();
    }
}
