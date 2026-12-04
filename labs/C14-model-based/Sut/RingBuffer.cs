namespace CsCheckBook.C14.Sut;

/// <summary>고정 크기 원형 버퍼입니다. 가득 차면 가장 오래된 값을 덮어씁니다.</summary>
public sealed class RingBuffer(int capacity)
{
    readonly int[] items = new int[capacity];
    int head;

    internal RingRules Rules { get; init; } = RingRules.Correct;

    public int Capacity => capacity;
    public int Count { get; private set; }

    public void Put(int value)
    {
        var index = Rules.WrapWrite ? (head + Count) % capacity : head + Count;
        if (Count == capacity - Rules.FullOffset)
        {
            // 가득 참: 가장 오래된 자리(head)에 쓰고 head를 한 칸 옮깁니다.
            items[Rules.WrapWrite ? head : index] = value;
            if (Rules.AdvanceHeadWhenFull) head = (head + 1) % capacity;
            Count = Math.Min(capacity, Count + Rules.FullOffset);
        }
        else
        {
            items[index] = value;
            Count++;
        }
    }

    public bool TryTake(out int value)
    {
        if (Count == 0)
        {
            value = 0;
            return false;
        }
        value = items[(head + Rules.ReadOffset) % capacity];
        if (Rules.AdvanceHeadOnTake) head = (head + 1) % capacity;
        Count--;
        return true;
    }

    /// <summary>오래된 값부터 차례로 돌려줍니다.</summary>
    public int[] ToArray() => [.. Enumerable.Range(0, Count).Select(i => items[(head + i) % capacity])];
}

/// <summary>정상 구현은 Correct이고, 버그와 뮤턴트는 한 규칙씩 바꿉니다.</summary>
internal readonly record struct RingRules(bool AdvanceHeadWhenFull, bool WrapWrite, int FullOffset, int ReadOffset, bool AdvanceHeadOnTake)
{
    public static RingRules Correct => new(AdvanceHeadWhenFull: true, WrapWrite: true, FullOffset: 0, ReadOffset: 0, AdvanceHeadOnTake: true);
}

/// <summary>가득 찬 뒤 덮어쓸 때 head를 옮기지 않아, 방금 쓴 값이 가장 오래된 값으로 취급됩니다.</summary>
public static class RingBufferBug1
{
    public static RingBuffer Create(int capacity) => new(capacity) { Rules = RingRules.Correct with { AdvanceHeadWhenFull = false } };
}

/// <summary>인덱스 계산을 한 군데씩 바꾼 뮤턴트입니다.</summary>
public static class RingBufferMutants
{
    public static IReadOnlyList<(string Name, Func<int, RingBuffer> Create)> All { get; } =
    [
        ("읽기 위치를 head+1로", c => new RingBuffer(c) { Rules = RingRules.Correct with { ReadOffset = 1 } }),
        ("쓰기 위치에서 % capacity 누락", c => new RingBuffer(c) { Rules = RingRules.Correct with { WrapWrite = false } }),
        ("가득 참을 한 칸 일찍 판정", c => new RingBuffer(c) { Rules = RingRules.Correct with { FullOffset = 1 } }),
        ("꺼낸 뒤 head를 옮기지 않음", c => new RingBuffer(c) { Rules = RingRules.Correct with { AdvanceHeadOnTake = false } }),
    ];
}
