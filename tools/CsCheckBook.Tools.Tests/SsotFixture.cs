using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Tests;

/// <summary>파일을 읽지 않고 메모리에서 SSOT를 만듭니다. 판정 함수 테스트가 필요한 부분만 채웁니다.</summary>
internal static class SsotFixture
{
    public static Ssot With(IEnumerable<ChapterDef>? chapters = null, ApiScopeFile? scope = null, IEnumerable<ExerciseDef>? exercises = null) => new Ssot
    {
        Curriculum = new() { Chapters = [.. chapters ?? []] },
        Glossary = new(),
        Exercises = new() { Exercises = [.. exercises ?? []] },
        Qa = new(),
        Suts = new(),
        Sources = new(),
        ReleaseMap = new(),
        Practices = new(),
        ApiScope = scope ?? new(),
        Gates = new(),
        Layout = Layout(),
        Decisions = [],
    }.Classify();

    /// <summary>저장소의 ssot/layout.yaml과 같은 배치입니다(ValidateRuleTests가 실제 파일과 대조합니다).</summary>
    public static LayoutFile Layout() => new()
    {
        Solution = "CsCheckBook.slnx",
        Lab = new() { Root = "labs", Folders = ["Sut", "Common", "Examples", "Facts", "Exercises", "Solutions", "Specs"], TestKinds = ["Examples", "Facts", "Specs", "Solutions", "Exercises"] },
        Capstone = new()
        {
            Dir = "capstone/OrderFlow",
            Solution = "capstone/OrderFlow/OrderFlow.slnx",
            Tests = "capstone/OrderFlow/tests/OrderFlow.Tests/OrderFlow.Tests.csproj",
            Learning = "capstone/OrderFlow/tests/OrderFlow.Learning/OrderFlow.Learning.csproj",
            Testing = "capstone/OrderFlow/tests/OrderFlow.Testing/OrderFlow.Testing.csproj",
            BusinessRules = "capstone/OrderFlow/docs/business-rules.md",
            TestStrategy = "capstone/OrderFlow/docs/test-strategy.md",
        },
        Tools = new() { Project = "tools/CsCheckBook.Tools/CsCheckBook.Tools.csproj", Tests = "tools/CsCheckBook.Tools.Tests/CsCheckBook.Tools.Tests.csproj" },
    };

    public static ChapterDef Chapter(string id, string status = "coded", params string[] api) => new()
    {
        Id = id,
        Slug = "x",
        Project = "labs/" + id + "-x",
        Status = status,
        Objectives = [new() { Id = id + "-O1", Api = [.. api] }],
    };
}
