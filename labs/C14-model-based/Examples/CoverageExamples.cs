using CsCheck;
using CsCheckBook.C14.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C14.Examples;

[Property("Chapter", "C14")]
public class CoverageExamples
{
    // <snippet id="C14-return-values">
    [Test, Property("Objective", "C14-O3"), Property("Practice", "BP-008")]
    public async Task Return_values_are_checked_inside_the_operation()
    {
        // 읽기 위치만 틀린 뮤턴트는 상태를 바꾸지 않아 끝 상태 비교로는 통과합니다.
        var readWrong = RingBufferMutants.All.Single(m => m.Name == "읽기 위치를 head+1로").Create;
        var stateOnlyTake = Gen.Operation<RingProbe, RingModel>("Take", a => a.Ring.TryTake(out _), m => { if (m.Items.Count > 0) m.Items.RemoveAt(0); });
        ModelBasedExamples.Initial(readWrong).SampleModelBased(ModelBasedExamples.Put, stateOnlyTake, equal: ModelBasedExamples.SameContents);

        // Take 연산 안에서 반환값을 모델과 비교하면 잡힙니다.
        var e = ShouldFail.With(() => ModelBasedExamples.Initial(readWrong)
            .SampleModelBased(ModelBasedExamples.Put, ModelBasedExamples.Take, equal: ModelBasedExamples.SameContents, iter: 10_000));
        await Assert.That(e.Message).Contains("TryTake 반환값이 다릅니다");
    }
    // </snippet>

    [Test, Property("Objective", "C14-O3"), Property("Practice", "BP-008")]
    public async Task Return_check_reports_the_values()
    {
        // 반환값 비교가 실패하면 예외 메시지(실제, 모델 값)가 실패 메시지의 Exception 줄에 남습니다.
        var e = ShouldFail.With(() => ModelBasedExamples.Initial(c => new RingBuffer(c) { })
            .SampleModelBased(ModelBasedExamples.Put, Gen.Operation<RingProbe, RingModel>("Take", a => a.LastTake = -1, m => m.Take()),
                equal: ModelBasedExamples.SameContents, iter: 1_000));
        await Assert.That(e.Message).Contains("Exception: ");
    }

    // <snippet id="C14-classify-print">
    [Test, Property("Objective", "C14-O3")]
    public async Task Classify_and_print_show_operation_coverage()
    {
        // classify는 연산이 적용되기 직전의 모델 상태로 분류합니다. 표에서 연산마다 빈, 가득 찬 상태에 몇 번 닿았는지 봅니다.
        List<string> lines = [];
        ModelBasedExamples.Initial(c => new RingBuffer(c)).SampleModelBased(ModelBasedExamples.Put, ModelBasedExamples.Take,
            equal: ModelBasedExamples.SameContents,
            printActual: a => Check.Print(a.Ring.ToArray()), printModel: m => Check.Print(m.Items),
            classify: m => m.Items.Count == 0 ? "empty" : m.Items.Count == m.Capacity ? "full" : "partial",
            writeLine: lines.Add);
        foreach (var line in lines) Out.WriteLine(line);

        // 표의 연산 이름은 넘긴 순서대로 Op0(Put), Op1(Take)이고, 그 아래에 분류 라벨이 붙습니다.
        await Assert.That(lines.Any(l => l.Contains("| Op1"))).IsTrue();
        await Assert.That(lines.Any(l => l.Contains("full"))).IsTrue();
    }
    // </snippet>
}
