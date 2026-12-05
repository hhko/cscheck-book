using CsCheck;
using CsCheckBook.C25.Sut;

namespace CsCheckBook.C25.Specs;

/// <summary>큐 모델 상태입니다. Items는 들어 있는 값을 순서대로 이은 문자열, Accepted는 방금 동작이 받아들여졌는지입니다.</summary>
public readonly record struct QState(string Items, bool Accepted)
{
    public override string ToString() => $"[{Items}] accepted={(Accepted ? 1 : 0)}";
}

/// <summary>큐 명세와, 구현을 한 단계 움직여 모델과 비교하는 apply입니다. 의존 방향은 구현 → 명세 → 테스트입니다.</summary>
public static class QueueSpec
{
    public const int Capacity = 2;

    /// <summary>Enqueue 인자의 도메인입니다. 전수 탐색이 하나씩 다 해 보므로 작게 둡니다.</summary>
    public static readonly int[] Values = [1, 2];

    // <snippet id="C25-spec">
    public static Spec<QState> Create() => Spec.From(new QState("", true))
        .Print(s => s.ToString())
        .Action("Enqueue", Values, (s, v) => s.Items.Length < Capacity ? new(s.Items + v, true) : s with { Accepted = false })
        .Action("Dequeue", s => s.Items.Length > 0 ? new(s.Items[1..], true) : s with { Accepted = false })
        .Invariant("WITHIN-CAPACITY", "큐에는 용량보다 많이 들어가지 않는다.", s => s.Items.Length <= Capacity)
        .Rule("FULL-REFUSES", "가득 찬 큐는 넣기를 거절한다.", on: "Enqueue",
            when: (b, _) => b.Items.Length == Capacity, then: (_, a) => !a.Accepted);

    /// <summary>전이 하나를 구현에 그대로 하고, 결과가 모델의 다음 상태(t.After)와 같으면 null, 다르면 차이를 돌려줍니다.</summary>
    public static string? Apply(BoundedQueue<int> queue, Transition<QState> t)
    {
        var (accepted, value) = t.Action == "Enqueue"
            ? (queue.TryEnqueue(Values[t.ArgIndex]), 0)
            : (queue.TryDequeue(out var item), item);
        var expectedValue = t.Action == "Dequeue" && t.After.Accepted ? t.Before.Items[0] - '0' : 0;
        var items = string.Concat(queue.ToArray());
        return accepted == t.After.Accepted && items == t.After.Items && value == expectedValue
            ? null
            : $"accepted={accepted} items=[{items}] value={value}";
    }
    // </snippet>
}
