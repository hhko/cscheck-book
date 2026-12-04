using CsCheck;

namespace CsCheckBook.C13.Examples;

// <snippet id="C13-custom-logger">
/// <summary>사용자 정의 ISampleLogger: 검사 함수를 감싸 통과, 실패 수를 셉니다. 여러 스레드가 부르므로 Interlocked를 씁니다.</summary>
public sealed class CountingLogger : ISampleLogger
{
    int passed, failed;

    public int Passed => passed;
    public int Failed => failed;

    void Count(bool ok)
    {
        if (ok) Interlocked.Increment(ref passed);
        else Interlocked.Increment(ref failed);
    }

    public Action<T> WrapAssert<T>(Action<T> assert) => t =>
    {
        try { assert(t); Count(true); }
        catch { Count(false); throw; }
    };

    public Func<T, bool> WrapAssert<T>(Func<T, bool> assert) => t =>
    {
        var ok = assert(t);
        Count(ok);
        return ok;
    };

    public Func<T, Task> WrapAssert<T>(Func<T, Task> assert) => async t =>
    {
        try { await assert(t); Count(true); }
        catch { Count(false); throw; }
    };

    public Func<T, Task<bool>> WrapAssert<T>(Func<T, Task<bool>> assert) => async t =>
    {
        var ok = await assert(t);
        Count(ok);
        return ok;
    };

    public void Dispose() { }
}
// </snippet>
