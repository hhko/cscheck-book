using System.Xml.Linq;
using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Api;

internal static class ReleaseNotesCommand
{
    public static async Task<int> RunAsync(Args a)
    {
        var version = a.Get("version") ?? Repo.CsCheckVersion;
        var versions = await NuGet.VersionsAsync("CsCheck");
        var published = await NuGet.PublishedAsync("CsCheck");
        using var gate = new SemaphoreSlim(8);
        var fetched = await Task.WhenAll(versions.Select(async v =>
        {
            await gate.WaitAsync();
            try { return (Version: v, Nuspec: await NuGet.NuspecAsync("CsCheck", v)); }
            finally { gate.Release(); }
        }));
        List<ReleaseVersion> list = [];
        foreach (var (v, nuspec) in fetched)
        {
            var notes = XDocument.Parse(nuspec).Descendants().FirstOrDefault(e => e.Name.LocalName == "releaseNotes")?.Value ?? "";
            var items = notes.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n')
                .Select(l => l.Trim().TrimStart('-', '*', '•').Trim())
                .Where(l => l.Length > 0)
                .Select((text, i) => new ReleaseItem { Id = "rel:" + v + "#" + (i + 1), Text = text })
                .ToList();
            list.Add(new ReleaseVersion { Version = v, Published = published.GetValueOrDefault(v), Items = items });
        }
        list.Sort((x, y) => Versions.Compare(x.Version, y.Version));
        var file = new ReleaseNotesFile { Package = "CsCheck", Source = "NuGet nuspec <releaseNotes>", Versions = list };
        var path = Path.Combine(Repo.ApiDir(version), "release-notes.json");
        TextFile.Write(path, Json.Serialize(file));
        Console.WriteLine($"release-notes: 버전 {list.Count}개, 항목 {list.Sum(v => v.Items.Count)}개 → {Repo.Rel(path)}");
        return 0;
    }
}
