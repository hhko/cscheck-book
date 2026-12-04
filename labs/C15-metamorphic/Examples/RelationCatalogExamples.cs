using CsCheck;
using CsCheckBook.C15.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C15.Examples;

/// <summary>자주 쓰는 메타모픽 관계 카탈로그: 순서 무관, 부호 대칭, 분할, 병합, 단조성.</summary>
[Property("Chapter", "C15")]
public class RelationCatalogExamples
{
    static readonly Gen<int[]> Values = Gen.Int[-1_000, 1_000].Array[1, 20];

    // <snippet id="C15-relation-catalog">
    [Test, Property("Objective", "C15-O2")]
    public void Order_independence()
    {
        // f(섞은 입력) = f(입력)
        Values.SelectMany(xs => Gen.Shuffle(xs).Select(s => (xs, s)))
            .Sample(t => Statistics.Median(t.xs) == Statistics.Median(t.s));
    }

    [Test, Property("Objective", "C15-O2")]
    public void Sign_symmetry()
    {
        // f(-입력) = -f(입력)
        Values.Sample(xs => Statistics.Median([.. xs.Select(x => -x)]) == -Statistics.Median(xs));
    }

    [Test, Property("Objective", "C15-O2")]
    public void Split_and_merge()
    {
        // 두 부분을 합친 중앙값은 두 부분 중앙값 사이에 있습니다.
        Values.Select(Values).Sample((a, b) =>
        {
            var (ma, mb, merged) = (Statistics.Median(a), Statistics.Median(b), Statistics.Median([.. a, .. b]));
            return Math.Min(ma, mb) <= merged && merged <= Math.Max(ma, mb);
        });
    }

    [Test, Property("Objective", "C15-O2")]
    public void Monotonicity()
    {
        // 입력 하나를 키우면 결과는 줄지 않습니다.
        Values.Select(Gen.Int[0, 100]).Sample((xs, bump) =>
            Statistics.Median([xs[0] + bump, .. xs[1..]]) >= Statistics.Median(xs));
    }
    // </snippet>
}
