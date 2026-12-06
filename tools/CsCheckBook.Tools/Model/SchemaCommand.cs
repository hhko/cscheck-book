using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Model;

internal static class SchemaCommand
{
    public static int Run()
    {
        var options = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerOptions.Default)
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower,
        };
        var map = new (string Name, Type Type)[]
        {
            ("curriculum", typeof(CurriculumFile)), ("glossary", typeof(GlossaryFile)), ("exercises", typeof(ExercisesFile)),
            ("qa", typeof(QaFile)), ("sut-catalog", typeof(SutCatalogFile)), ("sources", typeof(SourcesFile)),
            ("release-map", typeof(ReleaseMapFile)), ("practices", typeof(PracticesFile)), ("api-scope", typeof(ApiScopeFile)), ("gates", typeof(GatesFile)), ("layout", typeof(LayoutFile)),
        };
        var changed = 0;
        foreach (var (name, type) in map)
        {
            var node = System.Text.Json.Schema.JsonSchemaExporter.GetJsonSchemaAsNode(options, type, new System.Text.Json.Schema.JsonSchemaExporterOptions { TreatNullObliviousAsNonNullable = true });
            if (TextFile.Write(Repo.P("ssot", "schemas", name + ".schema.json"), node.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }) + "\n")) changed++;
        }
        Console.WriteLine($"ssot schema: {map.Length}개 스키마, {changed}개 갱신 → ssot/schemas");
        return 0;
    }
}
