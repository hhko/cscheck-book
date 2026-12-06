using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Model;

internal sealed class CurriculumFile
{
    public List<PartDef> Parts { get; set; } = [];
    public List<ChapterDef> Chapters { get; set; } = [];
    public List<PathDef> Paths { get; set; } = [];
    public List<string> TemplateSections { get; set; } = [];
}

internal sealed class PartDef
{
    public string Id { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
}

internal sealed class ChapterDef
{
    public string Id { get; set; } = "";
    public string Part { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Title { get; set; } = "";
    /// <summary>labs/Cnn-slug 또는 capstone/OrderFlow</summary>
    public string Project { get; set; } = "";
    public List<string> Helpers { get; set; } = [];
    public string Purpose { get; set; } = "";
    public string Background { get; set; } = "";
    public List<string> Prerequisites { get; set; } = [];
    public List<ObjectiveDef> Objectives { get; set; } = [];
    public List<string> Terms { get; set; } = [];
    public List<string> Sources { get; set; } = [];
    public List<string> Releases { get; set; } = [];
    public string Status { get; set; } = "planned";

    public bool IsCapstone => Project.StartsWith("capstone/", StringComparison.Ordinal);
    public string Namespace => "CsCheckBook." + Id;
}

internal sealed class ObjectiveDef
{
    public string Id { get; set; } = "";
    public string Text { get; set; } = "";
    public List<string> Api { get; set; } = [];
}

internal sealed class PathDef
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Chapters { get; set; } = [];
}

internal sealed class GlossaryFile { public List<TermDef> Terms { get; set; } = []; }

internal sealed class TermDef
{
    public string Id { get; set; } = "";
    public string Ko { get; set; } = "";
    public string En { get; set; } = "";
    public string FirstUse { get; set; } = "";
    public List<string> Code { get; set; } = [];
    public string Definition { get; set; } = "";
    public string? Description { get; set; }
    public List<string> Allowed { get; set; } = [];
    public List<string> Forbidden { get; set; } = [];
    public string Category { get; set; } = "";
    public string IntroducedIn { get; set; } = "";
    public List<string> Related { get; set; } = [];
    public List<string> Api { get; set; } = [];
    public List<string> Sources { get; set; } = [];
}

internal sealed class ExercisesFile { public List<ExerciseDef> Exercises { get; set; } = []; }

internal sealed class ExerciseDef
{
    public string Id { get; set; } = "";
    public string Chapter { get; set; } = "";
    public string Type { get; set; } = "";
    public int Difficulty { get; set; }
    public string Title { get; set; } = "";
    public string Summary { get; set; } = "";
    public List<string> Objectives { get; set; } = [];
    public string? Sut { get; set; }
    public string? Stub { get; set; }
    public string? Solution { get; set; }
    public List<string> Hints { get; set; } = [];
    public string? Explanation { get; set; }
    public string? ExpectedCounterexample { get; set; }
    public List<string> Mutants { get; set; } = [];
}

internal sealed class QaFile { public List<QaDef> Items { get; set; } = []; }

internal sealed class QaDef
{
    public string Id { get; set; } = "";
    public string Chapter { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Topic { get; set; } = "";
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
    public bool Claim { get; set; }
    public string? BackedBy { get; set; }
    public List<string> Terms { get; set; } = [];
    public List<string> Api { get; set; } = [];
}

internal sealed class SutCatalogFile { public List<SutDef> Suts { get; set; } = []; }

internal sealed class SutDef
{
    public string Id { get; set; } = "";
    public string Chapter { get; set; } = "";
    public string Type { get; set; } = "";
    public string Purpose { get; set; } = "";
    public List<SutVariant> Variants { get; set; } = [];
}

internal sealed class SutVariant
{
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "";
    public string? Description { get; set; }
    public string? CaughtBy { get; set; }
}

internal sealed class SourcesFile
{
    public UpstreamDef? Upstream { get; set; }
    public List<SourceDef> Sources { get; set; } = [];
}

/// <summary>reference/CsCheck를 받은 upstream 커밋입니다. 인용 출처의 경로, 줄, 해시는 모두 이 커밋 기준입니다.</summary>
internal sealed class UpstreamDef
{
    public string Repo { get; set; } = "";
    public string Commit { get; set; } = "";
    public string Date { get; set; } = "";
    public string Release { get; set; } = "";
}

internal sealed class SourceDef
{
    public string Id { get; set; } = "";
    public string Path { get; set; } = "";
    public string? Lines { get; set; }
    public string? Symbol { get; set; }
    public string? Sha256 { get; set; }
    public string Description { get; set; } = "";
}

internal sealed class ReleaseMapFile { public List<ReleaseMapItem> Items { get; set; } = []; }

internal sealed class ReleaseMapItem
{
    public string Rel { get; set; } = "";
    public string Kind { get; set; } = "";
    public List<string> Chapters { get; set; } = [];
    public List<string> Api { get; set; } = [];
    public string? Note { get; set; }
}

internal sealed class PracticesFile { public List<PracticeDef> Practices { get; set; } = []; }

internal sealed class PracticeDef
{
    public string Id { get; set; } = "";
    public string Area { get; set; } = "";
    public string Rule { get; set; } = "";
    public string Why { get; set; } = "";
    public string Chapter { get; set; } = "";
    public string Verify { get; set; } = "";
    public List<string> Demos { get; set; } = [];
    public List<string> Sources { get; set; } = [];
    public List<string> Terms { get; set; } = [];
}

internal sealed class ApiScopeFile
{
    public List<ScopeRule> Rules { get; set; } = [];
    public List<ScopeFamily> Families { get; set; } = [];
}

internal sealed class ScopeRule
{
    public string Id { get; set; } = "";
    public string Pattern { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Note { get; set; } = "";
    public List<string> Except { get; set; } = [];
    /// <summary>비어 있으면 모든 종류. 예: [type]이면 타입 패밀리만 제외한다.</summary>
    public List<string> Kinds { get; set; } = [];
}

internal sealed class ScopeFamily
{
    public string Key { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Note { get; set; } = "";
}

internal sealed class GatesFile
{
    public int Version { get; set; }
    public List<GateLevel> Levels { get; set; } = [];
}

internal sealed class GateLevel
{
    public string Id { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Includes { get; set; } = [];
    public List<GateStep> Steps { get; set; } = [];
}

internal sealed class GateStep
{
    public string Id { get; set; } = "";
    public string Description { get; set; } = "";
    /// <summary>tool | script</summary>
    public string Run { get; set; } = "";
    public List<string> Args { get; set; } = [];
    /// <summary>비어 있으면 항상. promote=written 처럼 조건을 둔다.</summary>
    public string? When { get; set; }
    /// <summary>each-chapter: 대상 Part, 단계의 장마다 반복</summary>
    public string? ForEach { get; set; }
}

internal sealed class Decision
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public List<string> Removes { get; set; } = [];
    public List<string> GatesSha256 { get; set; } = [];
    public List<string> ReferenceSha256 { get; set; } = [];
    public List<string> Skips { get; set; } = [];
}
