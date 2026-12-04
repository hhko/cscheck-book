using CsCheck;
using CsCheckBook.C14.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C14.Examples;

[Property("Chapter", "C14")]
public class ModelBasedExamples
{
    /// <summary>용량 1~4의 빈 버퍼와 모델을 함께 만듭니다. Gen.Const 대신 Select를 써서 실행마다 새 인스턴스를 받습니다.</summary>
    internal static Gen<(RingProbe, RingModel)> Initial(Func<int, RingBuffer> create) =>
        Gen.Int[1, 4].Select(c =>
        {
            var probe = new RingProbe(create(c));
            return (probe, new RingModel(c, probe));
        });

    // <snippet id="C14-operations">
    internal static readonly GenOperation<RingProbe, RingModel> Put =
        Gen.Int[0, 9].Operation<RingProbe, RingModel>(x => $"Put {x}", (a, x) => a.Ring.Put(x), (m, x) => m.Put(x));

    internal static readonly GenOperation<RingProbe, RingModel> Take =
        Gen.Operation<RingProbe, RingModel>("Take", a => a.Take(), m => m.Take());

    internal static bool SameContents(RingProbe a, RingModel m) => Check.Equal(a.Ring.ToArray(), [.. m.Items]);
    // </snippet>

    // <snippet id="C14-sample-model-based">
    [Test, Property("Objective", "C14-O1")]
    public void Ring_buffer_behaves_like_its_model()
    {
        // 연산 배열을 생성해 실제 구현과 모델에 차례로 적용하고, 끝에서 상태를 비교합니다.
        Initial(c => new RingBuffer(c)).SampleModelBased(Put, Take, equal: SameContents);
    }
    // </snippet>

    [Test, Property("Objective", "C14-O1")]
    public void GenOperation_Create_is_the_same_as_Operation()
    {
        // GenOperation.Create는 Gen.Operation과 같은 연산을 만드는 다른 진입점입니다.
        var put = GenOperation.Create<RingProbe, RingModel, int>(Gen.Int[0, 9], x => $"Put {x}", (a, x) => a.Ring.Put(x), (m, x) => m.Put(x));
        var take = GenOperation.Create<RingProbe, RingModel>("Take", a => a.Take(), m => m.Take());
        Initial(c => new RingBuffer(c)).SampleModelBased(put, take, equal: SameContents);
    }

    [Test, Property("Objective", "C14-O1")]
    public async Task Model_based_test_finds_the_overwrite_bug()
    {
        var e = ShouldFail.With(() => Initial(RingBufferBug1.Create).SampleModelBased(Put, Take, equal: SameContents, iter: 100_000));
        await Assert.That(e.Message).Contains("Operations: ");
    }

    [Test, Property("Objective", "C14-O1")]
    public async Task Sieve_cache_finds_the_visited_bit_bug()
    {
        // upstream SieveLruCacheTests.SampleModelBased와 같은 구성입니다: 키 1~5, 용량 4, 같은 정책의 단순한 모델.
        static Gen<(SieveLruCache<int, int>, SieveModel)> Initial(Func<SieveLruCache<int, int>> create) =>
            Gen.Const(() => (create(), new SieveModel(4)));
        var get = Gen.Int[1, 5].Operation<SieveLruCache<int, int>, SieveModel>(k => $"Get {k}", (a, k) => a.GetOrAdd(k, x => x), (m, k) => m.GetOrAdd(k));
        static bool SameKeys(SieveLruCache<int, int> a, SieveModel m) => Check.EqualUnordered(a.Keys, m.Keys);

        Initial(() => new SieveLruCache<int, int>(4)).SampleModelBased(get, equal: SameKeys);
        var e = ShouldFail.With(() => Initial(() => SieveLruCacheBug1.Create<int, int>(4))
            .SampleModelBased(get, equal: SameKeys, iter: 10_000));
        await Assert.That(e.Message).Contains("Get ");
    }
}
