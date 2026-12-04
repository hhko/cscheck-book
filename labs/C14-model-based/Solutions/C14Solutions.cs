using CsCheck;
using CsCheckBook.C14.Examples;
using CsCheckBook.C14.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C14.Solutions;

/// <summary>모델 클래스(RingProbe, RingModel, SieveModel)는 Examples/Models.cs의 것을 씁니다.</summary>
public class C14Solutions
{
    static Gen<(RingProbe, RingModel)> Initial(Func<int, RingBuffer> create) =>
        Gen.Int[1, 4].Select(c =>
        {
            var probe = new RingProbe(create(c));
            return (probe, new RingModel(c, probe));
        });

    static readonly GenOperation<RingProbe, RingModel> Put =
        Gen.Int[0, 9].Operation<RingProbe, RingModel>(x => $"Put {x}", (a, x) => a.Ring.Put(x), (m, x) => m.Put(x));
    static readonly GenOperation<RingProbe, RingModel> Take =
        Gen.Operation<RingProbe, RingModel>("Take", a => a.Take(), m => m.Take());
    static bool Same(RingProbe a, RingModel m) => Check.Equal(a.Ring.ToArray(), [.. m.Items]);

    [Test, Property("Exercise", "C14-E1"), Property("Objective", "C14-O1")]
    public void Ring_buffer_model()
    {
        Initial(c => new RingBuffer(c)).SampleModelBased(Put, Take, equal: Same);
    }

    [Test, Property("Exercise", "C14-E2"), Property("Objective", "C14-O1"), Property("Objective", "C14-O3")]
    public async Task Ring_buffer_bug_minimal_operations()
    {
        var e = ShouldFail.With(() => Initial(RingBufferBug1.Create).SampleModelBased(Put, Take, equal: Same, iter: 100_000));

        // 최소 반례: 용량 2에 서로 다른 값을 섞어 Put 세 번(가득 찬 뒤 한 번 더). 예: [Put 0, Put 1, Put 0].
        var operations = e.Message.Split('\n').Single(l => l.Contains("Operations: "));
        await Assert.That(operations.Split("Put").Length - 1).IsEqualTo(3);
        await Assert.That(operations).DoesNotContain("Take");
    }

    [Test, Property("Exercise", "C14-E3"), Property("Objective", "C14-O1"), Property("Objective", "C14-O2")]
    public async Task Sieve_cache_bug()
    {
        static Gen<(SieveLruCache<int, int>, SieveModel)> Initial(Func<SieveLruCache<int, int>> create) =>
            Gen.Const(() => (create(), new SieveModel(4)));
        var get = Gen.Int[1, 5].Operation<SieveLruCache<int, int>, SieveModel>(k => $"Get {k}",
            (a, k) => a.GetOrAdd(k, x => x), (m, k) => m.GetOrAdd(k));
        static bool SameKeys(SieveLruCache<int, int> a, SieveModel m) => Check.EqualUnordered(a.Keys, m.Keys);

        Initial(() => new SieveLruCache<int, int>(4)).SampleModelBased(get, equal: SameKeys);
        var e = ShouldFail.With(() => Initial(() => SieveLruCacheBug1.Create<int, int>(4)).SampleModelBased(get, equal: SameKeys, iter: 10_000));

        // 반례: 조회로 방문 비트를 켠 키가 축출을 거친 뒤에도 비트가 남아, 나중 축출에서 다른 키가 밀려나는 순서.
        // 모든 순서를 따져 보면 가장 짧은 반례도 연산 9개입니다(예: [Get 1, Get 1, Get 2, Get 2, Get 3, Get 3, Get 4, Get 5, Get 4]).
        var operations = e.Message.Split('\n').Single(l => l.Contains("Operations: "));
        await Assert.That(operations.Split("Get").Length - 1).IsGreaterThanOrEqualTo(9);
    }

    [Test, Property("Exercise", "C14-E4"), Property("Objective", "C14-O3")]
    public void Properties_kill_all_ring_buffer_mutants()
    {
        MutantAssert.KillsAll<Func<int, RingBuffer>>(
            create => Initial(create).SampleModelBased(Put, Take, equal: Same, iter: 1_000),
            c => new RingBuffer(c),
            RingBufferMutants.All);
    }
}
