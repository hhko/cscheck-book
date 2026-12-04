using CsCheck;
using CsCheckBook.C17.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C17.Examples;

[Property("Chapter", "C17")]
public class SingleFlightExamples
{
    /// <summary>같은 키로 동시에 10번 요청하고, 원본 호출 수를 돌려줍니다.</summary>
    internal static async Task<int> LoadsForConcurrentRequests(Func<int, Func<int, Task<int>>, Task<int>> getOrAdd, int key)
    {
        var loads = 0;
        async Task<int> Load(int k)
        {
            Interlocked.Increment(ref loads);
            await Task.Delay(1);
            return k * 10;
        }
        var results = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Task.Run(() => getOrAdd(key, Load))));
        return results.All(r => r == key * 10) ? loads : -1;
    }

    // <snippet id="C17-single-flight">
    [Test, Property("Objective", "C17-O3")]
    public async Task Concurrent_requests_share_one_load()
    {
        // upstream CacheTests.Cache_GetOrAdd_StampedeFree와 같은 생각입니다: 같은 키 동시 요청에 원본은 한 번만 불립니다.
        await Gen.Int[0, 100].SampleAsync(async key =>
        {
            var cache = new SingleFlightCache<int, int>();
            return await LoadsForConcurrentRequests(cache.GetOrAddAsync, key) == 1;
        });
    }
    // </snippet>

    [Test, Property("Objective", "C17-O3")]
    public async Task Stampede_check_finds_the_repeated_loads()
    {
        var e = await ShouldFail.WithAsync(() => Gen.Int[0, 100].SampleAsync(async key =>
        {
            var cache = new SingleFlightCacheBug1<int, int>();
            return await LoadsForConcurrentRequests(cache.GetOrAddAsync, key) == 1;
        }));
        await Assert.That(e.Message).IsNotEmpty();
    }

    /// <summary>SampleParallel의 상태: 캐시와 원본 호출 수.</summary>
    sealed class Fixture(bool singleFlight)
    {
        readonly SingleFlightCache<int, int> good = new();
        readonly SingleFlightCacheBug1<int, int> bad = new();
        int loads;
        public int Loads => loads;

        async Task<int> Load(int k)
        {
            Interlocked.Increment(ref loads);
            await Task.Delay(1);
            return k;
        }

        public int Get(int key) => (singleFlight ? good.GetOrAddAsync(key, Load) : bad.GetOrAddAsync(key, Load)).GetAwaiter().GetResult();
    }

    // <snippet id="C17-wait-inside-sync-operation">
    [Test, Property("Objective", "C17-O3")]
    public async Task Wait_for_the_task_inside_a_synchronous_operation()
    {
        // SampleParallel은 연산을 동기로 실행합니다. async 람다를 넘기면 첫 await에서 연산이 "끝난" 것으로 보여
        // 병렬 실행과 순차 실행을 비교하는 의미가 사라집니다. 그래서 5.0부터 Gen.Operation에 async 람다를 넘기면 컴파일 오류이고,
        // 연산 안에서 Task를 기다립니다(GetAwaiter().GetResult()).
        var get = Gen.Int[1, 2].Operation<Fixture>(k => $"Get({k})", (f, k) => f.Get(k));
        Gen.Const(() => new Fixture(singleFlight: true))
            .SampleParallel(get, equal: (a, b) => a.Loads == b.Loads, maxSequentialOperations: 0, iter: 200);

        var e = ShouldFail.With(() => Gen.Const(() => new Fixture(singleFlight: false))
            .SampleParallel(get, equal: (a, b) => a.Loads == b.Loads, maxSequentialOperations: 0, iter: 1_000));
        await Assert.That(e.Message).Contains("Get(");
    }
    // </snippet>
}
