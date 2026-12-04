using System.Collections.Concurrent;

namespace CsCheckBook.C17.Sut;

/// <summary>비동기 키-값 저장소입니다. 각 호출은 한 번 양보(await)한 뒤 일을 합니다.</summary>
public sealed class AsyncStore
{
    readonly ConcurrentDictionary<int, string> data = [];

    public async Task SetAsync(int key, string value)
    {
        await Task.Yield();
        data[key] = value;
    }

    public async Task<string?> GetAsync(int key)
    {
        await Task.Yield();
        return data.TryGetValue(key, out var value) ? value : null;
    }

    public async Task<bool> RemoveAsync(int key)
    {
        await Task.Yield();
        return data.TryRemove(key, out _);
    }

    /// <summary>키 순으로 정렬한 현재 내용입니다.</summary>
    public (int Key, string Value)[] Snapshot() => [.. data.OrderBy(p => p.Key).Select(p => (p.Key, p.Value))];
}
