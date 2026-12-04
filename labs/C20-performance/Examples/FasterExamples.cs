using CsCheck;
using CsCheckBook.C20.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C20.Examples;

/// <summary>측정끼리 코어를 다투지 않도록 이 장의 Faster 테스트는 하나씩 돌립니다.</summary>
[Property("Chapter", "C20"), Category("Timing"), NotInParallel("Faster")]
public class FasterExamples
{
    // <snippet id="C20-faster">
    [Test, Property("Objective", "C20-O1")]
    public async Task Faster_compares_two_implementations()
    {
        // 두 함수를 같은 입력으로 짝지어 번갈아 재고, 이긴 횟수가 동전 던지기에서 sigma 표준편차만큼 벗어나면 멈춥니다.
        // 값을 돌려주는 오버로드는 두 결과가 같은지도 확인합니다.
        List<string> lines = [];
        Perf.Arrays.Faster(SumVariants.Loop, SumVariants.Naive, threads: 1, writeLine: lines.Add);

        // 예: "99.10%[98.9%..99.3%] 110.5x[90.1x..140.2x] faster, sigma = 6.0 (36 vs 0), min = …, alloc = …, jit = …"
        var line = lines.Single();
        Out.WriteLine(line);
        await Assert.That(line).Contains(" faster, sigma = ");
        await Assert.That(Perf.Ratio(line)).IsGreaterThan(1.0);
    }
    // </snippet>

    [Test, Property("Objective", "C20-O1")]
    public async Task Slower_is_a_failure()
    {
        // 첫 함수가 더 느리면 "slower"로 실패합니다.
        var e = ShouldFail.With(() => Perf.Arrays.Faster(SumVariants.Naive, SumVariants.Loop, threads: 1));
        await Assert.That(e.Message).Contains("slower");

        // sigma 기본값은 6이고, 환경변수 CsCheck_Sigma나 Check.Sigma로 바꿉니다.
        if (Environment.GetEnvironmentVariable("CsCheck_Sigma") is null)
            await Assert.That(Check.Sigma).IsEqualTo(6.0);
    }

    [Test, Property("Objective", "C20-O1")]
    public async Task Return_values_must_agree()
    {
        // 결과가 다르면 속도와 상관없이 실패합니다. 생성기 오버로드는 재현용 시드를 함께 줍니다.
        var e = ShouldFail.With(() => Perf.Arrays.Faster(SumVariants.Loop, xs => SumVariants.Naive(xs) + 1, threads: 1));
        await Assert.That(e.Message).Contains("Return values differ");
    }
}
