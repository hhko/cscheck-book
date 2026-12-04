namespace CsCheckBook.C14.Sut;

/// <summary>
/// SIEVE 축출 캐시(upstream Tests/SieveLruCache.cs를 LinkedList로 다시 쓴 것)입니다.
/// 새 키는 머리(가장 새 것)에 넣고, 조회된 키는 방문 비트를 켭니다. 가득 차면 손(hand)이 꼬리 쪽에서 머리 쪽으로 움직이며
/// 방문 비트가 켜진 항목은 비트만 끄고 지나가고, 꺼진 항목을 축출합니다.
/// </summary>
public sealed class SieveLruCache<K, V>(int capacity) where K : notnull
{
    sealed class Entry(K key, V value)
    {
        public K Key => key;
        public V Value { get; set; } = value;
        public bool Visited { get; set; }
    }

    readonly Dictionary<K, LinkedListNode<Entry>> map = [];
    readonly LinkedList<Entry> queue = []; // First = 머리(가장 새 것), Last = 꼬리(가장 오래된 것)
    LinkedListNode<Entry>? hand;

    internal bool ClearVisited { get; init; } = true;

    public int Count => map.Count;
    public IEnumerable<K> Keys => [.. map.Keys];

    public bool TryGetValue(K key, out V value)
    {
        if (map.TryGetValue(key, out var node))
        {
            node.Value.Visited = true;
            value = node.Value.Value;
            return true;
        }
        value = default!;
        return false;
    }

    public void Set(K key, V value)
    {
        if (map.TryGetValue(key, out var node))
        {
            node.Value.Value = value;
            return;
        }
        if (map.Count == capacity) Evict();
        map[key] = queue.AddFirst(new Entry(key, value));
    }

    public V GetOrAdd(K key, Func<K, V> factory)
    {
        if (TryGetValue(key, out var value)) return value;
        value = factory(key);
        Set(key, value);
        return value;
    }

    void Evict()
    {
        var node = hand ?? queue.Last!;
        var steps = 0;
        while (node.Value.Visited && steps++ < queue.Count)
        {
            if (ClearVisited) node.Value.Visited = false;
            node = node.Previous ?? queue.Last!;
        }
        hand = node.Previous;
        map.Remove(node.Value.Key);
        queue.Remove(node);
    }
}

/// <summary>축출할 때 방문 비트를 끄지 않습니다. 한 번 조회된 키가 계속 보호되어 새 키가 먼저 밀려납니다.</summary>
public static class SieveLruCacheBug1
{
    public static SieveLruCache<K, V> Create<K, V>(int capacity) where K : notnull => new(capacity) { ClearVisited = false };
}
