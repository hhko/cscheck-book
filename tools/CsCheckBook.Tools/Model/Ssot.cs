using System.Text.RegularExpressions;
using CsCheckBook.Tools.Core;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CsCheckBook.Tools.Model;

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
    public required LayoutFile Layout { get; init; }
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

    public static Ssot Load() => new Ssot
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
        Layout = LoadLayout(),
        Decisions = LoadDecisions(),
    }.Classify();

    public static LayoutFile LoadLayout() => LoadYaml<LayoutFile>("ssot/layout.yaml");

    /// <summary>장마다 실무 예제 장인지 정합니다. project가 layout.yaml의 capstone.dir과 같은 장이 실무 예제 장입니다.</summary>
    public Ssot Classify()
    {
        foreach (var c in Curriculum.Chapters) c.IsCapstone = Layout.Capstone.Dir.Length > 0 && c.Project == Layout.Capstone.Dir;
        return this;
    }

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
