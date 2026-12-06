using CsCheck;
using CsCheckBook.C20.Examples;
using CsCheckBook.C20.Sut;

namespace CsCheckBook.C20.Solutions;

[Category("Timing"), NotInParallel("Faster")]
public class C20Solutions
{
    [Test, Property("Exercise", "C20-E1"), Property("Objective", "C20-O1"), Property("Objective", "C20-O2")]
    public async Task Compare_two_sums()
    {
        List<string> lines = [];
        Perf.Arrays.Faster(SumVariants.Loop, SumVariants.Naive, threads: 1, writeLine: lines.Add);
        Perf.Arrays.Faster<LoopSum, NaiveSum, int[], long>(new(), new(), threads: 1, writeLine: lines.Add);

        // 배율은 실행 환경마다 다르므로 예시로만 읽습니다. 여기서는 "1보다 크다"만 확인합니다.
        foreach (var line in lines) await Assert.That(Perf.Ratio(line)).IsGreaterThan(1.0);
    }

    [Test, Property("Exercise", "C20-E2"), Property("Objective", "C20-O3"), Property("Objective", "C20-O4")]
    public async Task Measurement_hygiene()
    {
        List<string> lines = [];
        Perf.Arrays.Faster(SumVariants.Loop, SumVariants.Naive, threads: 1, writeLine: lines.Add, warmUp: true, allocAll: true);
        Perf.Arrays.Faster(SumVariants.Loop, SumVariants.Naive, threads: 1, writeLine: lines.Add);
        await Perf.Arrays.FasterAsync(xs => Task.FromResult(SumVariants.Loop(xs)), xs => Task.Run(() => SumVariants.Naive(xs)),
            threads: 1, writeLine: lines.Add, warmUp: true);

        // allocAll: true는 다른 스레드의 할당도 섞이므로 Naive보다 적은지만 보고, 0B는 측정 스레드만 세는 두 번째 줄로 확인합니다.
        var (loopAll, naiveAll) = Perf.Alloc(lines[0]);
        await Assert.That(loopAll).IsLessThan(naiveAll);
        await Assert.That(lines[1]).Contains("alloc = 0B vs ");
        foreach (var line in lines) await Assert.That(line).Contains(", jit = ");
    }
}
