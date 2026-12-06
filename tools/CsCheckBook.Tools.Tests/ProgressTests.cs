using CsCheckBook.Tools.Gates;

namespace CsCheckBook.Tools.Tests;

/// <summary>tool progress: PROGRESS 체크리스트의 완료 표시마다 PASS 게이트와 실제 커밋이 있어야 합니다.</summary>
public sealed class ProgressTests
{
    static readonly Dictionary<string, string> Log = NewLog();

    static Dictionary<string, string> NewLog()
    {
        Dictionary<string, string> log = [with(StringComparer.Ordinal)];
        log["G-0001"] = "PASS";
        log["G-0002"] = "FAIL";
        return log;
    }

    static List<string> Errors(bool complete = false, params string[] lines) =>
        GateCommands.ProgressLines(lines, Log, c => c == "abc1234", complete).Errors;

    [Test]
    [Arguments("- [x] S1-01 작업 (G-0001)")]
    [Arguments("- [x] S2-P6 Part 6 (G-0001)")]
    [Arguments("- [x] S1-02 기반 (abc1234, G-0001)")]
    [Arguments("- [ ] S2-P7 Part 7")]
    [Arguments("일반 문장 G-0002 commit 0000000")]
    public async Task Evidenced_or_open_lines_pass(string line) =>
        await Assert.That(Errors(false, line)).IsEmpty();

    [Test]
    [Arguments("- [x] S1-01 작업", "게이트 ID(G-####)가 없습니다")]
    [Arguments("- [x] S2-P6 Part 6", "S2-P6 완료 표시에 게이트 ID")]
    [Arguments("- [x] S2-P6 Part 6 (G-0002)", "G-0002는 PASS가 아닙니다")]
    [Arguments("- [x] S2-P5 Part 5 (G-0009)", "gate-log에 없는 게이트: G-0009")]
    [Arguments("- [x] S1-02 기반 (fffffff, G-0001)", "HEAD 히스토리에 없는 커밋: fffffff")]
    [Arguments("- [x] S1-03 도구 commit deadbee (G-0001)", "HEAD 히스토리에 없는 커밋: deadbee")]
    public async Task Unevidenced_lines_fail(string line, string expected)
    {
        var errors = Errors(false, line);
        await Assert.That(errors.Count).IsEqualTo(1);
        await Assert.That(errors[0]).Contains(expected);
    }

    [Test]
    public async Task Duplicate_ids_and_open_tasks_are_reported()
    {
        var errors = Errors(true, "- [x] S2-P1 Part 1 (G-0001)", "- [ ] S2-P1 Part 1 다시", "- [ ] S2-99 2단계 게이트");
        await Assert.That(errors.Count).IsEqualTo(2);
        await Assert.That(errors[0]).Contains("작업 ID 중복: S2-P1");
        await Assert.That(errors[1]).Contains("미완료 작업 2개");
    }
}
