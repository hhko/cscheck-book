using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Gates;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Sources;

/// <summary>
/// upstream 원본 갱신(D-037): 버전을 주면 NuGet nuspec에 적힌 빌드 커밋을 찾아 그 커밋의 소스로 reference/를 다시 만들고,
/// ssot/sources.yaml의 upstream과 Directory.Packages.props의 CsCheckVersion을 맞춥니다.
/// 인용 출처의 sha256은 고치지 않습니다. 바뀐 출처는 sources drift가 보고하고, 사람이 확인한 뒤 sources rehash를 돌립니다.
/// </summary>
internal static partial class UpstreamCommand
{
    const string Usage = "사용법: upstream fetch --version x | upstream restore";

    public static async Task<int> RunAsync(Args a)
    {
        if (a.Sub() == "restore") return await RestoreAsync();
        if (a.Sub() != "fetch") throw new ToolException(Usage);
        var version = a.Get("version") ?? throw new ToolException(Usage);
        try
        {
            return await FetchAsync(version);
        }
        catch (HttpRequestException e)
        {
            throw new ToolException($"내려받지 못했습니다({e.StatusCode?.ToString() ?? e.Message}). 버전 {version}이 NuGet에 있는지, 네트워크와 GitHub API 한도를 확인합니다");
        }
    }

    /// <summary>
    /// upstream restore: ssot/sources.yaml에 기록된 upstream 커밋으로 reference/CsCheck를 받습니다. SSOT와 패키지 버전은 바꾸지 않습니다.
    /// reference/는 git에 올리지 않으므로 CI와 새 클론이 이 명령으로 같은 원본을 받습니다(D-046). 받은 뒤 reference 검사가 기준선 해시와 대조합니다.
    /// </summary>
    static async Task<int> RestoreAsync()
    {
        var u = Ssot.Load().Sources.Upstream ?? throw new ToolException("ssot/sources.yaml에 upstream이 없습니다");
        var (owner, name) = GitHubName(u.Repo);
        var zipPath = Path.Combine(Path.GetTempPath(), $"cscheckbook-upstream-{u.Commit}.zip");
        try
        {
            await File.WriteAllBytesAsync(zipPath, await NuGet.GetBytesAsync($"https://codeload.github.com/{owner}/{name}/zip/{u.Commit}"));
        }
        catch (HttpRequestException e)
        {
            throw new ToolException($"내려받지 못했습니다({e.StatusCode?.ToString() ?? e.Message}). 네트워크를 확인합니다");
        }
        var zipCommit = SourcesCommand.ZipComment(zipPath)?.Trim();
        if (zipCommit != u.Commit) throw new ToolException($"받은 zip의 커밋({zipCommit ?? "없음"})이 기록된 커밋({u.Commit})과 다릅니다");
        ReplaceReference(zipPath, Repo.P("reference"), $"{name}-{u.Commit}");
        File.Delete(zipPath);
        Console.WriteLine($"reference/{Repo.UpstreamFolder} ← {u.Repo}/tree/{u.Commit} (CsCheck {u.Release}), 해시 {GateCommands.ReferenceHash()}");
        return 0;
    }

    static async Task<int> FetchAsync(string version)
    {
        var before = Repo.CsCheckVersion;
        var referenceBefore = GateCommands.ReferenceHash();
        var nuspec = await NuGet.NuspecAsync("CsCheck", version);
        var (repoUrl, commit) = NuspecRepository(nuspec) ?? throw new ToolException($"CsCheck {version}의 nuspec에 repository commit이 없습니다");
        var (owner, name) = GitHubName(repoUrl);
        Console.WriteLine($"CsCheck {version}: nuspec 커밋 {commit} ({owner}/{name})");

        var date = CommitDate(await NuGet.GetStringAsync($"https://api.github.com/repos/{owner}/{name}/commits/{commit}"));
        var zipPath = Path.Combine(Path.GetTempPath(), $"cscheckbook-upstream-{commit}.zip");
        await File.WriteAllBytesAsync(zipPath, await NuGet.GetBytesAsync($"https://codeload.github.com/{owner}/{name}/zip/{commit}"));
        var zipCommit = SourcesCommand.ZipComment(zipPath)?.Trim();
        if (zipCommit != commit) throw new ToolException($"받은 zip의 커밋({zipCommit ?? "없음"})이 nuspec 커밋({commit})과 다릅니다");

        var upstream = new UpstreamDef { Repo = $"https://github.com/{owner}/{name}", Commit = commit, Date = date, Release = version };
        ReplaceReference(zipPath, Repo.P("reference"), $"{name}-{commit}");
        File.Delete(zipPath);
        var sources = Repo.P("ssot", "sources.yaml");
        TextFile.Write(sources, WithUpstream(File.ReadAllText(sources), upstream));
        var props = Repo.P("Directory.Packages.props");
        TextFile.Write(props, WithPackageVersion(File.ReadAllText(props), version));

        Console.WriteLine($"reference/{Repo.UpstreamFolder} ← {upstream.Repo}/tree/{commit} ({date})");
        Console.WriteLine($"ssot/sources.yaml upstream, Directory.Packages.props CsCheckVersion: {before} → {version}");
        var referenceAfter = GateCommands.ReferenceHash();
        if (referenceAfter == referenceBefore) Console.WriteLine($"reference/ 해시는 그대로입니다({referenceAfter}).");
        else
        {
            Console.WriteLine($"reference/ 해시가 {referenceBefore ?? "(없음)"}에서 바뀌었습니다. 결정(D-###)에 아래 줄을 적어야 reference 검사가 통과합니다:");
            Console.WriteLine($"- reference-sha256: {referenceAfter}");
        }
        return 0;
    }

    /// <summary>nuspec의 &lt;repository url commit&gt;입니다. url 끝의 .git은 뗍니다. 없으면 null입니다.</summary>
    internal static (string Url, string Commit)? NuspecRepository(string nuspecXml)
    {
        var repo = XDocument.Parse(nuspecXml).Descendants().FirstOrDefault(e => e.Name.LocalName == "repository");
        var url = (string?)repo?.Attribute("url");
        var commit = (string?)repo?.Attribute("commit");
        if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(commit)) return null;
        return (url.Trim().EndsWith(".git", StringComparison.Ordinal) ? url.Trim()[..^4] : url.Trim(), commit.Trim());
    }

    /// <summary>GitHub 저장소 주소에서 소유자와 이름을 꺼냅니다.</summary>
    internal static (string Owner, string Name) GitHubName(string url)
    {
        var m = GitHubRepo().Match(url);
        return m.Success ? (m.Groups[1].Value, m.Groups[2].Value) : throw new ToolException("GitHub 저장소 주소가 아닙니다: " + url);
    }

    /// <summary>GitHub commits API 응답의 committer 날짜를 UTC ISO 8601(초 단위, Z)로 바꿉니다.</summary>
    internal static string CommitDate(string commitJson)
    {
        using var doc = JsonDocument.Parse(commitJson);
        if (!doc.RootElement.TryGetProperty("commit", out var c) || !c.TryGetProperty("committer", out var who) || !who.TryGetProperty("date", out var date)
            || !DateTimeOffset.TryParse(date.GetString(), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var at))
            throw new ToolException("GitHub 커밋 응답에 commit.committer.date가 없습니다");
        return at.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// zip을 reference/에 풉니다. zip의 최상위 폴더(topFolder)를 CsCheck로 바꾸고, zip은 reference/CsCheck.zip으로 둡니다.
    /// 이전 CsCheck 폴더는 지웁니다. 풀기에 실패하면 이전 원본을 그대로 둡니다.
    /// </summary>
    internal static void ReplaceReference(string zipPath, string referenceDir, string topFolder)
    {
        Directory.CreateDirectory(referenceDir);
        var staging = Path.Combine(referenceDir, ".upstream-staging");
        DeleteTree(staging);
        ZipFile.ExtractToDirectory(zipPath, staging);
        var extracted = Path.Combine(staging, topFolder);
        if (!Directory.Exists(extracted))
        {
            DeleteTree(staging);
            throw new ToolException($"zip 안에 {topFolder} 폴더가 없습니다");
        }
        var target = Path.Combine(referenceDir, Repo.UpstreamFolder);
        DeleteTree(target);
        Directory.Move(extracted, target);
        DeleteTree(staging);
        File.Copy(zipPath, Path.Combine(referenceDir, Repo.UpstreamZip), overwrite: true);
    }

    static void DeleteTree(string dir)
    {
        if (!Directory.Exists(dir)) return;
        // reference/를 읽기 전용으로 둔 경우에도 지울 수 있게 속성을 풉니다.
        foreach (var f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories)) File.SetAttributes(f, FileAttributes.Normal);
        Directory.Delete(dir, recursive: true);
    }

    /// <summary>sources.yaml의 upstream 블록을 새 값으로 바꿉니다. 블록 밖의 글은 그대로 둡니다.</summary>
    internal static string WithUpstream(string yaml, UpstreamDef u)
    {
        var text = TextFile.Normalize(yaml);
        var m = UpstreamBlock().Match(text);
        if (!m.Success) throw new ToolException("ssot/sources.yaml에 upstream 블록이 없습니다");
        var block = $"upstream:\n  repo: {u.Repo}\n  commit: {u.Commit}\n  date: \"{u.Date}\"\n  release: \"{u.Release}\"\n";
        return text[..m.Index] + block + text[(m.Index + m.Length)..];
    }

    /// <summary>Directory.Packages.props의 CsCheckVersion 값을 바꿉니다.</summary>
    internal static string WithPackageVersion(string props, string version)
    {
        var m = CsCheckVersionValue().Match(props);
        if (!m.Success) throw new ToolException("Directory.Packages.props에 CsCheckVersion이 없습니다");
        return props[..m.Groups[1].Index] + version + props[(m.Groups[1].Index + m.Groups[1].Length)..];
    }

    [GeneratedRegex(@"^https://github\.com/([^/\s]+)/([^/\s]+?)(?:\.git)?/?$")]
    private static partial Regex GitHubRepo();

    [GeneratedRegex(@"^upstream:\n(?:[ \t]+[^\n]*\n)+", RegexOptions.Multiline)]
    private static partial Regex UpstreamBlock();

    [GeneratedRegex(@"<CsCheckVersion\b[^>]*>([^<]+)</CsCheckVersion>")]
    private static partial Regex CsCheckVersionValue();
}
