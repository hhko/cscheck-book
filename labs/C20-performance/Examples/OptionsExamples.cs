using CsCheck;
using CsCheckBook.C20.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C20.Examples;

[Property("Chapter", "C20"), Category("Timing"), NotInParallel("Faster")]
public class OptionsExamples
{
    // <snippet id="C20-options">
    [Test, Property("Objective", "C20-O2")]
    public async Task Timeout_and_raiseexception()
    {
        // sigma(기본 6)에 닿기 전에 timeout(초, 기본 Check.Timeout = 60)이 지나면 "Timeout!"으로 끝납니다.
        // 같은 함수끼리 비교해도 sigma 6에 닿는 환경이 있습니다. Linux(WSL)에서는 측정 순서 탓에 한쪽이 꾸준히 느리게 잡혀
        // 1초 안에 "1.00x slower, sigma = 6.0"으로 끝났습니다. 그래서 1초 안에는 닿을 수 없는 sigma를 직접 줍니다.
        // raiseexception: false면 예외 대신 결과 줄을 writeLine에 넘깁니다. writeLine 없이 쓰면 조용히 통과하니 함께 씁니다.
        const double unreachable = 1_000_000;
        List<string> lines = [];
        Perf.Arrays.Faster(SumVariants.Loop, SumVariants.Loop, sigma: unreachable, threads: 1, timeout: 1, raiseexception: false, writeLine: lines.Add);
        await Assert.That(lines.Single()).Contains("sigma = ");

        var e = ShouldFail.With(() => Perf.Arrays.Faster(SumVariants.Loop, SumVariants.Loop, sigma: unreachable, threads: 1, timeout: 1));
        await Assert.That(e.Message).Contains("Timeout!");

        if (Environment.GetEnvironmentVariable("CsCheck_Timeout") is null)
            await Assert.That(Check.Timeout).IsEqualTo(60);
    }
    // </snippet>

    [Test, Property("Objective", "C20-O2")]
    public void Repeat_batches_tiny_work()
    {
        // repeat는 한 번 잴 때 같은 입력으로 함수를 그만큼 부릅니다. 한 번이 너무 짧아 시계 해상도보다 작을 때 씁니다.
        Gen.Int[0, 1000].Array[5, 10].Faster(SumVariants.Loop, SumVariants.Naive, threads: 1, repeat: 50);
    }

    [Test, Property("Objective", "C20-O2")]
    public void EqualSkip_skips_the_output_check()
    {
        // 두 구현의 결과가 원래 다를 때(예: 다른 표현) Check.EqualSkip으로 결과 비교를 끕니다. 비교는 따로 Sample로 합니다.
        Perf.Arrays.Faster(SumVariants.Loop, xs => SumVariants.Naive(xs).ToString(System.Globalization.CultureInfo.InvariantCulture).Length,
            equal: (_, _) => true, threads: 1);
        Perf.Arrays.Faster(xs => (object)SumVariants.Loop(xs), xs => SumVariants.Naive(xs), Check.EqualSkip, threads: 1);
    }

    // <snippet id="C20-iinvoke">
    [Test, Property("Objective", "C20-O2")]
    public async Task IInvoke_avoids_delegate_calls()
    {
        // 구조체 호출자를 형식 인수로 넘기면 JIT가 Invoke를 인라인할 수 있어 대리자 호출 비용이 빠집니다.
        Perf.Arrays.Faster<LoopSum, NaiveSum, int[], long>(new(), new(), threads: 1);
        Check.Faster(new LoopFixed(), new NaiveFixed(), threads: 1);

        IInvoke<int[], long> loop = new LoopSum();
        IInvoke fixedWork = new LoopFixed();
        fixedWork.Invoke();
        await Assert.That(loop.Invoke(Perf.Fixed)).IsEqualTo(SumVariants.Loop(Perf.Fixed));
    }
    // </snippet>
}
