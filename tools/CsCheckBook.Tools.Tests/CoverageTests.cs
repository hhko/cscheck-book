using CsCheckBook.Tools.Api;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Tests;

/// <summary>API 커버리지 판정: api-scope 제외(패밀리, 정규식 규칙의 종류와 예외), 멤버에서 타입으로 번지는 계획과 사용, check 모드별 오류.</summary>
public sealed class CoverageTests
{
    static ApiFamily Family(string key, string type, string kind, string category = "generators") => new() { Key = key, Type = type, Kind = kind, Category = category };

    /// <summary>Gen 타입과 멤버 둘, 내부 타입과 멤버, 다른 분류의 Check 멤버 하나입니다.</summary>
    static ApiManifest Manifest() => new()
    {
        Version = "9.9.9",
        Families =
        [
            Family("api:Gen", "Gen", "type"),
            Family("api:Gen.Int", "Gen", "property"),
            Family("api:Gen.Old", "Gen", "method"),
            Family("api:Internal", "Internal", "type", "misc"),
            Family("api:Internal.Run", "Internal", "method", "misc"),
            Family("api:Check.Sample", "Check", "method", "check"),
        ],
    };

    static ApiScopeFile Scope(params ScopeRule[] rules) => new() { Rules = [.. rules] };

    static UsageFile Usage(params (string Chapter, string[] Families)[] used)
    {
        var u = new UsageFile();
        foreach (var (chapter, families) in used)
        {
            var cu = new ChapterUsage();
            foreach (var f in families) cu.Families[f] = 1;
            u.Chapters[chapter] = cu;
        }
        return u;
    }

    [Test]
    public async Task Excluded_family_wins_over_a_rule_and_rules_respect_kinds_and_except()
    {
        var scope = Scope(
            new ScopeRule { Pattern = @"^api:Internal", Reason = "내부", Note = "규칙" },
            new ScopeRule { Pattern = @"^api:Gen", Reason = "타입만", Note = "종류", Kinds = ["type"] },
            new ScopeRule { Pattern = @"^api:Check", Reason = "예외", Note = "x", Except = ["api:Check.Sample"] });
        scope.Families.Add(new ScopeFamily { Key = "api:Internal.Run", Reason = "폐기", Note = "개별" });
        var built = CsCheckBook.Tools.Api.Scope.Build(SsotFixture.With(scope: scope), Manifest());
        await Assert.That(built.Excluded["api:Internal.Run"]).IsEqualTo("폐기: 개별");
        await Assert.That(built.Excluded["api:Internal"]).IsEqualTo("내부: 규칙");
        await Assert.That(built.Excluded["api:Gen"]).IsEqualTo("타입만: 종류");
        await Assert.That(built.InScope.Select(f => f.Key)).IsEquivalentTo(["api:Gen.Int", "api:Gen.Old", "api:Check.Sample"]);
    }

    [Test]
    public async Task The_first_matching_rule_gives_the_reason()
    {
        var scope = Scope(
            new ScopeRule { Pattern = @"^api:Internal\.", Reason = "먼저", Note = "1" },
            new ScopeRule { Pattern = @"^api:Internal", Reason = "나중", Note = "2" });
        var built = CsCheckBook.Tools.Api.Scope.Build(SsotFixture.With(scope: scope), Manifest());
        await Assert.That(built.Excluded["api:Internal.Run"]).IsEqualTo("먼저: 1");
        await Assert.That(built.Excluded["api:Internal"]).IsEqualTo("나중: 2");
    }

    [Test]
    public async Task Planning_or_using_a_member_also_covers_its_type()
    {
        var s = SsotFixture.With([SsotFixture.Chapter("C01", api: "api:Gen.Int"), SsotFixture.Chapter("C02", api: ["api:Gen.Int", "api:Gen.Old"])]);
        var planned = CsCheckBook.Tools.Api.Scope.Planned(s, Manifest());
        await Assert.That(planned["api:Gen"]).IsEquivalentTo(["C01", "C02"]);
        await Assert.That(planned["api:Gen.Int"]).IsEquivalentTo(["C01", "C02"]);
        await Assert.That(planned.ContainsKey("api:Internal")).IsFalse();
        // 매니페스트 없이 부르면 타입으로 번지지 않습니다(ssot validate가 쓰는 모양).
        await Assert.That(CsCheckBook.Tools.Api.Scope.Planned(s).ContainsKey("api:Gen")).IsFalse();
        await Assert.That(CsCheckBook.Tools.Api.Scope.WithTypes(["api:Check.Sample", "api:Unknown"], Manifest())).IsEquivalentTo(["api:Check.Sample", "api:Check", "api:Unknown"]);
    }

    [Test]
    public async Task Counts_and_percentages_are_over_families_in_scope()
    {
        var s = SsotFixture.With([SsotFixture.Chapter("C01", api: "api:Gen.Int")], Scope(new ScopeRule { Pattern = "^api:Internal", Reason = "r", Note = "n" }));
        var (r, d) = CoverageCommand.Evaluate(s, Manifest(), Usage(("C01", ["api:Gen.Int", "api:Check.Sample"])), plannedMode: false, check: false);
        await Assert.That(d.Errors).IsEmpty();
        await Assert.That((r.Version, r.Families, r.InScope, r.Excluded, r.Planned, r.Used)).IsEqualTo(("9.9.9", 6, 4, 2, 2, 3));
        await Assert.That(r.PlannedPercent).IsEqualTo(50.0);
        await Assert.That(r.UsedPercent).IsEqualTo(75.0);
        await Assert.That(r.Unmapped).IsEquivalentTo(["api:Gen.Old", "api:Check.Sample"]);
        await Assert.That(r.Unused).IsEquivalentTo(["api:Gen.Old"]);
        await Assert.That((r.ByCategory["generators"].InScope, r.ByCategory["generators"].Planned, r.ByCategory["generators"].Used)).IsEqualTo((3, 2, 2));
        await Assert.That(r.UsedFamilies).IsEquivalentTo(["api:Gen.Int", "api:Gen", "api:Check.Sample"]);
    }

    [Test]
    public async Task Planned_check_reports_only_unmapped_families()
    {
        var s = SsotFixture.With([SsotFixture.Chapter("C01", "verified", "api:Gen.Int", "api:Gen.Old")]);
        var (_, d) = CoverageCommand.Evaluate(s, Manifest(), Usage(), plannedMode: true, check: true);
        await Assert.That(d.Errors.Select(e => e[..e.IndexOf(':', 4)])).IsEquivalentTo(["api:Internal", "api:Internal.Run", "api:Check.Sample"]);
        await Assert.That(d.Errors.All(e => e.Contains("어느 장 목표에도 매핑되지 않았고", StringComparison.Ordinal))).IsTrue();
    }

    [Test]
    public async Task Usage_check_reports_unused_families_and_missing_claims_only_from_verified_chapters()
    {
        var s = SsotFixture.With([
            SsotFixture.Chapter("C01", "verified", "api:Gen.Int", "api:Gen.Old"),
            SsotFixture.Chapter("C02", "coded", "api:Check.Sample"),
            SsotFixture.Chapter("C03", "written", "api:Gen"),
        ], Scope(new ScopeRule { Pattern = "^api:Internal", Reason = "r", Note = "n" }));
        // C01은 Gen.Old를 주장했지만 쓰지 않았고, C02는 coded라 주장을 아직 따지지 않으며, C03은 Gen 타입을 멤버 사용으로 채웁니다.
        var usage = Usage(("C01", ["api:Gen.Int"]), ("C03", ["api:Gen.Int"]), ("C02", ["api:Check.Sample"]));
        var (r, d) = CoverageCommand.Evaluate(s, Manifest(), usage, plannedMode: false, check: true);
        await Assert.That(r.ByChapter["C02"].MissingClaims).IsEmpty();
        await Assert.That(r.ByChapter["C03"].MissingClaims).IsEmpty();
        await Assert.That(d.Errors).IsEquivalentTo([
            "api:Gen.Old: 교재 코드가 사용하지 않습니다",
            "C01: 장 목표가 주장한 API를 그 장 코드가 쓰지 않습니다: api:Gen.Old",
        ]);
        // 같은 장을 coded로 내리면 주장 오류는 사라지고 미사용 오류만 남습니다.
        s.Curriculum.Chapters[0].Status = "coded";
        await Assert.That(CoverageCommand.Evaluate(s, Manifest(), usage, plannedMode: false, check: true).Item2.Errors).IsEquivalentTo(["api:Gen.Old: 교재 코드가 사용하지 않습니다"]);
    }

    [Test]
    public async Task Without_check_nothing_is_an_error()
    {
        var (_, d) = CoverageCommand.Evaluate(SsotFixture.With(), Manifest(), Usage(), plannedMode: true, check: false);
        await Assert.That(d.Errors).IsEmpty();
    }
}
