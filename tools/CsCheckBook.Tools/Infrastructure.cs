using System.IO.Compression;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace CsCheckBook.Tools;

internal sealed class ToolException(string message) : Exception(message);

/// <summary>간단한 인자 해석: 첫 토큰은 하위 명령, 나머지는 위치 인자와 --옵션.</summary>
internal sealed class Args
{
    internal static readonly HashSet<string> Valued =
    [
        with(StringComparer.Ordinal),
        "version", "from", "to", "chapter", "part", "stage", "level", "results", "promote",
        "out", "tfm", "config", "kind", "id", "files", "log", "target", "trx", "min", "results-dir", "filter", "diff-from",
    ];

    readonly Dictionary<string, string?> _options = [with(StringComparer.Ordinal)];
    public List<string> Positional { get; } = [];

    public Args(IEnumerable<string> tokens)
    {
        var list = tokens.ToList();
        for (var i = 0; i < list.Count; i++)
        {
            var token = list[i];
            if (!token.StartsWith("--", StringComparison.Ordinal)) { Positional.Add(token); continue; }
            var key = token[2..];
            string? value = null;
            var eq = key.IndexOf('=', StringComparison.Ordinal);
            if (eq >= 0) { value = key[(eq + 1)..]; key = key[..eq]; }
            else if (Valued.Contains(key) && i + 1 < list.Count) value = list[++i];
            _options[key] = value;
        }
    }

    public bool Has(string key) => _options.ContainsKey(key);
    public string? Get(string key) => _options.TryGetValue(key, out var v) ? v : null;
    public string Sub(int index = 0) => index < Positional.Count ? Positional[index] : "";

    /// <summary>받지 않는 옵션이 있으면 오류로 끝냅니다. 옵션 이름을 잘못 쓰면 조용히 무시되어 범위가 바뀌는 것을 막습니다.</summary>
    public Args Only(params string[] allowed)
    {
        var unknown = _options.Keys.Where(k => !allowed.Contains(k, StringComparer.Ordinal)).ToList();
        return unknown.Count == 0 ? this
            : throw new ToolException($"받지 않는 옵션입니다: {string.Join(", ", unknown.Select(k => "--" + k))} (받는 옵션: {string.Join(", ", allowed.Select(k => "--" + k))})");
    }
}

internal static partial class Repo
{
    public static string Root
    {
        get => field ??= Environment.GetEnvironmentVariable("CSCHECKBOOK_ROOT") ?? FindRoot();
        private set;
    }

    /// <summary>selftest가 임시 복사본을 저장소 루트로 쓰게 한다.</summary>
    public static void Override(string root) => Root = root;

    /// <summary>
    /// tasks.cs로 실행하면 실행 파일이 임시 캐시 폴더에 있으므로, 진입 파일의 폴더(EntryPointFileDirectoryPath)를 먼저 봅니다(D-042).
    /// 그다음 현재 폴더, 실행 파일 위치 순입니다.
    /// </summary>
    static string FindRoot() => FindRoot([AppContext.GetData("EntryPointFileDirectoryPath") as string, Environment.CurrentDirectory, AppContext.BaseDirectory]);

    internal static string FindRoot(IEnumerable<string?> starts)
    {
        foreach (var start in starts.OfType<string>())
            for (var d = new DirectoryInfo(start); d is not null; d = d.Parent)
                if (File.Exists(Path.Combine(d.FullName, "Directory.Packages.props")) && Directory.Exists(Path.Combine(d.FullName, "ssot")))
                    return d.FullName;
        throw new ToolException("저장소 루트(Directory.Packages.props와 ssot/가 있는 폴더)를 찾지 못했습니다.");
    }

    public static string P(params string[] parts) => Path.Combine([Root, .. parts]);
    public static string Rel(string full) => Path.GetRelativePath(Root, full).Replace('\\', '/');

    public static string CsCheckVersion
    {
        get
        {
            var m = CsCheckVersionPattern().Match(File.ReadAllText(P("Directory.Packages.props")));
            return m.Success ? m.Groups[1].Value.Trim() : throw new ToolException("Directory.Packages.props에서 CsCheckVersion을 찾지 못했습니다.");
        }
    }

    /// <summary>reference/ 아래 upstream 소스 폴더와 받은 zip의 이름입니다(D-038). 버전과 커밋은 ssot/sources.yaml의 upstream이 정합니다.</summary>
    public const string UpstreamFolder = "CsCheck";
    public const string UpstreamZip = "CsCheck.zip";

    /// <summary>교재 기준 TFM(Directory.Build.props). api.txt 기준선과 usage가 이 TFM을 쓴다.</summary>
    public const string PrimaryTfm = "net11.0";

    public static string ApiDir(string? version = null) => P("api", version ?? CsCheckVersion);

    [GeneratedRegex(@"<CsCheckVersion[^>]*>([^<]+)</CsCheckVersion>")]
    private static partial Regex CsCheckVersionPattern();
}

internal static class TextFile
{
    static readonly UTF8Encoding Utf8 = new(false);
    static readonly UTF8Encoding Utf8Bom = new(true);

    public static string Normalize(string s) => s.Replace("\r\n", "\n", StringComparison.Ordinal);

    /// <summary>내용이 다를 때만 쓴다. 바뀌었으면 true.</summary>
    public static bool Write(string path, string content, bool bom = false)
    {
        content = Normalize(content);
        if (File.Exists(path) && Normalize(File.ReadAllText(path)) == content) return false;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content, bom ? Utf8Bom : Utf8);
        return true;
    }

    public static bool Same(string path, string content) => File.Exists(path) && Normalize(File.ReadAllText(path)) == Normalize(content);
}

internal static class Json
{
    public static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options) + "\n";

    public static T Load<T>(string path) =>
        File.Exists(path)
            ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options) ?? throw new ToolException("JSON을 읽지 못했습니다: " + path)
            : throw new ToolException("파일이 없습니다: " + Repo.Rel(path));
}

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

internal static class Versions
{
    public static int Compare(string a, string b)
    {
        var (an, ap) = Split(a);
        var (bn, bp) = Split(b);
        var c = an.CompareTo(bn);
        if (c != 0) return c;
        if (ap == bp) return 0;
        if (ap.Length == 0) return 1;
        if (bp.Length == 0) return -1;
        return string.CompareOrdinal(ap, bp);
    }

    static (Version, string) Split(string v)
    {
        var dash = v.IndexOf('-', StringComparison.Ordinal);
        var core = dash < 0 ? v : v[..dash];
        return (Version.TryParse(core, out var parsed) ? parsed : new Version(0, 0), dash < 0 ? "" : v[(dash + 1)..]);
    }
}
