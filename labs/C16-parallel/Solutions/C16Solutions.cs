using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.C16.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C16.Solutions;

public partial class C16Solutions
{
    static readonly GenOperation<Counter> Inc = Gen.Operation<Counter>("Inc", c => c.Increment());
    static bool Same(Counter a, Counter b) => a.Value == b.Value;

    [Test, Property("Exercise", "C16-E1"), Property("Objective", "C16-O2"), Property("Objective", "C16-O4")]
    public async Task Racy_counter_is_not_linearizable()
    {
        Gen.Const<Counter>(() => new AtomicCounter()).SampleParallel(Inc, equal: Same, iter: 500);

        var e = ShouldFail.With(() => Gen.Const<Counter>(() => new RacyCounter()).SampleParallel(Inc, equal: Same,
            print: c => c.Value.ToString(System.Globalization.CultureInfo.InvariantCulture), iter: 2_000));

        // 반례: 병렬 Inc 여러 개가 같은 값을 읽어, 최종 값이 Inc 횟수보다 작습니다(예: 병렬 [Inc, Inc] → 1).
        await Assert.That(e.Message).Contains("Parallel Operations: [Inc, Inc");
    }

    static readonly GenOperation<LockFreeStack> Push = Gen.Int[0, 9].Operation<LockFreeStack>(i => $"Push({i})", (s, i) => s.Push(i));
    static readonly GenOperation<LockFreeStack> Pop = Gen.Operation<LockFreeStack>("TryPop()", s => s.TryPop(out _));
    static bool SameItems(LockFreeStack a, LockFreeStack b) => Check.Equal(a.ToArray(), b.ToArray());

    [GeneratedRegex(@"On Threads: \[(?<ids>[^\]]*)\]")]
    private static partial Regex Threads { get; }

    [Test, Property("Exercise", "C16-E2"), Property("Objective", "C16-O3"), Property("Objective", "C16-O4")]
    public async Task Lock_free_stack_race_and_replay()
    {
        var stacks = Gen.Const(LockFreeStackBug1.Create);
        var e = ShouldFail.With(() => stacks.SampleParallel(Push, Pop, equal: SameItems,
            print: s => Check.Print(s.ToArray()), iter: 2_000));

        // 반례: 같은 머리를 읽은 Pop 둘(같은 값을 두 번 꺼냄)이나, Pop과 Push가 겹쳐 Push한 값이 사라지는 병렬 순서.
        var seed = ShouldFail.SeedOf(e) + "[" + Threads.Match(e.Message).Groups["ids"].Value.Replace(" ", "", StringComparison.Ordinal) + "]";
        var replayed = ShouldFail.With(() => stacks.SampleParallel(Push, Pop, equal: SameItems, seed: seed, iter: 1, replay: 1_000));
        await Assert.That(replayed.Message).Contains("TryPop()");
    }

    [Test, Property("Exercise", "C16-E3"), Property("Objective", "C16-O1"), Property("Objective", "C16-O2")]
    public void Model_version_parallel_test()
    {
        Gen.Const(() => (new LockFreeStack(), new Stack<int>()))
            .SampleParallel(
                Gen.Int[0, 9].Operation<LockFreeStack, Stack<int>>(i => $"Push({i})", (s, i) => s.Push(i), (m, i) => m.Push(i)),
                Gen.Operation<LockFreeStack, Stack<int>>("TryPop()", s => s.TryPop(out _), m => m.TryPop(out _)),
                equal: (s, m) => Check.Equal(s.ToArray(), [.. m]));
    }
}
