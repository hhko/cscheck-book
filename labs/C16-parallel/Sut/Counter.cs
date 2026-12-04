namespace CsCheckBook.C16.Sut;

/// <summary>여러 스레드가 함께 쓰는 카운터입니다.</summary>
public abstract class Counter
{
    public abstract int Value { get; }
    public abstract void Increment();
}

/// <summary>Interlocked로 읽기-더하기-쓰기를 한 번에 합니다.</summary>
public sealed class AtomicCounter : Counter
{
    int value;
    public override int Value => Volatile.Read(ref value);
    public override void Increment() => Interlocked.Increment(ref value);
}

/// <summary>
/// 읽고, 더하고, 쓰는 사이에 다른 스레드가 끼어들 수 있습니다(읽기-쓰기 경쟁).
/// Thread.Yield는 실제 코드에서 그 사이에 하는 작업(로그, 검증 등)을 흉내 내 경쟁 창을 넓힙니다.
/// </summary>
public sealed class RacyCounter : Counter
{
    public override int Value => current;
    int current;

    public override void Increment()
    {
        var read = current;
        Thread.Yield();
        current = read + 1;
    }
}
