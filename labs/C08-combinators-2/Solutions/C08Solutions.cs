using CsCheck;
using CsCheckBook.C08.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C08.Solutions;

public class C08Solutions
{
    static readonly Gen<Interval[]> Intervals =
        (from start in Gen.Int[0, 40]
         from end in Gen.Int[start, start + 8]
         select new Interval(start, end)).Array[0, 8];

    static bool Covers(IEnumerable<Interval> xs, int p) => xs.Any(i => i.Start <= p && p <= i.End);
    static bool SamePoints(Interval[] a, Interval[] b) => Enumerable.Range(-1, 52).All(p => Covers(a, p) == Covers(b, p));
    static bool Separated(Interval[] r) => r.Zip(r.Skip(1)).All(p => p.First.End < p.Second.Start);

    [Test, Property("Exercise", "C08-E1"), Property("Objective", "C08-O1"), Property("Objective", "C08-O2")]
    public void Merged_intervals_cover_the_same_points()
    {
        Intervals.Sample(xs => SamePoints(IntervalMerge.Merge(xs), xs));
    }

    [Test, Property("Exercise", "C08-E2"), Property("Objective", "C08-O1")]
    public async Task Separation_rule_finds_the_merge_bug()
    {
        Interval[] counterexample = [];
        ShouldFail.With(() => Intervals.Sample(xs => Separated(IntervalMergeBug1.Merge(xs)),
            print: xs => { counterexample = xs; return Check.Print(xs); }));

        // 반례: 끝점을 공유하는 두 구간(예: [[0, 0], [0, 0]]). 버그는 Start == End인 맞닿음을 합치지 않습니다.
        var merged = IntervalMergeBug1.Merge(counterexample);
        await Assert.That(merged.Zip(merged.Skip(1)).Any(p => p.First.End == p.Second.Start)).IsTrue();
    }

    [Test, Property("Exercise", "C08-E3"), Property("Objective", "C08-O2"), Property("Objective", "C08-O3")]
    public void Properties_kill_all_merge_mutants()
    {
        var cases = Intervals.SelectMany(xs => Gen.Shuffle(xs).Select(shuffled => (xs, shuffled)));
        MutantAssert.KillsAll<Func<IEnumerable<Interval>, Interval[]>>(
            merge => cases.Sample(t =>
            {
                var r = merge(t.xs);
                return Separated(r) && SamePoints(r, t.xs) && r.SequenceEqual(merge(t.shuffled));
            }),
            IntervalMerge.Merge,
            IntervalMergeMutants.All);
    }
}
