using System.Collections.Concurrent;

namespace CsCheckBook.C17.Sut;

/// <summary>
/// 같은 키에 대한 동시 요청을 하나로 합치는 비동기 캐시(single flight)입니다.
/// 키마다 원본 호출 Task를 하나만 만들고, 나중 요청은 그 Task를 함께 기다립니다. 캐시 쇄도(stampede)를 막습니다.
/// </summary>
public sealed class SingleFlightCache<K, V> where K : notnull
{
    readonly ConcurrentDictionary<K, Lazy<Task<V>>> flights = [];

    public Task<V> GetOrAddAsync(K key, Func<K, Task<V>> load) =>
        flights.GetOrAdd(key, k => new Lazy<Task<V>>(() => load(k))).Value;
}

/// <summary>값이 있는지 본 뒤 없으면 원본을 부릅니다. 원본을 기다리는 동안 들어온 같은 키 요청도 원본을 또 부릅니다.</summary>
public sealed class SingleFlightCacheBug1<K, V> where K : notnull
{
    readonly ConcurrentDictionary<K, V> values = [];

    public async Task<V> GetOrAddAsync(K key, Func<K, Task<V>> load)
    {
        if (values.TryGetValue(key, out var cached)) return cached;
        var value = await load(key);
        values[key] = value;
        return value;
    }
}
