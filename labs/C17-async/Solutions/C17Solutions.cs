using CsCheck;
using CsCheckBook.C17.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C17.Solutions;

public class C17Solutions
{
    [Test, Property("Exercise", "C17-E1"), Property("Objective", "C17-O1"), Property("Objective", "C17-O2")]
    public async Task Async_store_properties()
    {
        await Gen.Select(Gen.Int[0, 9], Gen.String[1, 4]).SampleAsync(async (k, v) =>
        {
            var store = new AsyncStore();
            await store.SetAsync(k, v);
            return await store.GetAsync(k) == v;
        });

        static (int, string)[] Sorted(Dictionary<int, string> m) => [.. m.OrderBy(p => p.Key).Select(p => (p.Key, p.Value))];
        await Gen.Const(() => Task.FromResult((new AsyncStore(), (Dictionary<int, string>)[])))
            .SampleModelBasedAsync(
                Gen.Select(Gen.Int[0, 5], Gen.String[1, 3]).Operation<AsyncStore, Dictionary<int, string>>(
                    async (s, t) => await s.SetAsync(t.Item1, t.Item2),
                    (m, t) => { m[t.Item1] = t.Item2; return Task.CompletedTask; }),
                Gen.Int[0, 5].Operation<AsyncStore, Dictionary<int, string>>(
                    async (s, k) => await s.RemoveAsync(k),
                    (m, k) => { m.Remove(k); return Task.CompletedTask; }),
                equal: (s, m) => Check.Equal(s.Snapshot(), Sorted(m)));
    }

    [Test, Property("Exercise", "C17-E2"), Property("Objective", "C17-O3")]
    public async Task Single_flight_bug()
    {
        static async Task<int> Loads(Func<int, Func<int, Task<int>>, Task<int>> getOrAdd, int key)
        {
            var loads = 0;
            async Task<int> Load(int k)
            {
                Interlocked.Increment(ref loads);
                await Task.Delay(1);
                return k;
            }
            await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Task.Run(() => getOrAdd(key, Load))));
            return loads;
        }

        await Gen.Int[0, 100].SampleAsync(async k => await Loads(new SingleFlightCache<int, int>().GetOrAddAsync, k) == 1);

        var loadsSeen = 0;
        await ShouldFail.WithAsync(() => Gen.Int[0, 100].SampleAsync(async k =>
        {
            var n = await Loads(new SingleFlightCacheBug1<int, int>().GetOrAddAsync, k);
            Interlocked.Exchange(ref loadsSeen, n);
            return n == 1;
        }));

        // 반례: 아무 키(축소하면 0)나 같은 키를 동시에 요청하면 원본이 2번 이상 불립니다.
        await Assert.That(loadsSeen).IsGreaterThan(1);
    }
}
