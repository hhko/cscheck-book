using System.Reflection;
using System.Runtime.Loader;
using CsCheck;

namespace CsCheckBook.C13.Facts;

[Property("Chapter", "C13")]
public class C13Facts
{
    /// <summary>C13-F1: iter: 0이면 아무 반복도 실행하지 않고 통과합니다.</summary>
    [Test, Property("Qa", "C13-F1")]
    public async Task Iter_zero_runs_nothing_and_passes()
    {
        var runs = 0;
        Gen.Int.Sample(_ => { Interlocked.Increment(ref runs); return false; }, iter: 0);
        await Assert.That(runs).IsEqualTo(0);
    }

    /// <summary>
    /// C13-F2: 잘못된 CsCheck_ 환경변수는 무시되지 않고 예외를 던집니다.
    /// Check는 정적 생성자에서 환경변수를 한 번 읽으므로, CsCheck를 격리된 AssemblyLoadContext에 새로 올려 정적 생성자를 다시 실행합니다.
    /// </summary>
    [Test, Property("Qa", "C13-F2"), NotInParallel("CsCheck_Iter")]
    public async Task Invalid_environment_variable_fails_loudly()
    {
        _ = Check.Iter; // 이 프로세스의 Check는 먼저 정상 값으로 초기화해 둡니다.
        var context = new AssemblyLoadContext("C13-F2", isCollectible: true);
        Environment.SetEnvironmentVariable("CsCheck_Iter", "abc");
        try
        {
            var check = context.LoadFromAssemblyPath(typeof(Check).Assembly.Location).GetType("CsCheck.Check")!;
            var e = Assert.Throws<TargetInvocationException>(() => check.GetProperty("Iter")!.GetValue(null));
            var root = e.InnerException is TypeInitializationException t ? t.InnerException : e.InnerException;
            await Assert.That(root!.GetType().FullName).IsEqualTo("CsCheck.CsCheckException");
            await Assert.That(root.Message).IsEqualTo("CsCheck_Iter must be an integer, but was \"abc\".");
        }
        finally
        {
            Environment.SetEnvironmentVariable("CsCheck_Iter", null);
            context.Unload();
        }
    }
}
