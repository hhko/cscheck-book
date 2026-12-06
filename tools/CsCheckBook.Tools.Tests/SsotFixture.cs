using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Tests;

/// <summary>파일을 읽지 않고 메모리에서 SSOT를 만듭니다. 판정 함수 테스트가 필요한 부분만 채웁니다.</summary>
internal static class SsotFixture
{
    public static Ssot With(IEnumerable<ChapterDef>? chapters = null, ApiScopeFile? scope = null, IEnumerable<ExerciseDef>? exercises = null) => new()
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
        Decisions = [],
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
