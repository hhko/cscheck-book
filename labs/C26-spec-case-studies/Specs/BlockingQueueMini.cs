using CsCheck;

namespace CsCheckBook.C26.Specs;

/// <summary>
/// upstream BlockingQueueSpec(Tests/Specs/BlockingQueueSpec.cs)의 축소판을 이 장에서 다시 썼습니다.
/// wait/notify로 지키는 크기 제한 버퍼: 가득 차면 생산자가, 비면 소비자가 기다리고, 성공한 스레드는 기다리는 스레드를 깨웁니다.
/// 상태 설계: 버퍼 안의 값은 아무도 읽지 않으므로 길이만 둡니다. 기다리는 스레드는 비트 하나씩(생산자가 낮은 비트)입니다.
/// </summary>
public static class BlockingQueueMini
{
    /// <summary>One은 notify(기다리는 아무 스레드 하나), All은 notifyAll입니다.</summary>
    public enum Notify { One, All }

    public readonly record struct Buffer(int Count, int Waiting);

    /// <summary>스레드 하나가 움직이고 Wakes를 깨웁니다. -1은 아무도 깨우지 않음입니다.</summary>
    public readonly record struct Move(int Thread, int Wakes)
    {
        public override string ToString() => Wakes < 0 ? $"t{Thread}" : $"t{Thread}->t{Wakes}";
    }

    // <snippet id="C26-blocking-queue">
    public static Spec<Buffer> Create(Notify notify, int producers, int consumers, int capacity)
    {
        var threads = producers + consumers;
        Move[] Moves(int first, int count) =>
        [
            .. Enumerable.Range(first, count).SelectMany(t =>
                notify == Notify.All
                    ? Enumerable.Repeat(new Move(t, -1), 1)
                    : Enumerable.Range(-1, threads + 1).Where(w => w != t).Select(w => new Move(t, w)))
        ];

        bool Enabled(Buffer b, Move m, bool atLimit)
        {
            if ((b.Waiting & (1 << m.Thread)) != 0) return false;      // 기다리는 스레드는 움직이지 않습니다.
            if (atLimit || notify == Notify.All) return m.Wakes < 0;   // 기다리러 가거나 모두 깨우면 고를 대상이 없습니다.
            return m.Wakes < 0 ? b.Waiting == 0 : (b.Waiting & (1 << m.Wakes)) != 0;
        }

        Buffer Step(Buffer b, Move m, bool atLimit, int delta) =>
            atLimit ? b with { Waiting = b.Waiting | (1 << m.Thread) }
            : new(b.Count + delta, notify == Notify.All ? 0 : m.Wakes < 0 ? b.Waiting : b.Waiting & ~(1 << m.Wakes));

        return Spec.From(new Buffer(0, 0))
            .Action("Put", Moves(0, producers), (b, m) => Enabled(b, m, b.Count == capacity), (b, m) => Step(b, m, b.Count == capacity, +1))
            .Action("Get", Moves(producers, consumers), (b, m) => Enabled(b, m, b.Count == 0), (b, m) => Step(b, m, b.Count == 0, -1))
            .Invariant("IN-RANGE", "버퍼에는 0개부터 용량까지 들어 있다.", b => b.Count >= 0 && b.Count <= capacity)
            .Reachable("CAN-WAIT", "스레드가 기다릴 수 있다.", b => b.Waiting != 0);
    }

    /// <summary>upstream이 밝힌 닫힌 식: 용량의 두 배가 스레드 수 이상일 때만 교착이 없습니다.</summary>
    public static bool PredictedDeadlockFree(int producers, int consumers, int capacity) => 2 * capacity >= producers + consumers;
    // </snippet>
}
