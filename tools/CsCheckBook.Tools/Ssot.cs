using System.Text.Json;
using System.Text.RegularExpressions;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CsCheckBook.Tools;

// ───────────── 작성형 SSOT 모델 (YAML, snake_case) ─────────────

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

/// <summary>reference/CsCheck-master를 받은 upstream 커밋입니다. 인용 출처의 경로, 줄, 해시는 모두 이 커밋 기준입니다.</summary>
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

internal sealed class Diagnostics
{
    public List<string> Errors { get; } = [];
    public List<string> Warnings { get; } = [];
    public void Error(string where, string message) => Errors.Add(where + ": " + message);
    public void Warn(string where, string message) => Warnings.Add(where + ": " + message);

    public int Report(string title, bool quiet = false)
    {
        foreach (var e in Errors) Console.WriteLine("  ✗ " + e);
        if (!quiet) foreach (var w in Warnings) Console.WriteLine("  ! " + w);
        Console.WriteLine(Errors.Count == 0
            ? $"{title}: PASS (경고 {Warnings.Count})"
            : $"{title}: FAIL (오류 {Errors.Count}, 경고 {Warnings.Count})");
        return Errors.Count == 0 ? 0 : 1;
    }
}

// ───────────── 로더 ─────────────

internal sealed partial class Ssot
{
    public required CurriculumFile Curriculum { get; init; }
    public required GlossaryFile Glossary { get; init; }
    public required ExercisesFile Exercises { get; init; }
    public required QaFile Qa { get; init; }
    public required SutCatalogFile Suts { get; init; }
    public required SourcesFile Sources { get; init; }
    public required ReleaseMapFile ReleaseMap { get; init; }
    public required PracticesFile Practices { get; init; }
    public required ApiScopeFile ApiScope { get; init; }
    public required GatesFile Gates { get; init; }
    public required List<Decision> Decisions { get; init; }

    public IEnumerable<ChapterDef> Chapters => Curriculum.Chapters;
    public ChapterDef? Chapter(string id) => Curriculum.Chapters.FirstOrDefault(c => c.Id == id);

    public static readonly string[] Statuses = ["planned", "coded", "verified", "written"];
    public static int Rank(string status) => Array.IndexOf(Statuses, status);

    static readonly IDeserializer Yaml = new DeserializerBuilder()
        .WithNamingConvention(UnderscoredNamingConvention.Instance)
        .Build();

    public static T LoadYaml<T>(string relPath) where T : new()
    {
        var path = Repo.P(relPath);
        if (!File.Exists(path)) throw new ToolException("SSOT 파일이 없습니다: " + relPath);
        try
        {
            return Yaml.Deserialize<T>(File.ReadAllText(path)) ?? new T();
        }
        catch (YamlException e)
        {
            throw new ToolException($"{relPath}({e.Start.Line},{e.Start.Column}): {e.InnerException?.Message ?? e.Message}");
        }
    }

    public static Ssot Load() => new()
    {
        Curriculum = LoadYaml<CurriculumFile>("ssot/curriculum.yaml"),
        Glossary = LoadYaml<GlossaryFile>("ssot/glossary.yaml"),
        Exercises = LoadYaml<ExercisesFile>("ssot/exercises.yaml"),
        Qa = LoadYaml<QaFile>("ssot/qa.yaml"),
        Suts = LoadYaml<SutCatalogFile>("ssot/sut-catalog.yaml"),
        Sources = LoadYaml<SourcesFile>("ssot/sources.yaml"),
        ReleaseMap = LoadYaml<ReleaseMapFile>("ssot/release-map.yaml"),
        Practices = LoadYaml<PracticesFile>("ssot/practices.yaml"),
        ApiScope = LoadYaml<ApiScopeFile>("ssot/api-scope.yaml"),
        Gates = LoadYaml<GatesFile>("ssot/gates.yaml"),
        Decisions = LoadDecisions(),
    };

    /// <summary>decisions.md: "## D-001 제목" 머리와 "- removes: a, b" / "- gates-sha256: x" / "- reference-sha256: x" / "- skips: a" 줄.</summary>
    public static List<Decision> LoadDecisions()
    {
        var path = Repo.P("ssot", "decisions.md");
        return File.Exists(path) ? ParseDecisions(File.ReadAllLines(path)) : [];
    }

    internal static List<Decision> ParseDecisions(IEnumerable<string> lines)
    {
        List<Decision> list = [];
        Decision? current = null;
        foreach (var line in lines)
        {
            var h = DecisionHeading().Match(line);
            if (h.Success)
            {
                current = new Decision { Id = h.Groups[1].Value, Title = h.Groups[2].Value.Trim() };
                list.Add(current);
                continue;
            }
            if (current is null) continue;
            var f = DecisionField().Match(line);
            if (!f.Success) continue;
            var values = f.Groups[2].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(v => v.Trim('`')).ToList();
            switch (f.Groups[1].Value)
            {
                case "removes": current.Removes.AddRange(values); break;
                case "gates-sha256": current.GatesSha256.AddRange(values); break;
                case "reference-sha256": current.ReferenceSha256.AddRange(values); break;
                case "skips": current.Skips.AddRange(values); break;
            }
        }
        return list;
    }

    [GeneratedRegex(@"^##\s+(D-\d{3})\s+(.*)$")]
    private static partial Regex DecisionHeading();

    [GeneratedRegex(@"^\s*-\s*(removes|gates-sha256|reference-sha256|skips)\s*:\s*(.+)$")]
    private static partial Regex DecisionField();
}

internal static class Hashing
{
    public static string Sha256(byte[] bytes) => Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(bytes));
    public static string Sha256(string text) => Sha256(System.Text.Encoding.UTF8.GetBytes(TextFile.Normalize(text)));
    public static string FileSha256(string path) => Sha256(File.ReadAllText(path));
}

internal static class Git
{
    public static (int Code, string Output) Run(params string[] args)
    {
        var psi = new System.Diagnostics.ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = Repo.Root };
        foreach (var a in args) psi.ArgumentList.Add(a);
        using var p = System.Diagnostics.Process.Start(psi)!;
        var output = p.StandardOutput.ReadToEnd();
        p.StandardError.ReadToEnd();
        p.WaitForExit();
        return (p.ExitCode, output);
    }

    public static string? Head()
    {
        var (code, output) = Run("rev-parse", "--short=10", "HEAD");
        return code == 0 ? output.Trim() : null;
    }

    public static bool Dirty()
    {
        var (code, output) = Run("status", "--porcelain");
        return code == 0 && output.Trim().Length > 0;
    }

    /// <summary>HEAD 대비 바뀐 파일(스테이지, 작업 트리, 추적 안 된 파일). git이 없으면 null.</summary>
    public static List<string>? ChangedFiles()
    {
        var (code, output) = Run("status", "--porcelain", "-uall");
        if (code != 0) return null;
        return [.. output.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Length > 3 ? l[3..].Trim().Trim('"') : "")
            .Select(l => l.Contains(" -> ", StringComparison.Ordinal) ? l[(l.IndexOf(" -> ", StringComparison.Ordinal) + 4)..] : l)
            .Where(l => l.Length > 0)];
    }

    /// <summary>
    /// 커밋이 HEAD의 히스토리에 있는지 봅니다. 객체만 남은 커밋(고쳐 쓴 히스토리의 옛 해시)은 원격 클론에 없으므로 거절합니다.
    /// 얕은 클론에서는 옛 커밋을 모르므로 CI는 전체 히스토리를 받아야 합니다(fetch-depth: 0).
    /// </summary>
    public static bool InHistory(string hash) => Run("merge-base", "--is-ancestor", hash, "HEAD").Code == 0;
}
