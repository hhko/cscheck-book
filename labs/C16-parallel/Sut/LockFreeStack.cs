namespace CsCheckBook.C16.Sut;

/// <summary>Treiber 방식의 락 없는 스택입니다. 머리 교체를 CompareExchange(CAS)로 합니다.</summary>
public sealed class LockFreeStack
{
    sealed class Node(int value, Node? next)
    {
        public int Value => value;
        public Node? Next => next;
    }

    Node? head;

    internal bool CasOnPop { get; init; } = true;

    public void Push(int value)
    {
        while (true)
        {
            var old = Volatile.Read(ref head);
            if (Interlocked.CompareExchange(ref head, new Node(value, old), old) == old) return;
        }
    }

    public bool TryPop(out int value)
    {
        while (true)
        {
            var old = Volatile.Read(ref head);
            if (old is null)
            {
                value = 0;
                return false;
            }
            if (!CasOnPop)
            {
                // 버그: 읽은 머리가 그사이 바뀌었는지 확인하지 않고 덮어씁니다.
                Thread.Yield();
                head = old.Next;
                value = old.Value;
                return true;
            }
            if (Interlocked.CompareExchange(ref head, old.Next, old) == old)
            {
                value = old.Value;
                return true;
            }
        }
    }

    /// <summary>맨 위부터 차례로 돌려줍니다(Stack&lt;T&gt;.ToArray와 같은 순서).</summary>
    public int[] ToArray()
    {
        List<int> items = [];
        for (var n = Volatile.Read(ref head); n is not null; n = n.Next) items.Add(n.Value);
        return [.. items];
    }
}

/// <summary>Pop이 CAS 없이 머리를 덮어써, 동시에 Pop하면 같은 값을 두 번 꺼내거나 동시에 Push한 값을 잃습니다.</summary>
public static class LockFreeStackBug1
{
    public static LockFreeStack Create() => new() { CasOnPop = false };
}
