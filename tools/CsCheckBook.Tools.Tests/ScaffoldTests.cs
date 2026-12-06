using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Generation;
using CsCheckBook.Tools.Model;
using CsCheckBook.Tools.Policy;
using Microsoft.CodeAnalysis.CSharp;

namespace CsCheckBook.Tools.Tests;

/// <summary>scaffold의 판정: 무엇을 다시 쓰는지, lab 프로젝트와 파일 규칙, 테스트 태그와 과제 짝 규칙.</summary>
public sealed class ScaffoldTests
{
    [Test]
    public async Task Changed_creates_missing_files_and_overwrites_only_generated_ones()
    {
        Dictionary<string, string> disk = [with(StringComparer.Ordinal)];
        disk["skeleton.csproj"] = "손으로 고친 뼈대";
        disk["Common/Out.cs"] = "a\r\nb\r\n";
        disk["Common/ShouldFail.cs"] = "옛 내용";
        var changed = ScaffoldCommand.Changed([
            ("skeleton.csproj", "템플릿", false),
            ("new.csproj", "템플릿", false),
            ("Common/Out.cs", "a\nb\n", true),
            ("Common/ShouldFail.cs", "새 내용", true),
            ("Common/LabSmokeTest.cs", "새 파일", true),
        ], disk.GetValueOrDefault);
        // 작성형 뼈대는 있으면 두고(학습자 코드), 생성물은 줄바꿈만 다르면 두고 내용이 다르면 다시 씁니다.
        await Assert.That(changed).IsEquivalentTo(["new.csproj", "Common/ShouldFail.cs", "Common/LabSmokeTest.cs"]);
    }

    [Test]
    [Arguments("""<Project><ItemGroup><ProjectReference Include="..\C01-x\C01-x.csproj" /></ItemGroup></Project>""", "다른 프로젝트를 참조하지 않습니다")]
    [Arguments("""<Project><ItemGroup><Compile Include="..\C01-x\Sut\A.cs" /></ItemGroup></Project>""", "폴더 밖 파일을")]
    [Arguments("""<Project><ItemGroup><None Link = "../shared.txt" /></ItemGroup></Project>""", "폴더 밖 파일을")]
    [Arguments("""<Project><ItemGroup><Compile Include="Sut\A.cs" /><PackageReference Include="CsCheck" /></ItemGroup></Project>""", "")]
    public async Task Lab_projects_do_not_share_files(string csproj, string expected)
    {
        var d = new Diagnostics();
        ScaffoldCommand.ProjectRules(d, "labs/C02-x/C02-x.csproj", csproj);
        if (expected.Length == 0) await Assert.That(d.Errors).IsEmpty();
        else await Assert.That(d.Errors.Single()).Contains(expected);
    }

    static List<string> FileErrors(string path, string source)
    {
        var d = new Diagnostics();
        ScaffoldCommand.FileRules(d, new CodeFile { Path = path, Chapter = "C05", Tree = CSharpSyntaxTree.ParseText(source, CSharpLintCommand.Parse) }, SsotFixture.Layout().Lab.Folders);
        return d.Errors;
    }

    [Test]
    public async Task Lab_files_follow_folder_namespace_and_using_rules()
    {
        const string ok = "using CsCheck;\nnamespace CsCheckBook.C05.Examples;\nclass A { void M() => Gen.Int.Sample(_ => true); }";
        await Assert.That(FileErrors("labs/C05-x/Examples/A.cs", ok)).IsEmpty();
        await Assert.That(FileErrors("labs/C05-x/Examples/Deep/A.cs", ok.Replace("Examples;", "Examples.Deep;", StringComparison.Ordinal))).IsEmpty();
        await Assert.That(FileErrors("labs/C05-x/Examples/A.cs", ok.Replace("C05", "C04", StringComparison.Ordinal)).Single()).Contains("네임스페이스는 CsCheckBook.C05.Examples 이어야 합니다(현재 CsCheckBook.C04.Examples)");
        await Assert.That(FileErrors("labs/C05-x/Examples/A.cs", ok.Replace("Examples;", "ExamplesX;", StringComparison.Ordinal)).Single()).Contains("네임스페이스는");
        await Assert.That(FileErrors("labs/C05-x/Examples/A.cs", ok.Replace("using CsCheck;\n", "", StringComparison.Ordinal)).Single()).Contains("using CsCheck; 를 파일마다 명시합니다");
        // CsCheck를 쓰지 않는 파일은 using이 없어도 됩니다.
        await Assert.That(FileErrors("labs/C05-x/Facts/B.cs", "namespace CsCheckBook.C05.Facts;\nclass B { }")).IsEmpty();
        await Assert.That(FileErrors("labs/C05-x/Helpers/A.cs", "namespace CsCheckBook.C05.Helpers;\nclass A { }").Single()).Contains("알 수 없는 lab 폴더: Helpers");
        await Assert.That(FileErrors("labs/C05-x/Common/Out.cs", "namespace CsCheckBook.Common;\nclass Out { }")).IsEmpty();
        await Assert.That(FileErrors("labs/C05-x/Program.cs", "class P { }")).IsEmpty();
    }

    [Test]
    [Arguments("using CsCheck;\nnamespace CsCheckBook.C05.Sut;\nclass A { }", "using CsCheck")]
    [Arguments("using TUnit.Core;\nnamespace CsCheckBook.C05.Sut;\nclass A { }", "using TUnit.Core")]
    [Arguments("namespace CsCheckBook.C05.Sut;\nclass A { CsCheck.Gen<int>? g; }", "CsCheck.Gen")]
    [Arguments("namespace CsCheckBook.C05.Sut;\nclass A { [Test] public void T() { } }", "Sut/에 테스트를 두지 않습니다")]
    public async Task Sut_does_not_depend_on_tests(string source, string expected)
    {
        var errors = FileErrors("labs/C05-x/Sut/A.cs", source);
        if (expected.Length > 0) await Assert.That(errors.Single()).Contains(expected);
        // 위반 하나는 한 번만 보고합니다: using 하나, 본문의 한정 이름 하나(중첩된 안쪽 이름은 세지 않음).
        else await Assert.That(errors).IsEquivalentTo([
            "labs/C05-x/Sut/A.cs: Sut/는 CsCheck, TUnit을 참조하지 않습니다(의존 방향: 구현 → 명세 → 테스트): using TUnit.Core.Interfaces",
            "labs/C05-x/Sut/A.cs: Sut/는 CsCheck, TUnit을 참조하지 않습니다: TUnit.Core.Interfaces.ITestExecutor",
        ]);
    }

    static TestEntry Test(string fqn, bool explicitTest = false, string file = "labs/C05-x/X.cs", string chapter = "C05", string[]? categories = null, params (string Key, string Value)[] props)
    {
        var t = new TestEntry { Fqn = fqn, File = file, Line = 1, Chapter = chapter, Explicit = explicitTest, Categories = [.. categories ?? []] };
        foreach (var (key, value) in props) t.Properties[key] = [value];
        return t;
    }

    static List<string> TestErrors(IEnumerable<ExerciseDef>? exercises = null, params TestEntry[] tests)
    {
        var d = new Diagnostics();
        ScaffoldCommand.TestRules(d, tests, exercises ?? [], SsotFixture.Layout());
        return d.Errors;
    }

    const string Ex = "CsCheckBook.C05.Exercises.E1.Solve";
    const string Sol = "CsCheckBook.C05.Solutions.E1.Solve";

    [Test]
    public async Task A_matched_stub_and_solution_with_tags_pass()
    {
        await Assert.That(TestErrors(
            [new ExerciseDef { Id = "C05-E1", Stub = Ex, Solution = Sol }],
            Test(Ex, true, props: [("Exercise", "C05-E1")]),
            Test(Sol, props: [("Exercise", "C05-E1"), ("Objective", "C05-O2")]),
            Test("CsCheckBook.C05.Examples.A.Slow", true, categories: ["Slow"]),
            Test("OrderFlow.Tests.Domain.P.T", file: "capstone/OrderFlow/tests/OrderFlow.Tests/P.cs", chapter: "C31"))).IsEmpty();
    }

    [Test]
    public async Task Tag_rules_report_each_violation()
    {
        await Assert.That(TestErrors(null, Test("CsCheckBook.C05.Examples.A.T", true)).Single()).Contains("[Explicit]는 과제(Exercises)와");
        await Assert.That(TestErrors(null, Test("CsCheckBook.C05.Examples.A.T", categories: ["Slow"])).Single()).Contains("Slow 테스트는 [Explicit]도");
        await Assert.That(TestErrors(null, Test(Ex, props: [("Exercise", "C05-E1")]))).Contains(e => e.Contains("과제 스텁은 [Explicit]와", StringComparison.Ordinal));
        await Assert.That(TestErrors(null, Test(Ex, true))).Contains(e => e.Contains("과제 스텁은 [Explicit]와", StringComparison.Ordinal));
        await Assert.That(TestErrors(null, Test("OrderFlow.Tests.Domain.P.T", file: "capstone/OrderFlow/tests/OrderFlow.Tests/P.cs", chapter: "")).Single()).Contains("capstone 테스트에는 [Property(\"Chapter\"");
        await Assert.That(TestErrors(null, Test("CsCheckBook.C05.Examples.A.T", props: [("Objective", "C04-O1")])).Single()).Contains("다른 장의 목표 태그: C04-O1 (이 장 C05)");
        await Assert.That(TestErrors(null, Test(Sol, props: [("Exercise", "C06-E1")]))).Contains(e => e.Contains("다른 장의 과제 태그: C06-E1", StringComparison.Ordinal));
    }

    [Test]
    public async Task Stub_and_solution_pair_by_exercise_id_and_method_name()
    {
        var renamed = TestErrors(null, Test(Ex, true, props: [("Exercise", "C05-E1")]), Test(Sol + "d", props: [("Exercise", "C05-E1")]));
        await Assert.That(renamed).IsEquivalentTo([
            Ex + ": C05-E1 스텁과 같은 메서드 이름의 정답이 없습니다",
            Sol + "d: C05-E1 정답과 같은 메서드 이름의 스텁이 없습니다",
        ]);
        var otherId = TestErrors(null, Test(Ex, true, props: [("Exercise", "C05-E1")]), Test(Sol, props: [("Exercise", "C05-E2")]));
        await Assert.That(otherId.Count).IsEqualTo(2);
    }

    [Test]
    public async Task Exercises_yaml_must_name_existing_tests()
    {
        var errors = TestErrors([new ExerciseDef { Id = "C05-E1", Stub = Ex, Solution = Sol }], Test(Ex, true, props: [("Exercise", "C05-E1")]), Test(Sol + "X", props: [("Exercise", "C05-E1")]));
        await Assert.That(errors).Contains("ssot/exercises.yaml C05-E1: solution 테스트가 없습니다: " + Sol);
        await Assert.That(errors.Any(e => e.Contains("stub 테스트가 없습니다", StringComparison.Ordinal))).IsFalse();
    }
}

/// <summary>실제 저장소의 scaffold: 생성물이 템플릿과 같고 규칙 위반이 없으며, 계획이 장마다 프로젝트와 기본 헬퍼를 냅니다.</summary>
[NotInParallel("Repo.Root")]
public sealed class ScaffoldRepoTests
{
    [Test]
    public async Task Real_repo_passes_verify()
    {
        await Assert.That(ScaffoldCommand.Verify(Ssot.Load()).Errors).IsEmpty();
    }

    [Test]
    public async Task Plan_covers_every_lab_with_default_helpers_and_marks_skeletons_write_once()
    {
        var s = Ssot.Load();
        List<(string Path, string Content, bool Overwrite)> plan = [.. ScaffoldCommand.Plan(s)];
        foreach (var c in s.Chapters.Where(c => !c.IsCapstone))
        {
            await Assert.That(plan.Single(x => x.Path == $"{c.Project}/{c.Id}-{c.Slug}.csproj").Overwrite).IsFalse();
            foreach (var h in ScaffoldCommand.DefaultHelpers)
            {
                var helper = plan.Single(x => x.Path == $"{c.Project}/Common/{h}.cs");
                await Assert.That(helper.Overwrite).IsTrue();
                await Assert.That(helper.Content).StartsWith(ScaffoldCommand.Header(h + ".cs"));
            }
        }
        await Assert.That(plan.Select(x => x.Path).Distinct().Count()).IsEqualTo(plan.Count);
        await Assert.That(plan.Where(x => x.Path.Contains("/Generated/ChapterSmokeTests.cs", StringComparison.Ordinal)).Count()).IsEqualTo(2);
    }

    /// <summary>실무 예제 뼈대(템플릿)의 테스트 프로젝트 경로가 layout.yaml의 tests, learning, testing과 같아야 합니다.</summary>
    [Test]
    public async Task Capstone_skeleton_matches_layout()
    {
        var s = Ssot.Load();
        var csprojs = ScaffoldCommand.Plan(s).Select(x => x.Path).Where(p => p.EndsWith(".csproj", StringComparison.Ordinal) && p.StartsWith(s.Layout.Capstone.Dir + "/", StringComparison.Ordinal)).ToList();
        foreach (var project in s.Layout.Capstone.TestProjects) await Assert.That(csprojs).Contains(project);
    }
}
