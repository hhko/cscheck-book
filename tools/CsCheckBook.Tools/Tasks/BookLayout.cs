using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Tasks;

/// <summary>실행 대상: 프로젝트(또는 솔루션)와 treenode 필터. AllowEmpty면 필터에 맞는 테스트가 없어도(MTP 종료 코드 8) 실패로 보지 않습니다.</summary>
internal sealed record TestRun(string Project, string? Filter, bool AllowEmpty);

/// <summary>과제 하나의 스텁과 정답 실행 대상입니다.</summary>
internal sealed record ExerciseRuns(string Id, string Type, string Title, TestRun Stub, TestRun Solution);

/// <summary>장 하나의 프로젝트, 기본 실행 대상, 폴더 종류별 실행 대상, 과제입니다.</summary>
internal sealed record ChapterRuns(ChapterDef Chapter, string Project, IReadOnlyList<TestRun> Runs, IReadOnlyDictionary<string, TestRun> Kinds, IReadOnlyList<ExerciseRuns> Exercises);

/// <summary>
/// 저장소의 빌드, 테스트 대상 배치입니다. 장마다 어느 프로젝트를 어떤 필터로 돌리는지를 SSOT(curriculum, exercises)에서 계산합니다.
/// build, test, exercise 명령(D-042)과 render의 scripts/chapters.json이 이 한 곳을 씁니다.
/// </summary>
internal static class BookLayout
{
    public const string Solution = "CsCheckBook.slnx";
    public const string CapstoneDir = "capstone/OrderFlow";
    public const string CapstoneSolution = "capstone/OrderFlow/OrderFlow.slnx";
    public const string CapstoneTests = "capstone/OrderFlow/tests/OrderFlow.Tests/OrderFlow.Tests.csproj";
    public const string CapstoneLearning = "capstone/OrderFlow/tests/OrderFlow.Learning/OrderFlow.Learning.csproj";
    public const string ToolsProject = "tools/CsCheckBook.Tools/CsCheckBook.Tools.csproj";
    public const string ToolsTests = "tools/CsCheckBook.Tools.Tests/CsCheckBook.Tools.Tests.csproj";
    public const string ToolsDll = "tools/CsCheckBook.Tools/bin/Release/net11.0/CsCheckBook.Tools.dll";

    /// <summary>lab 폴더 종류(test --kind). 순서는 출력 순서입니다.</summary>
    public static readonly string[] LabKinds = ["Examples", "Facts", "Specs", "Solutions", "Exercises"];

    public static ChapterRuns For(Ssot s, ChapterDef c)
    {
        Dictionary<string, TestRun> kinds;
        List<TestRun> runs;
        string project;
        if (c.IsCapstone)
        {
            project = CapstoneTests;
            runs = [new(CapstoneTests, $"/*/*/*/*[Chapter={c.Id}]", false), new(CapstoneLearning, $"/*/OrderFlow.Learning.Solutions/*/*[Chapter={c.Id}]", true)];
            kinds = new()
            {
                ["Examples"] = new(CapstoneTests, $"/*/*/*/*[Chapter={c.Id}]", false),
                ["Specs"] = new(CapstoneTests, $"/*/OrderFlow.Tests.Specs/*/*[Chapter={c.Id}]", false),
                ["Solutions"] = new(CapstoneLearning, $"/*/OrderFlow.Learning.Solutions/*/*[Chapter={c.Id}]", false),
                ["Exercises"] = new(CapstoneLearning, $"/*/OrderFlow.Learning.Exercises/*/*[Chapter={c.Id}]", false),
                ["Slow"] = new(CapstoneTests, $"/*/*/*/*[(Chapter={c.Id})&(Category=Slow)]", false),
            };
        }
        else
        {
            project = $"{c.Project}/{c.Id}-{c.Slug}.csproj";
            runs = [new(project, null, false)];
            kinds = LabKinds.ToDictionary(k => k, k => new TestRun(project, $"/*/{c.Namespace}.{k}/*/*", false));
            kinds["Slow"] = new(project, "/*/*/*/*[Category=Slow]", false);
        }
        var exerciseProject = c.IsCapstone ? CapstoneLearning : project;
        var (stubs, solutions) = c.IsCapstone ? ("/*/OrderFlow.Learning.Exercises/*/*", "/*/OrderFlow.Learning.Solutions/*/*") : ($"/*/{c.Namespace}.Exercises/*/*", $"/*/{c.Namespace}.Solutions/*/*");
        List<ExerciseRuns> exercises = [.. s.Exercises.Exercises.Where(e => e.Chapter == c.Id).Select(e => new ExerciseRuns(e.Id, e.Type, e.Title,
            new(exerciseProject, $"{stubs}[Exercise={e.Id}]", false), new(exerciseProject, $"{solutions}[Exercise={e.Id}]", false)))];
        return new(c, project, runs, kinds, exercises);
    }

    /// <summary>장 ID(대소문자 무시)로 장을 찾습니다.</summary>
    public static ChapterDef Chapter(Ssot s, string id) =>
        s.Chapters.FirstOrDefault(c => c.Id.Equals(id, StringComparison.OrdinalIgnoreCase))
        ?? throw new ToolException($"없는 장입니다: {id} (dotnet tasks.cs -- list로 목록 확인)");

    /// <summary>Part ID(대소문자 무시)에 속한 장입니다.</summary>
    public static IReadOnlyList<ChapterDef> PartChapters(Ssot s, string id)
    {
        var part = s.Curriculum.Parts.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase)) ?? throw new ToolException($"없는 Part입니다: {id}");
        return [.. s.Chapters.Where(c => c.Part == part.Id)];
    }
}
