namespace CsCheckBook.C25.Sut;

/// <summary>크기 제한 큐입니다. 가득 차면 넣기를 거절하고, 비어 있으면 꺼내기를 거절합니다.</summary>
public class BoundedQueue<T>(int capacity)
{
    readonly List<T> items = [];

    public int Capacity => capacity;
    public int Count => items.Count;

    protected virtual bool IsFull => items.Count >= capacity;

    public bool TryEnqueue(T item)
    {
        if (IsFull) return false;
        items.Add(item);
        return true;
    }

    public bool TryDequeue(out T item)
    {
        if (items.Count == 0)
        {
            item = default!;
            return false;
        }
        item = items[0];
        items.RemoveAt(0);
        return true;
    }

    public T[] ToArray() => [.. items];

    /// <summary>같은 내용의 새 큐입니다. 원본과 아무것도 공유하지 않습니다.</summary>
    public BoundedQueue<T> Clone()
    {
        var copy = Empty();
        copy.items.AddRange(items);
        return copy;
    }

    protected virtual BoundedQueue<T> Empty() => new(capacity);
}

/// <summary>버그: 가득 찼는지 >로 비교해 용량보다 하나 더 받습니다.</summary>
public sealed class BoundedQueueBug1<T>(int capacity) : BoundedQueue<T>(capacity)
{
    protected override bool IsFull => Count > Capacity;
    protected override BoundedQueue<T> Empty() => new BoundedQueueBug1<T>(Capacity);
}
