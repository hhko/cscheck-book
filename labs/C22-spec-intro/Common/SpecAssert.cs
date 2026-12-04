// GENERATED from ssot/templates/lab/Common/SpecAssert.cs — 직접 수정 금지
using CsCheck;

namespace CsCheckBook.Common;

/// <summary>
/// E 유형(명세 작성) 과제와 Spec 예제용 단언. 리포트를 테스트 출력에 남기고, 크기와 결함 표를 고정합니다.
/// </summary>
internal static class SpecAssert
{
    /// <summary>전수 탐색이 닫혔고 교착 상태가 없으며 상태, 전이 수가 기대와 같은지 확인합니다.</summary>
    public static void ClosedWith<S>(SpecReport<S> report, int states, long transitions)
    {
        Out.WriteLine(report.ToString());
        List<string> problems = [];
        if (!report.Closed) problems.Add("탐색이 닫히지 않았습니다(Closed = false)");
        if (report.DeadlockStates != 0) problems.Add($"교착 상태 {report.DeadlockStates}개");
        if (report.States != states) problems.Add($"상태 수 {report.States} (기대 {states})");
        if (report.Transitions != transitions) problems.Add($"전이 수 {report.Transitions} (기대 {transitions})");
        if (problems.Count > 0) throw new InvalidOperationException("SpecAssert.ClosedWith: " + string.Join("; ", problems));
    }

    /// <summary>모든 요구사항이 한 번 이상 발동했고(NeverTriggered 없음) 모든 동작이 실행됐는지(NeverFired 없음) 확인합니다.</summary>
    public static void AllTriggeredAndFired<S>(SpecReport<S> report)
    {
        Out.WriteLine(report.ToString());
        List<string> problems = [];
        string[] neverTriggered = [.. report.NeverTriggered];
        string[] neverFired = [.. report.NeverFired];
        if (neverTriggered.Length > 0) problems.Add("발동하지 않은 요구사항: " + string.Join(", ", neverTriggered));
        if (neverFired.Length > 0) problems.Add("실행되지 않은 동작: " + string.Join(", ", neverFired));
        if (problems.Count > 0) throw new InvalidOperationException("SpecAssert.AllTriggeredAndFired: " + string.Join("; ", problems));
    }

    /// <summary>결함마다 기대한 요구사항이 잡았고, 잡히지 않은 결함이 없는지 확인합니다.</summary>
    public static void CaughtBy(SpecFaultsReport report, params IEnumerable<(string Fault, string Requirement)> expected)
    {
        Out.WriteLine(report.ToString());
        List<string> problems = [];
        foreach (var (fault, requirement) in expected)
            if (report.CaughtBy(fault) is var actual && actual != requirement)
                problems.Add($"{fault}: {actual ?? "잡히지 않음"} (기대 {requirement})");
        if (report.Uncaught.Count > 0) problems.Add("잡히지 않은 결함: " + string.Join(", ", report.Uncaught));
        if (problems.Count > 0) throw new InvalidOperationException("SpecAssert.CaughtBy: " + string.Join("; ", problems));
    }
}
