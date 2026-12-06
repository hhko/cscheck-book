using System.Text.RegularExpressions;
using CsCheckBook.Tools.Gates;
using CsCheckBook.Tools.Generation;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Tests;

/// <summary>render의 순수 부분: 생성 블록 치환, 현재 단계, PROGRESS 표, 규칙서 파싱과 테스트 전략 표.</summary>
public sealed class RenderTests
{
    const string Doc = """
        # 제목
        손으로 쓴 줄
        <!-- GENERATED:a from x — 직접 수정 금지 -->
        옛 A
        <!-- /GENERATED -->
        가운데
        <!-- GENERATED:b from y — 직접 수정 금지 -->
        <!-- /GENERATED -->
        끝
        """;

    [Test]
    public async Task Replace_rewrites_only_the_bodies_of_known_blocks()
    {
        var text = Blocks.Replace(Doc, name => name == "a" ? "새 A\n둘째 줄\n\n" : null, out var unknown);
        await Assert.That(unknown).IsEquivalentTo(["b"]);
        await Assert.That(text).IsEqualTo("""
            # 제목
            손으로 쓴 줄
            <!-- GENERATED:a from x — 직접 수정 금지 -->
            새 A
            둘째 줄
            <!-- /GENERATED -->
            가운데
            <!-- GENERATED:b from y — 직접 수정 금지 -->
            <!-- /GENERATED -->
            끝
            """);
        // 같은 내용으로 다시 돌리면 바뀌지 않습니다(render가 매번 파일을 고쳐 쓰지 않습니다).
        await Assert.That(Blocks.Replace(text, name => name == "a" ? "새 A\n둘째 줄" : null, out _)).IsEqualTo(text);
    }

    [Test]
    public async Task Replace_reads_crlf_files_and_writes_lf()
    {
        var text = Blocks.Replace(Doc.Replace("\n", "\r\n", StringComparison.Ordinal), _ => "본문", out var unknown);
        await Assert.That(unknown).IsEmpty();
        await Assert.That(text.Contains('\r', StringComparison.Ordinal)).IsFalse();
        await Assert.That(text.Split("본문").Length).IsEqualTo(3);
    }

    [Test]
    public async Task Names_lists_blocks_in_order_and_wrap_round_trips()
    {
        await Assert.That(Blocks.Names(Doc).ToList()).IsEquivalentTo(["a", "b"]);
        var wrapped = Blocks.Wrap("toc", "ssot/curriculum.yaml", "| 표 |\n");
        await Assert.That(wrapped).IsEqualTo("<!-- GENERATED:toc from ssot/curriculum.yaml — 직접 수정 금지 -->\n| 표 |\n<!-- /GENERATED -->");
        await Assert.That(Blocks.Names(wrapped).Single()).IsEqualTo("toc");
        await Assert.That(Blocks.Replace(wrapped, _ => "| 표 |", out _)).IsEqualTo(wrapped);
    }

    static GateRecord Gate(string id, string level, string target, string result, StatusChange? promote = null, bool dirty = false) =>
        new() { Id = id, Level = level, Target = target, Result = result, Time = "t" + id, Commit = "c" + id, Dirty = dirty, Promote = promote };

    [Test]
    [Arguments("", "1단계")]
    [Arguments("1", "2단계")]
    [Arguments("1,2", "3단계")]
    [Arguments("2", "3단계")]
    [Arguments("1,2,3", "4단계")]
    [Arguments("1,2,3,4", "완료")]
    public async Task Current_stage_follows_the_highest_passed_stage_gate(string passed, string expected)
    {
        // 실패한 단계 게이트와 다른 수준의 PASS는 단계를 올리지 않습니다.
        List<GateRecord> log = [.. passed.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(n => Gate("G-" + n, "stage", n, "PASS")), Gate("G-9", "stage", "4", "FAIL"), Gate("G-8", "part", "3", "PASS")];
        await Assert.That(RenderCommand.CurrentStage(log)).IsEqualTo(expected);
    }

    [Test]
    public async Task Progress_status_counts_chapters_and_names_the_last_gate()
    {
        var s = SsotFixture.With([SsotFixture.Chapter("C00", "written"), SsotFixture.Chapter("C01", "verified"), SsotFixture.Chapter("C02", "verified"), SsotFixture.Chapter("C03")]);
        var text = RenderCommand.ProgressStatus(s, [Gate("G-0001", "stage", "1", "PASS"), Gate("G-0002", "turn", "", "FAIL")]);
        await Assert.That(text).IsEqualTo("- 현재 단계: **2단계**\n- 장 상태: planned 0, coded 1, verified 2, written 1 (전체 4)\n- 마지막 게이트: G-0002 turn  **FAIL** (tG-0002)\n");
        await Assert.That(RenderCommand.ProgressStatus(s, [])).EndsWith("- 마지막 게이트: 없음\n");
    }

    [Test]
    public async Task Progress_gates_shows_the_last_ten_newest_first_with_status_changes()
    {
        List<GateRecord> log = [.. Enumerable.Range(1, 12).Select(i => Gate($"G-{i:00}", "turn", "", "PASS"))];
        log[^1].Promote = new() { Chapter = "C05", From = "coded", To = "verified" };
        log[^1].Dirty = true;
        log[^2].Demote = [new() { Chapter = "C06", From = "verified", To = "coded" }];
        var rows = RenderCommand.ProgressGates(log).TrimEnd('\n').Split('\n');
        await Assert.That(rows.Length).IsEqualTo(12);
        await Assert.That(rows[2]).IsEqualTo("| G-12 | turn |  | PASS | tG-12 | cG-12+ | C05 coded→verified |");
        await Assert.That(rows[3]).EndsWith("| cG-11 | C06 verified→coded |");
        await Assert.That(rows[^1]).StartsWith("| G-03 |");
        await Assert.That(RenderCommand.ProgressGates([])).IsEqualTo("아직 게이트 기록이 없습니다.\n");
    }

    [Test]
    public async Task Business_rules_take_the_area_from_the_last_heading_and_skip_other_lines()
    {
        var rules = RenderCommand.ParseBusinessRules([
            "# 규칙서",
            "- **BR-001** [C30] 맨 앞 규칙",
            "## 가격",
            "설명 줄",
            "- **BR-010** [C31] 할인은 소계를 넘지 않습니다.  ",
            "- BR-011 [C31] 굵게 쓰지 않은 줄은 규칙이 아닙니다",
            "- **BR-12** [C31] 세 자리가 아닌 ID",
            "## 배분",
            "- **BR-053** [C34] 시간은 선형 이하입니다",
        ]);
        await Assert.That(rules).IsEquivalentTo([
            new BusinessRule("BR-001", "C30", "맨 앞 규칙", ""),
            new BusinessRule("BR-010", "C31", "할인은 소계를 넘지 않습니다.", "가격"),
            new BusinessRule("BR-053", "C34", "시간은 선형 이하입니다", "배분"),
        ]);
    }

    [Test]
    public async Task Test_strategy_lists_tagged_tests_by_class_and_method_and_escapes_pipes()
    {
        static TestEntry T(string fqn, params string[] rules) => new() { Fqn = fqn, Properties = { ["Rule"] = [.. rules] } };
        var text = RenderCommand.TestStrategy(
            [new("BR-001", "C30", "a | b", "x"), new("BR-002", "C31", "없음", "x")],
            [T("OrderFlow.Tests.Domain.PricingTests.Total_is_sum", "BR-001"), T("OrderFlow.Tests.Api.ApiTests.Post", "BR-001", "BR-009"), T("OrderFlow.Tests.Other.X.Y", "BR-0010")], "docs/business-rules.md");
        var rows = text.TrimEnd('\n').Split('\n');
        await Assert.That(rows[^2]).IsEqualTo("| BR-001 | C30 | a \\| b | `PricingTests.Total_is_sum`<br>`ApiTests.Post` |");
        await Assert.That(rows[^1]).IsEqualTo("| BR-002 | C31 | 없음 | (없음) |");
    }

    [Test]
    public async Task Excluded_cell_puts_the_reason_in_parentheses()
    {
        await Assert.That(RenderCommand.ExcludedCell("mechanical: 타입은 따로 계획하지 않습니다.")).IsEqualTo("제외(mechanical): 타입은 따로 계획하지 않습니다.");
        await Assert.That(RenderCommand.ExcludedCell("사유만")).IsEqualTo("제외: 사유만");
    }

    /// <summary>실제 저장소를 읽으므로, Repo.Root를 임시 복사본으로 바꾸는 테스트(EncodingCheckTests 등)와 동시에 돌지 않습니다.</summary>
    [Test]
    [NotInParallel("Repo.Root")]
    public async Task Rendered_markdown_shows_no_em_dash_outside_comments()
    {
        var (outputs, _) = RenderCommand.Build(Ssot.Load());
        var hits = outputs.Where(o => o.Key.EndsWith(".md", StringComparison.Ordinal))
            .SelectMany(o => Regex.Replace(o.Value, "<!--.*?-->", "", RegexOptions.Singleline).Split('\n')
                .Where(l => l.Contains('—')).Select(l => $"{o.Key}: {l}"))
            .ToList();
        await Assert.That(hits).IsEmpty();
    }
}
