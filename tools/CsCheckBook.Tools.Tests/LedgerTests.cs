using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Gates;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Tests;

/// <summary>테스트 원장: 승격된 장의 테스트를 결정 없이 지우거나, 끄거나, [Explicit]로 빼면 오류입니다.</summary>
public sealed class LedgerTests
{
    static TestEntry T(string fqn, string chapter = "C01", string body = "b1", bool skip = false, bool isExplicit = false, string project = "labs/C01") =>
        new() { Fqn = fqn, Chapter = chapter, BodySha256 = body, Skip = skip, Explicit = isExplicit, Project = project };

    static readonly Dictionary<string, string> Status = new[] { ("C01", "verified"), ("C02", "coded"), ("C03", "written") }
        .ToDictionary(x => x.Item1, x => x.Item2, StringComparer.Ordinal);

    static Diagnostics Diff(TestEntry[] current, TestEntry[]? ledger, string[]? removes = null, string[]? skips = null) =>
        GateCommands.LedgerDiff(current, ledger, id => Status.GetValueOrDefault(id, "planned"),
            (removes ?? []).ToHashSet(StringComparer.Ordinal), (skips ?? []).ToHashSet(StringComparer.Ordinal));

    [Test]
    public async Task Unchanged_tests_pass()
    {
        TestEntry[] tests = [T("A.X"), T("A.Y", "C02")];
        var d = Diff(tests, tests);
        await Assert.That(d.Errors).IsEmpty();
        await Assert.That(d.Warnings).IsEmpty();
    }

    [Test]
    public async Task Removed_tests_in_promoted_chapters_need_a_decision()
    {
        var d = Diff([], [T("A.X"), T("A.W", "C03"), T("A.Y", "C02"), T("A.Z", "C09")]);
        await Assert.That(d.Errors.Count).IsEqualTo(2);
        await Assert.That(d.Errors[0]).Contains("A.X: 승격된 장(C01)의 테스트가 사라졌습니다");
        await Assert.That(d.Errors[1]).Contains("A.W: 승격된 장(C03)");
        await Assert.That(Diff([], [T("A.X")], removes: ["A.X"]).Errors).IsEmpty();
    }

    [Test]
    public async Task Skip_needs_a_decision_in_any_chapter()
    {
        var d = Diff([T("A.X", "C02", skip: true)], null);
        await Assert.That(d.Errors.Single()).Contains("A.X: [Skip]으로 테스트를 끄려면");
        await Assert.That(d.Warnings.Single()).Contains("원장이 아직 없습니다");
        await Assert.That(Diff([T("A.X", "C02", skip: true)], null, skips: ["A.X"]).Errors).IsEmpty();
    }

    [Test]
    public async Task New_explicit_is_an_error_and_a_changed_body_is_a_warning()
    {
        var d = Diff([T("A.X", isExplicit: true), T("A.Y", body: "b2"), T("A.Z", "C02", body: "b2", isExplicit: true)],
            [T("A.X"), T("A.Y"), T("A.Z", "C02")]);
        await Assert.That(d.Errors.Single()).Contains("A.X: 승격된 장의 테스트에 [Explicit]를 새로 달아");
        await Assert.That(d.Warnings.Single()).Contains("A.Y: 승격된 장의 테스트 본문이 바뀌었습니다");
    }

    [Test]
    public async Task Same_fqn_in_two_projects_is_tracked_per_project()
    {
        // 공통 헬퍼 복사본은 lab마다 FQN이 같습니다. 한 lab에서 사라진 것을 다른 lab의 복사본이 가리지 않아야 합니다.
        var d = Diff([T("Common.H", project: "labs/C01")], [T("Common.H", project: "labs/C01"), T("Common.H", project: "labs/C03", chapter: "C03")]);
        await Assert.That(d.Errors.Single()).Contains("Common.H: 승격된 장(C03)의 테스트가 사라졌습니다");
    }
}
