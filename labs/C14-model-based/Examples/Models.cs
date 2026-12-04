using CsCheck;
using CsCheckBook.C14.Sut;

namespace CsCheckBook.C14.Examples;

// <snippet id="C14-models">
/// <summary>실제 원형 버퍼와 마지막 TryTake 결과를 함께 담습니다. 모델 연산이 이 값을 보고 반환값을 비교합니다.</summary>
public sealed class RingProbe(RingBuffer ring)
{
    public RingBuffer Ring => ring;
    public int? LastTake { get; set; }

    public void Take() => LastTake = ring.TryTake(out var v) ? v : null;

    public override string ToString() => Check.Print(ring.ToArray());
}

/// <summary>원형 버퍼의 모델: 앞에서 빼고 뒤에 넣는 List입니다. 가득 차면 맨 앞을 버립니다.</summary>
public sealed class RingModel(int capacity, RingProbe actual)
{
    public List<int> Items { get; } = [];
    public int Capacity => capacity;

    public void Put(int value)
    {
        if (Items.Count == capacity) Items.RemoveAt(0);
        Items.Add(value);
    }

    /// <summary>모델에서 꺼내고, 같은 연산에서 실제 구현이 돌려준 값과 비교합니다(BP-008).</summary>
    public void Take()
    {
        int? expected = Items.Count == 0 ? null : Items[0];
        if (Items.Count > 0) Items.RemoveAt(0);
        if (actual.LastTake != expected)
            throw new InvalidOperationException($"TryTake 반환값이 다릅니다: 실제 {actual.LastTake}, 모델 {expected}");
    }

    public override string ToString() => Check.Print(Items);
}

/// <summary>SIEVE 캐시의 모델: 오래된 것부터 담은 List와 손 위치(인덱스)로 같은 정책을 그대로 씁니다.</summary>
public sealed class SieveModel(int capacity)
{
    readonly List<(int Key, bool Visited)> entries = []; // 0 = 가장 오래된 것
    int? hand;

    public IEnumerable<int> Keys => entries.Select(e => e.Key);

    public int GetOrAdd(int key)
    {
        var i = entries.FindIndex(e => e.Key == key);
        if (i >= 0)
        {
            entries[i] = (key, true);
            return key;
        }
        if (entries.Count == capacity)
        {
            var j = hand ?? 0;
            while (entries[j].Visited)
            {
                entries[j] = (entries[j].Key, false);
                j = j + 1 == entries.Count ? 0 : j + 1;
            }
            entries.RemoveAt(j);
            hand = j < entries.Count ? j : null;
        }
        entries.Add((key, false));
        return key;
    }
}
// </snippet>
