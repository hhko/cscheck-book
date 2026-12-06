using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Model;
using CsCheckBook.Tools.Tasks;

namespace CsCheckBook.Tools.Tests;

/// <summary>
/// build, test, exercise 명령(D-042)의 대상 선택과 인자 검사: 시간 측정 테스트 분리(D-023), 종료 코드 8 허용 범위,
/// 같은 프로젝트의 두 번째 실행에서 빌드 생략, 명령 출력의 따옴표, TRX 합계를 봅니다.
/// </summary>
public sealed class RunCommandsTests
{
    static Ssot Book()
    {
        var c01 = SsotFixture.Chapter("C01");
        c01.Part = "P1";
        var c02 = SsotFixture.Chapter("C02");
        c02.Part = "P1";
        var c31 = SsotFixture.Chapter("C31");
        c31.Part = "P7";
        c31.Project = "capstone/OrderFlow";
        var s = SsotFixture.With([c01, c02, c31], exercises: [new() { Id = "C01-E1", Chapter = "C01", Type = "code", Title = "t" }]);
        s.Curriculum.Parts = [new() { Id = "P1" }, new() { Id = "P7" }];
        return s;
    }

    static List<RunCommands.Target> Targets(params string[] args) => RunCommands.TestTargets(Book(), new Args(args));

    [Test]
    public async Task Default_run_splits_timing_tests_and_runs_them_serially()
    {
        var t = Targets();
        await Assert.That(t.Select(x => x.Filter ?? "")).IsEquivalentTo(["/*/*/*/*[Category!=Timing]", "/*/*/*/*[Category=Timing]"]);
        await Assert.That(t[0].AllowEmpty).IsFalse();
        await Assert.That(t[0].Serial).IsFalse();
        await Assert.That(t[1].AllowEmpty).IsTrue();
        await Assert.That(t[1].Serial).IsTrue();
        await Assert.That(t.All(x => x.Solution && x.Project == SsotFixture.Layout().Solution)).IsTrue();
    }

    [Test]
    public async Task Capstone_run_splits_timing_tests_too()
    {
        var t = Targets("--capstone");
        await Assert.That(t.Select(x => (x.Filter ?? "", x.Serial))).IsEquivalentTo([("/*/*/*/*[Category!=Timing]", false), ("/*/*/*/*[Category=Timing]", true)]);
        await Assert.That(t.All(x => x.Project == SsotFixture.Layout().Capstone.Solution)).IsTrue();
    }

    /// <summary>장 하나를 돌릴 때 테스트가 없으면 실패입니다. Part를 돌릴 때는 장마다 비어 있어도 됩니다.</summary>
    [Test]
    public async Task Empty_result_fails_for_one_chapter_and_is_allowed_across_a_part()
    {
        var one = Targets("--chapter", "c01", "--kind", "Specs");
        await Assert.That(one.Single().AllowEmpty).IsFalse();
        await Assert.That(one.Single().Filter).IsEqualTo("/*/CsCheckBook.C01.Specs/*/*");
        var part = Targets("--part", "p1", "--kind", "Specs");
        await Assert.That(part.Select(x => x.Name)).IsEquivalentTo(["C01 Specs", "C02 Specs"]);
        await Assert.That(part.All(x => x.AllowEmpty)).IsTrue();
    }

    /// <summary>실무 예제 장의 기본 실행은 OrderFlow.Tests와 OrderFlow.Learning 정답 둘이고, 정답 쪽은 비어 있어도 됩니다.</summary>
    [Test]
    public async Task Capstone_chapter_runs_tests_and_learning_solutions()
    {
        var t = Targets("--chapter", "C31");
        await Assert.That(t.Select(x => (x.Project, x.AllowEmpty))).IsEquivalentTo([(SsotFixture.Layout().Capstone.Tests, false), (SsotFixture.Layout().Capstone.Learning, true)]);
    }

    [Test]
    public async Task Filter_replaces_every_target_filter()
    {
        var t = Targets("--part", "P1", "--filter", "/*/*/*/*[Qa=C01-F1]");
        await Assert.That(t.All(x => x.Filter == "/*/*/*/*[Qa=C01-F1]")).IsTrue();
        var all = Targets("--filter", "/*/*/*/*[Qa=C01-F1]");
        await Assert.That(all.Single().Name).IsEqualTo("all");
    }

    [Test]
    public async Task Unknown_kind_and_capstone_kind_are_errors()
    {
        await Assert.That(() => Targets("--kind", "Slow")).Throws<ToolException>();
        await Assert.That(() => Targets("--capstone", "--kind", "Specs")).Throws<ToolException>();
        await Assert.That(() => Targets("--kind", "Facts")).Throws<ToolException>();
        await Assert.That(() => Targets("--chapter", "C99")).Throws<ToolException>();
    }

    [Test]
    public async Task Test_args_put_no_build_after_configuration_and_allow_exit_code_8_only_when_asked()
    {
        RunCommands.Target t = new("C01", "labs/C01-x/C01-x.csproj", "/*/*/*/*[Category=Timing]", true, Serial: true);
        var args = RunCommands.TestArgs(t, "Release", "out", noBuild: true, coverage: false, list: false);
        await Assert.That(args).IsEquivalentTo(
            ["test", "--project", "labs/C01-x/C01-x.csproj", "-c", "Release", "--no-build", "--report-trx", "--results-directory", "out",
             "--treenode-filter", "/*/*/*/*[Category=Timing]", "--max-parallel-test-modules", "1", "--maximum-parallel-tests", "1", "--ignore-exit-code", "8"]);
        var strict = RunCommands.TestArgs(t with { AllowEmpty = false, Serial = false, Filter = null }, "Debug", "out", noBuild: false, coverage: true, list: true);
        await Assert.That(strict).IsEquivalentTo(["test", "--project", "labs/C01-x/C01-x.csproj", "-c", "Debug", "--report-trx", "--results-directory", "out", "--coverage", "--list-tests"]);
    }

    /// <summary>출력한 명령을 bash, PowerShell, cmd에 그대로 붙여 넣어도 필터가 글롭으로 펼쳐지지 않아야 합니다.</summary>
    [Test]
    public async Task Printed_command_quotes_filters_and_spaces()
    {
        var line = Proc.Format("dotnet", ["test", "--treenode-filter", "/*/*/*/*[Category!=Timing]", "-c", "Release", "a b", ""]);
        await Assert.That(line).IsEqualTo("dotnet test --treenode-filter \"/*/*/*/*[Category!=Timing]\" -c Release \"a b\" \"\"");
    }

    [Test]
    public async Task Unknown_option_is_an_error()
    {
        await Assert.That(() => new Args(["--chapter", "C01", "--no-build"]).Only("chapter", "skip-build")).Throws<ToolException>();
        await Assert.That(new Args(["--chapter", "C01", "--skip-build"]).Only("chapter", "skip-build").Get("chapter")).IsEqualTo("C01");
    }

    /// <summary>TRX 합계: 하위 폴더까지 더하고, error, timeout, aborted는 실패로, notExecuted는 건너뜀으로 셉니다. 합계 줄 형식은 게이트가 읽습니다.</summary>
    [Test]
    public async Task Trx_counts_add_up_across_folders()
    {
        var dir = Directory.CreateTempSubdirectory("trx-").FullName;
        try
        {
            const string ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";
            Directory.CreateDirectory(Path.Combine(dir, "01-a"));
            File.WriteAllText(Path.Combine(dir, "01-a", "x.trx"), $"""<TestRun xmlns="{ns}"><ResultSummary><Counters total="5" passed="3" failed="1" error="1" notExecuted="0" /></ResultSummary></TestRun>""");
            File.WriteAllText(Path.Combine(dir, "y.trx"), $"""<TestRun xmlns="{ns}"><ResultSummary><Counters total="4" passed="2" failed="0" timeout="1" aborted="0" notExecuted="1" /></ResultSummary></TestRun>""");
            var counts = TrxCounts.Read(dir);
            await Assert.That(counts).IsEqualTo(new TrxCounts(9, 5, 3, 1, 2));
            await Assert.That(counts.ToString()).IsEqualTo("total: 9 succeeded: 5 failed: 3 skipped: 1");
            await Assert.That(TrxCounts.Read(Path.Combine(dir, "none"))).IsEqualTo(new TrxCounts(0, 0, 0, 0, 0));
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    [Test]
    public async Task Exercise_runs_point_at_stub_and_solution_folders()
    {
        var s = Book();
        var ex = BookLayout.For(s, s.Chapters.First()).Exercises.Single();
        await Assert.That(ex.Stub.Filter).IsEqualTo("/*/CsCheckBook.C01.Exercises/*/*[Exercise=C01-E1]");
        await Assert.That(ex.Solution.Filter).IsEqualTo("/*/CsCheckBook.C01.Solutions/*/*[Exercise=C01-E1]");
        await Assert.That(ex.Stub.Project).IsEqualTo("labs/C01-x/C01-x.csproj");
    }
}
