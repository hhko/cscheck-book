using CsCheck;
using CsCheckBook.C12.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C12.Examples;

[Property("Chapter", "C12")]
public class ShrinkStyleExamples
{
    /// <summary>
    /// 트리(경로 탐색) 방식 축소를 흉내 냅니다. 한 번에 한 축만 1씩 줄여 보고, 여전히 실패하는 이웃이 없으면 멈춥니다.
    /// Arb 방식(생성기와 축소기를 따로 쓰는 방식)의 손으로 짠 축소기도 대개 이렇게 축마다 줄입니다.
    /// </summary>
    static (int, int, int) AxisShrink((int A, int B, int C) start, Func<int, int, int, bool> passes)
    {
        var current = start;
        while (true)
        {
            (int, int, int)[] neighbours = [(current.A - 1, current.B, current.C), (current.A, current.B - 1, current.C), (current.A, current.B, current.C - 1)];
            var next = neighbours.Where(n => n.Item1 >= 0 && n.Item2 >= 0 && n.Item3 >= 0)
                .Cast<(int A, int B, int C)?>()
                .FirstOrDefault(n => !passes(n!.Value.A, n.Value.B, n.Value.C));
            if (next is null) return current;
            current = next.Value;
        }
    }

    // <snippet id="C12-shrink-styles">
    [Test, Property("Objective", "C12-O2")]
    public async Task Monte_carlo_shrinks_where_axis_shrinking_gets_stuck()
    {
        // 세 수가 같을 때만 실패합니다. 한 축만 바꾸면 같음이 깨지므로 축 방향 축소는 (7, 7, 7)에서 멈춥니다.
        var stuck = AxisShrink((7, 7, 7), ShrinkTargets.NotAllEqualFromThree);
        await Assert.That(stuck).IsEqualTo((7, 7, 7));

        // CsCheck는 축을 따라가지 않고 더 작은 값을 통째로 새로 만듭니다. 그래서 (3, 3, 3)까지 갑니다.
        // 대가는 반복 횟수입니다. 세 수가 같을 확률이 낮아 skipped가 많습니다.
        var e = ShouldFail.With(() => Gen.Int[0, 20].Select(Gen.Int[0, 20], Gen.Int[0, 20])
            .Sample(ShrinkTargets.NotAllEqualFromThree, iter: 300_000));
        await Assert.That(Counterexample.LastLine(e)).IsEqualTo("(3, 3, 3)");
    }
    // </snippet>
}
