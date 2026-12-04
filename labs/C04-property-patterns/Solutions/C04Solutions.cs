using CsCheck;
using CsCheckBook.C04.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C04.Solutions;

public class C04Solutions
{
    [Test, Property("Exercise", "C04-E1"), Property("Objective", "C04-O1")]
    public void Varint_round_trips_and_slug_is_idempotent()
    {
        Gen.Long.Sample(n => Varint.Decode(Varint.Encode((ulong)n), out _) == (ulong)n);
        Gen.String.Sample(s => Slug.Of(Slug.Of(s)) == Slug.Of(s));
    }

    [Test, Property("Exercise", "C04-E2"), Property("Objective", "C04-O2")]
    public void Solver_roots_are_close_to_generated_roots()
    {
        static bool Close(double x, double y) => Check.AreClose(1e-5, 1e-7, x, y);
        var root = Gen.Double[-100, 100];
        Gen.Select(root, root).Sample((r1, r2) =>
        {
            var (low, high) = QuadraticSolver.Roots(1, -(r1 + r2), r1 * r2);
            return Close(low, Math.Min(r1, r2)) && Close(high, Math.Max(r1, r2));
        });
    }

    [Test, Property("Exercise", "C04-E3"), Property("Objective", "C04-O1")]
    public async Task Round_trip_finds_the_run_length_bug()
    {
        var runs = Gen.Select(Gen.Byte[0, 3], Gen.Int[1, 600]).Array[0, 4]
            .Select(rs => rs.SelectMany(r => Enumerable.Repeat(r.Item1, r.Item2)).ToArray());
        byte[] counterexample = [];
        var e = ShouldFail.With(() => runs.Sample(
            data => RunLengthBug1.Decode(RunLengthBug1.Encode(data)).AsSpan().SequenceEqual(data),
            print: data => { counterexample = data; return Check.Print(data); }));

        // print는 실패 메시지를 만들 때 반례로 불립니다. 반례에는 같은 바이트가 255개를 넘게 이어지는 구간이 있습니다
        // (축소하면 보통 0이 256개).
        await Assert.That(e.Message).IsNotEmpty();
        await Assert.That(MaxRun(counterexample)).IsGreaterThan(255);
    }

    static int MaxRun(byte[] data)
    {
        var (best, current) = (0, 0);
        for (var i = 0; i < data.Length; i++)
        {
            current = i > 0 && data[i] == data[i - 1] ? current + 1 : 1;
            best = Math.Max(best, current);
        }
        return best;
    }

    [Test, Property("Exercise", "C04-E4"), Property("Objective", "C04-O1"), Property("Objective", "C04-O4")]
    public void Properties_kill_all_sorting_mutants()
    {
        static bool Sorted(int[] a) => a.Zip(a.Skip(1)).All(p => p.First <= p.Second);
        MutantAssert.KillsAll<Func<int[], int[]>>(
            sort => Gen.Int.Array.Sample(a =>
            {
                var r = sort(a);
                return Sorted(r) && r.Order().SequenceEqual(a.Order());
            }),
            Sorting.InsertionSort,
            SortingMutants.All);
    }
}
