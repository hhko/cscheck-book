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
/// 장마다 어느 프로젝트를 어떤 필터로 돌리는지 계산합니다. 경로는 layout.yaml(D-043), 장과 과제는 curriculum.yaml, exercises.yaml에서 읽습니다.
/// build, test, exercise 명령(D-042)과 render의 scripts/chapters.json이 이 한 곳을 씁니다.
/// </summary>
internal static class BookLayout
{
    public static ChapterRuns For(Ssot s, ChapterDef c)
    {
        var cap = s.Layout.Capstone;
        // 실무 예제 테스트 프로젝트의 루트 네임스페이스는 프로젝트 이름입니다(OrderFlow.Tests.Specs, OrderFlow.Learning.Solutions).
        var (tests, learning) = (LayoutFile.Name(cap.Tests), LayoutFile.Name(cap.Learning));
        Dictionary<string, TestRun> kinds;
        List<TestRun> runs;
        string project;
        if (c.IsCapstone)
        {
            project = cap.Tests;
            runs = [new(cap.Tests, $"/*/*/*/*[Chapter={c.Id}]", false), new(cap.Learning, $"/*/{learning}.Solutions/*/*[Chapter={c.Id}]", true)];
            kinds = new()
            {
                ["Examples"] = new(cap.Tests, $"/*/*/*/*[Chapter={c.Id}]", false),
                ["Specs"] = new(cap.Tests, $"/*/{tests}.Specs/*/*[Chapter={c.Id}]", false),
                ["Solutions"] = new(cap.Learning, $"/*/{learning}.Solutions/*/*[Chapter={c.Id}]", false),
                ["Exercises"] = new(cap.Learning, $"/*/{learning}.Exercises/*/*[Chapter={c.Id}]", false),
                ["Slow"] = new(cap.Tests, $"/*/*/*/*[(Chapter={c.Id})&(Category=Slow)]", false),
            };
        }
        else
        {
            project = $"{c.Project}/{c.Id}-{c.Slug}.csproj";
            runs = [new(project, null, false)];
            kinds = s.Layout.Lab.TestKinds.ToDictionary(k => k, k => new TestRun(project, $"/*/{c.Namespace}.{k}/*/*", false));
            kinds["Slow"] = new(project, "/*/*/*/*[Category=Slow]", false);
        }
        var exerciseProject = c.IsCapstone ? cap.Learning : project;
        var (stubs, solutions) = c.IsCapstone ? ($"/*/{learning}.Exercises/*/*", $"/*/{learning}.Solutions/*/*") : ($"/*/{c.Namespace}.Exercises/*/*", $"/*/{c.Namespace}.Solutions/*/*");
        List<ExerciseRuns> exercises = [.. s.Exercises.Exercises.Where(e => e.Chapter == c.Id).Select(e => new ExerciseRuns(e.Id, e.Type, e.Title,
            new(exerciseProject, $"{stubs}[Exercise={e.Id}]", false), new(exerciseProject, $"{solutions}[Exercise={e.Id}]", false)))];
        return new(c, project, runs, kinds, exercises);
    }

    /// <summary>도구 실행 파일 경로입니다. scripts/*.ps1이 chapters.json에서 읽습니다(C6에서 ps1과 함께 없어짐).</summary>
    public static string ToolsDll(LayoutFile layout) =>
        $"{LayoutFile.Dir(layout.Tools.Project)}/bin/Release/{Repo.PrimaryTfm}/{LayoutFile.Name(layout.Tools.Project)}.dll";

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
