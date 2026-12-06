using System.Runtime.Loader;
using CsCheckBook.Tools.Core;
using PublicApiGenerator;

namespace CsCheckBook.Tools.Api;

internal static class SnapshotCommand
{
    public static async Task<int> RunAsync(Args a)
    {
        var version = a.Get("version") ?? Repo.CsCheckVersion;
        var pkg = await NuGet.PackageDirAsync("CsCheck", version);
        var outDir = Repo.ApiDir(version);
        Directory.CreateDirectory(outDir);
        var tfms = Directory.GetDirectories(Path.Combine(pkg, "lib")).Select(d => Path.GetFileName(d)).Order(StringComparer.Ordinal).ToList();
        Dictionary<string, ApiMember> members = [with(StringComparer.Ordinal)];
        foreach (var tfm in tfms)
        {
            var dll = Path.Combine(pkg, "lib", tfm, "CsCheck.dll");
            if (!File.Exists(dll)) continue;
            if (tfm == Repo.PrimaryTfm)
                TextFile.Write(Path.Combine(outDir, "CsCheck." + tfm + ".api.txt"), PublicApi(dll));
            foreach (var m in RoslynApi.Members(dll))
            {
                if (members.TryGetValue(m.Id, out var existing)) existing.Tfms.Add(tfm);
                else { m.Tfms.Add(tfm); members[m.Id] = m; }
            }
        }
        var ordered = members.Values.OrderBy(m => m.Family, StringComparer.Ordinal).ThenBy(m => m.Id, StringComparer.Ordinal).ToList();
        var manifest = new ApiManifest
        {
            Package = "CsCheck",
            Version = version,
            Tfms = tfms,
            Members = ordered,
            Families = [.. ordered.GroupBy(m => m.Family).Select(g => new ApiFamily
            {
                Key = g.Key,
                Type = g.First().Type,
                Name = g.First().Name,
                Kind = g.First().Kind,
                Category = g.First().Category,
                Overloads = g.Count(),
                Obsolete = g.All(x => x.Obsolete is not null),
                ObsoleteError = g.All(x => x.Obsolete?.IsError == true),
                Extension = g.Any(x => x.Extension),
                Tfms = [.. g.SelectMany(x => x.Tfms).Distinct().Order(StringComparer.Ordinal)],
                Summary = g.Select(x => x.Summary).FirstOrDefault(s => !string.IsNullOrEmpty(s)),
            })],
        };
        TextFile.Write(Path.Combine(outDir, "manifest.json"), Json.Serialize(manifest));
        var types = manifest.Members.Select(m => m.Type).Distinct().Count();
        Console.WriteLine($"snapshot {version}: 타입 {types}개, 패밀리 {manifest.Families.Count}개, 멤버 {manifest.Members.Count}개 → {Repo.Rel(outDir)}");
        return 0;
    }

    static string PublicApi(string dll)
    {
        var alc = new AssemblyLoadContext("snapshot", isCollectible: true);
        try
        {
            var assembly = alc.LoadFromAssemblyPath(Path.GetFullPath(dll));
            return assembly.GeneratePublicApi();
        }
        finally
        {
            alc.Unload();
        }
    }
}
