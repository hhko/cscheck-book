using System.IO.Compression;
using System.Text.Json;

namespace CsCheckBook.Tools.Core;

internal static class NuGet
{
    static readonly HttpClient Http = CreateClient();

    static HttpClient CreateClient()
    {
        var http = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("CsCheckBook.Tools/1.0");
        return http;
    }

    public static Task<string> GetStringAsync(string url) => Http.GetStringAsync(url);

    public static Task<byte[]> GetBytesAsync(string url) => Http.GetByteArrayAsync(url);

    /// <summary>NuGet 전역 패키지 폴더(NUGET_PACKAGES, 없으면 ~/.nuget/packages)입니다.</summary>
    public static string GlobalPackagesRoot => Environment.GetEnvironmentVariable("NUGET_PACKAGES")
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");

    /// <summary>패키지 폴더: NuGet 전역 캐시에 있으면 그것을, 없으면 artifacts/nuget에 내려받아 푼다.</summary>
    public static async Task<string> PackageDirAsync(string id, string version)
    {
        var lid = id.ToLowerInvariant();
        var lver = version.ToLowerInvariant();
        var global = Path.Combine(GlobalPackagesRoot, lid, lver);
        if (Directory.Exists(Path.Combine(global, "lib"))) return global;
        var dir = Repo.P("artifacts", "nuget", lid + "." + lver);
        if (Directory.Exists(Path.Combine(dir, "lib"))) return dir;
        var bytes = await Http.GetByteArrayAsync($"https://api.nuget.org/v3-flatcontainer/{lid}/{lver}/{lid}.{lver}.nupkg");
        Directory.CreateDirectory(dir);
        using var zip = new ZipArchive(new MemoryStream(bytes));
        zip.ExtractToDirectory(dir, overwriteFiles: true);
        return dir;
    }

    public static async Task<List<string>> VersionsAsync(string id)
    {
        using var doc = JsonDocument.Parse(await Http.GetStringAsync($"https://api.nuget.org/v3-flatcontainer/{id.ToLowerInvariant()}/index.json"));
        return [.. doc.RootElement.GetProperty("versions").EnumerateArray().Select(v => v.GetString()!)];
    }

    public static Task<string> NuspecAsync(string id, string version)
    {
        var lid = id.ToLowerInvariant();
        var lver = version.ToLowerInvariant();
        return Http.GetStringAsync($"https://api.nuget.org/v3-flatcontainer/{lid}/{lver}/{lid}.nuspec");
    }

    /// <summary>버전별 게시일(registration API). 실패하면 빈 사전.</summary>
    public static async Task<Dictionary<string, string>> PublishedAsync(string id)
    {
        Dictionary<string, string> result = [with(StringComparer.OrdinalIgnoreCase)];
        try
        {
            using var index = JsonDocument.Parse(await Http.GetStringAsync($"https://api.nuget.org/v3/registration5-semver1/{id.ToLowerInvariant()}/index.json"));
            foreach (var page in index.RootElement.GetProperty("items").EnumerateArray())
            {
                JsonDocument? pageDoc = null;
                var items = page.TryGetProperty("items", out var inline) ? inline : default;
                if (items.ValueKind != JsonValueKind.Array)
                {
                    pageDoc = JsonDocument.Parse(await Http.GetStringAsync(page.GetProperty("@id").GetString()!));
                    items = pageDoc.RootElement.GetProperty("items");
                }
                foreach (var leaf in items.EnumerateArray())
                {
                    var entry = leaf.GetProperty("catalogEntry");
                    var published = entry.GetProperty("published").GetString() ?? "";
                    result[entry.GetProperty("version").GetString()!] = published.Length >= 10 ? published[..10] : published;
                }
                pageDoc?.Dispose();
            }
        }
        catch (HttpRequestException) { }
        return result;
    }
}
