using CsCheckBook.Tools.Api;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Tests;

/// <summary>
/// usage.json 신선도 판정(D-044): 코드를 바꾸고 usage를 다시 모으지 않으면 턴 게이트가 실패합니다.
/// C20 예제를 고친 뒤 usage.json이 낡은 채 커밋된 일을 다시 막는 테스트입니다.
/// </summary>
public sealed class UsageFreshnessTests
{
    static readonly List<(string Dir, string Chapters)> Dirs = [("labs/C20-performance", "C20"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "C30~C34")];

    static UsageFile Recorded(params (string Dir, string Hash)[] sources)
    {
        var u = new UsageFile { Version = "5.0.2" };
        foreach (var (dir, hash) in sources) u.Sources[dir] = hash;
        return u;
    }

    static Func<string, string?> Now(params (string Dir, string Hash)[] hashes) => dir => hashes.FirstOrDefault(h => h.Dir == dir).Hash;

    [Test]
    public async Task Matching_hashes_pass()
    {
        var d = UsageCommand.Freshness(Recorded(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b")), "5.0.2", Dirs,
            Now(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b")));
        await Assert.That(d.Errors).IsEmpty();
    }

    [Test]
    public async Task Changed_lab_code_fails_and_names_the_refresh_command()
    {
        var d = UsageCommand.Freshness(Recorded(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b")), "5.0.2", Dirs,
            Now(("labs/C20-performance", "changed"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b")));
        await Assert.That(d.Errors.Count).IsEqualTo(1);
        await Assert.That(d.Errors[0]).Contains("labs/C20-performance(C20)의 코드가 usage를 모은 뒤 바뀌었습니다");
        await Assert.That(d.Errors[0]).Contains("usage --refresh");
    }

    [Test]
    public async Task Changed_capstone_code_fails_with_the_capstone_label()
    {
        var d = UsageCommand.Freshness(Recorded(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b")), "5.0.2", Dirs,
            Now(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "changed")));
        await Assert.That(d.Errors.Count).IsEqualTo(1);
        await Assert.That(d.Errors[0]).Contains("(C30~C34)");
        await Assert.That(d.Errors[0]).Contains("usage --refresh");
    }

    [Test]
    public async Task Missing_record_for_an_existing_project_fails()
    {
        var d = UsageCommand.Freshness(Recorded(("labs/C20-performance", "a")), "5.0.2", Dirs,
            Now(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b")));
        await Assert.That(d.Errors.Count).IsEqualTo(1);
        await Assert.That(d.Errors[0]).Contains("원본 해시가 없습니다");
    }

    [Test]
    public async Task Project_that_does_not_exist_yet_is_skipped()
    {
        var d = UsageCommand.Freshness(Recorded(("labs/C20-performance", "a")), "5.0.2", Dirs, Now(("labs/C20-performance", "a")));
        await Assert.That(d.Errors).IsEmpty();
    }

    [Test]
    public async Task Leftover_record_for_an_unknown_project_fails()
    {
        var d = UsageCommand.Freshness(Recorded(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b"), ("labs/C99-gone", "c")), "5.0.2", Dirs,
            Now(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b")));
        await Assert.That(d.Errors.Count).IsEqualTo(1);
        await Assert.That(d.Errors[0]).Contains("labs/C99-gone");
    }

    [Test]
    public async Task Different_cscheck_version_fails()
    {
        var d = UsageCommand.Freshness(Recorded(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b")), "5.0.3", Dirs,
            Now(("labs/C20-performance", "a"), ("capstone/OrderFlow/tests/OrderFlow.Tests", "b")));
        await Assert.That(d.Errors.Count).IsEqualTo(1);
        await Assert.That(d.Errors[0]).Contains("5.0.3");
    }

    [Test]
    [Arguments("labs/C20-performance/Examples/Perf.cs", true)]
    [Arguments("capstone/OrderFlow/tests/OrderFlow.Tests/Domain/PricingTests.cs", true)]
    [Arguments("labs/C20-performance/Exercises/C20Exercises.cs", false)]
    [Arguments("labs/C20-performance/Sut/Thing.cs", false)]
    [Arguments("labs/C20-performance/Common/Out.cs", false)]
    [Arguments("capstone/OrderFlow/tests/OrderFlow.Tests/Generated/ChapterSmokeTests.cs", false)]
    [Arguments("labs/C20-performance/obj/Release/net11.0/X.g.cs", false)]
    public async Task Analyzed_files_are_the_ones_usage_reads(string rel, bool analyzed) =>
        await Assert.That(UsageCommand.IsAnalyzed(rel)).IsEqualTo(analyzed);

    /// <summary>저장소의 실제 입력 폴더: lab은 장 하나씩, 실무 예제 테스트 프로젝트 세 개는 실무 예제 장 전부를 담습니다.</summary>
    [Test]
    public async Task Input_dirs_cover_every_lab_and_capstone_test_project()
    {
        var s = Ssot.Load();
        var dirs = UsageCommand.InputDirs(s);
        await Assert.That(dirs.Count).IsEqualTo(s.Chapters.Count(c => !c.IsCapstone) + s.Layout.Capstone.TestProjects.Count());
        await Assert.That(dirs.Where(x => x.Dir.StartsWith(s.Layout.Capstone.Dir + "/", StringComparison.Ordinal)).Select(x => x.Chapters).Distinct().ToList())
            .IsEquivalentTo(["C30~C34"]);
    }
    /// <summary>장 하나만 다시 모아도 파일의 키 순서가 그대로여야 합니다. JSON에서 읽은 사전은 문화권 순서라 "api:Check.iter"가 "api:Check.Sample" 앞에 옵니다.</summary>
    [Test]
    public async Task Reloaded_usage_keeps_ordinal_key_order()
    {
        var u = new UsageFile { Version = "5.0.2" };
        var cu = new ChapterUsage();
        foreach (var f in new[] { "api:Check.iter", "api:Check.Sample", "api:Check.Iter" }) cu.Families[f] = 1;
        u.Chapters["C01"] = cu;
        var text = Json.Serialize(u);
        var path = Path.Combine(Path.GetTempPath(), "cscheckbook-usage-" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, text);
        try { await Assert.That(Json.Serialize(UsageCommand.Ordinal(Json.Load<UsageFile>(path)))).IsEqualTo(text); }
        finally { File.Delete(path); }
    }
}
