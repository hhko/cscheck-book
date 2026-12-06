using System.Text.RegularExpressions;
using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Api;

internal static partial class ReleaseMapCommand
{
    public static int Run(Args a)
    {
        if (a.Sub() != "suggest") throw new ToolException("사용법: release-map suggest");
        var dir = Repo.ApiDir();
        var notes = Json.Load<ReleaseNotesFile>(Path.Combine(dir, "release-notes.json"));
        var manifest = Json.Load<ApiManifest>(Path.Combine(dir, "manifest.json"));
        var byName = manifest.Families
            .Where(f => f.Name.Length >= 3 && f.Kind != "constructor")
            .SelectMany(f => new[] { (Token: f.Name.Split('<')[0], f.Key), (Token: f.Type.Split('<', '.')[0], f.Key) })
            .GroupBy(x => x.Token, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Key).Distinct().ToList(), StringComparer.Ordinal);
        List<ReleaseSuggestion> suggestions = [];
        foreach (var item in notes.Versions.SelectMany(v => v.Items))
        {
            var families = Identifier().Matches(item.Text).Select(m => m.Value)
                .Where(byName.ContainsKey)
                .SelectMany(t => byName[t].Where(k => k.EndsWith("." + t, StringComparison.Ordinal) || k == "api:" + t || k.StartsWith("api:" + t + "<", StringComparison.Ordinal)))
                .Distinct().Order(StringComparer.Ordinal).ToList();
            suggestions.Add(new ReleaseSuggestion { Id = item.Id, Text = item.Text, Families = families });
        }
        var path = Path.Combine(dir, "release-map.suggest.json");
        TextFile.Write(path, Json.Serialize(suggestions));
        Console.WriteLine($"release-map suggest: 항목 {suggestions.Count}개 중 {suggestions.Count(s => s.Families.Count > 0)}개에 API 후보 → {Repo.Rel(path)}");
        return 0;
    }

    [GeneratedRegex(@"[A-Za-z_][A-Za-z0-9_]*")]
    private static partial Regex Identifier();
}
