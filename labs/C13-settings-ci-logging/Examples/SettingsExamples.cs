using CsCheck;

namespace CsCheckBook.C13.Examples;

[Property("Chapter", "C13")]
public class SettingsExamples
{
    // <snippet id="C13-settings-priority">
    [Test, Property("Objective", "C13-O1")]
    public async Task Arguments_override_the_static_settings()
    {
        // 우선순위: 메서드 인자 > Check 정적 프로퍼티 > CsCheck_* 환경변수(정적 프로퍼티의 초깃값).
        // 인자를 생략(-1)하면 Check.Iter를 씁니다.
        var byDefault = 0;
        Gen.Int.Sample(_ => Interlocked.Increment(ref byDefault) > 0);
        await Assert.That((long)byDefault).IsEqualTo(Check.Iter);

        // 인자로 주면 정적 프로퍼티보다 앞섭니다.
        var byArgument = 0;
        Gen.Int.Sample(_ => Interlocked.Increment(ref byArgument) > 0, iter: 7);
        await Assert.That(byArgument).IsEqualTo(7);
    }
    // </snippet>

    [Test, Property("Objective", "C13-O1")]
    public async Task Time_and_threads_have_defaults_too()
    {
        // Check.Time은 -1(반복 수로 실행)이 기본이고, Check.Threads는 논리 CPU 수가 기본입니다. 둘 다 환경변수로 바꿀 수 있습니다.
        if (Environment.GetEnvironmentVariable("CsCheck_Time") is null)
            await Assert.That(Check.Time).IsEqualTo(-1);
        if (Environment.GetEnvironmentVariable("CsCheck_Threads") is null)
            await Assert.That(Check.Threads).IsEqualTo(Environment.ProcessorCount);

        // time: -2처럼 -1이 아닌 음수를 주면 CsCheck_Time이 설정돼 있어도 반복 수로 실행합니다(upstream Bool_Distribution의 방식).
        var runs = 0;
        Gen.Int.Sample(_ => Interlocked.Increment(ref runs) > 0, iter: 5, time: -2);
        await Assert.That(runs).IsEqualTo(5);
    }

    // <snippet id="C13-settings-validation">
    [Test, Property("Objective", "C13-O2")]
    public async Task Invalid_settings_throw_and_keep_the_old_value()
    {
        // 5.0부터 아무것도 실행하지 않거나 멈추는 설정은 예외를 던집니다. 메시지에 대응 환경변수 이름이 나옵니다.
        var before = Check.Iter;
        var e = Assert.Throws<CsCheckException>(() => Check.Iter = 0);
        await Assert.That(e.Message).StartsWith("Check.Iter (CsCheck_Iter) must be at least 1");
        await Assert.That(Check.Iter).IsEqualTo(before);

        var threads = Check.Threads;
        Assert.Throws<CsCheckException>(() => Check.Threads = 0);
        Assert.Throws<CsCheckException>(() => Check.Time = 0);
        Assert.Throws<CsCheckException>(() => Check.Seed = "abc");
        await Assert.That(Check.Threads).IsEqualTo(threads);
    }
    // </snippet>
}
