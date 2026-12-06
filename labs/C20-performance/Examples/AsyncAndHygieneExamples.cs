using CsCheck;
using CsCheckBook.C20.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C20.Examples;

[Property("Chapter", "C20"), Category("Timing"), NotInParallel("Faster")]
public class AsyncAndHygieneExamples
{
    // <snippet id="C20-faster-async">
    [Test, Property("Objective", "C20-O3")]
    public async Task FasterAsync_compares_async_code()
    {
        // Task를 돌려주는 두 함수를 비교합니다. 값을 돌려주면 결과도 비교합니다.
        List<string> lines = [];
        await Perf.Arrays.FasterAsync(
            xs => Task.FromResult(SumVariants.Loop(xs)),
            async xs => { await Task.Yield(); return SumVariants.Naive(xs); },
            threads: 1, writeLine: lines.Add);
        await Assert.That(lines.Single()).Contains(" faster");
    }
    // </snippet>

    // <snippet id="C20-warmup">
    [Test, Property("Objective", "C20-O4")]
    public async Task WarmUp_and_allocAll()
    {
        // .NET은 처음엔 빠르게 대충 컴파일(tier 0)하고, 여러 번 불린 뒤 최적화해 다시 컴파일합니다.
        // warmUp: true는 JIT가 두 함수를 다 최적화할 때까지(최대 5초) 먼저 불러 tier 0 코드를 재지 않게 합니다.
        // allocAll: true는 측정 스레드뿐 아니라 모든 스레드의 할당을 셉니다. 그 사이 다른 스레드(테스트 엔진 등)가 한 할당도 섞여,
        // Linux에서는 할당하지 않는 Loop 쪽에 0B 대신 760B가 잡히기도 했습니다. 그래서 allocAll: true에서는 Naive보다 적은지만 보고,
        // Loop가 할당하지 않는다는 것(0B)은 측정 스레드만 세는 기본값(allocAll: false)으로 확인합니다.
        List<string> lines = [];
        Perf.Arrays.Faster(SumVariants.Loop, SumVariants.Naive, threads: 1, writeLine: lines.Add, warmUp: true, allocAll: true);
        Perf.Arrays.Faster(SumVariants.Loop, SumVariants.Naive, threads: 1, writeLine: lines.Add);
        foreach (var line in lines) Out.WriteLine(line);
        var (loopAll, naiveAll) = Perf.Alloc(lines[0]);
        await Assert.That(loopAll).IsLessThan(naiveAll);
        await Assert.That(lines[1]).Contains("alloc = 0B vs ");
        foreach (var line in lines) await Assert.That(line).Contains(", jit = ");
    }
    // </snippet>

    [Test, Property("Objective", "C20-O4")]
    public async Task Global_defaults_are_off()
    {
        // 기본값은 둘 다 false이고, 환경변수 CsCheck_WarmUp, CsCheck_AllocAll이나 Check.WarmUp, Check.AllocAll로 켭니다.
        if (Environment.GetEnvironmentVariable("CsCheck_WarmUp") is null) await Assert.That(Check.WarmUp).IsFalse();
        if (Environment.GetEnvironmentVariable("CsCheck_AllocAll") is null) await Assert.That(Check.AllocAll).IsFalse();
    }
}
