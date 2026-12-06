using System.Globalization;
using System.IO.Compression;
using System.Text.RegularExpressions;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Sources;

internal static partial class SourcesCommand
{
    public static int Run(Args a)
    {
        var s = Ssot.Load();
        return a.Sub() switch
        {
            "rehash" => Rehash(s),
            "drift" => Drift(s).Report("sources drift"),
            _ => throw new ToolException("사용법: sources rehash | sources drift"),
        };
    }

    public static string? Text(SourceDef x)
    {
        var path = Repo.P("reference", Repo.UpstreamFolder, x.Path);
        if (!File.Exists(path)) return null;
        var lines = TextFile.Normalize(File.ReadAllText(path)).Split('\n');
        if (x.Lines is null) return string.Join('\n', lines.Select(l => l.TrimEnd()));
        var m = Range().Match(x.Lines);
        if (!m.Success) return null;
        var from = int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        var to = m.Groups[2].Success ? int.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture) : from;
        if (from < 1 || to > lines.Length || from > to) return null;
        return string.Join('\n', lines.Skip(from - 1).Take(to - from + 1).Select(l => l.TrimEnd()));
    }

    public static string? Hash(SourceDef x) => Text(x) is { } t ? Hashing.Sha256(t)[..16] : null;

    static int Rehash(Ssot s)
    {
        var path = Repo.P("ssot", "sources.yaml");
        var text = File.ReadAllText(path);
        var changed = 0;
        foreach (var x in s.Sources.Sources)
        {
            var h = Hash(x);
            if (h is null) { Console.WriteLine("  ✗ " + x.Id + ": 파일 또는 줄 범위가 없습니다"); continue; }
            if (h == x.Sha256) continue;
            var pattern = new Regex("(id:\\s*" + Regex.Escape(x.Id) + "\\s*,[^\\n]*?sha256:\\s*)(\"[^\"]*\"|[^,}\\s]*)");
            if (!pattern.IsMatch(text)) { Console.WriteLine("  ✗ " + x.Id + ": 한 줄 항목에 sha256 필드가 없습니다"); continue; }
            text = pattern.Replace(text, m => m.Groups[1].Value + "\"" + h + "\"", 1);
            changed++;
        }
        TextFile.Write(path, text);
        Console.WriteLine($"sources rehash: {changed}개 갱신");
        return 0;
    }

    public static Diagnostics Drift(Ssot s)
    {
        var d = new Diagnostics();
        foreach (var x in s.Sources.Sources)
        {
            var h = Hash(x);
            if (h is null) { d.Error(x.Id, "파일 또는 줄 범위가 없습니다: " + x.Path + ":" + x.Lines); continue; }
            if (h == x.Sha256) continue;
            var hint = "";
            if (x.Symbol is not null)
            {
                var lines = File.ReadAllLines(Repo.P("reference", Repo.UpstreamFolder, x.Path));
                var at = Array.FindIndex(lines, l => l.Contains(x.Symbol, StringComparison.Ordinal));
                if (at >= 0) hint = $" (심벌 {x.Symbol}은 지금 {at + 1}행)";
            }
            d.Error(x.Id, "내용이 바뀌었습니다" + hint);
        }
        return d;
    }

    /// <summary>
    /// upstream 블록 규칙입니다. packageVersion은 Directory.Packages.props의 CsCheck 버전,
    /// zipComment는 reference/CsCheck.zip의 주석(GitHub가 받은 커밋을 적어 둠, 파일이 없으면 null)입니다.
    /// </summary>
    internal static void UpstreamRules(UpstreamDef? u, string? packageVersion, string? zipComment, Diagnostics d, string? nuspecCommit = null)
    {
        const string w = "ssot/sources.yaml upstream";
        if (u is null) { d.Error(w, "upstream(repo, commit, date, release)이 없습니다"); return; }
        if (!u.Repo.StartsWith("https://github.com/", StringComparison.Ordinal)) d.Error(w, "repo는 https://github.com/ 주소입니다: " + u.Repo);
        if (!Commit().IsMatch(u.Commit)) d.Error(w, "commit은 40자리 소문자 16진수입니다: " + u.Commit);
        if (!DateTimeOffset.TryParseExact(u.Date, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out _))
            d.Error(w, "date는 UTC ISO 8601(예: 2026-11-29T12:51:19Z)입니다: " + u.Date);
        if (packageVersion is null) d.Error(w, "Directory.Packages.props에서 CsCheckVersion을 찾지 못했습니다");
        else if (u.Release != packageVersion) d.Error(w, $"기록한 릴리스({u.Release})와 CsCheck 패키지 버전({packageVersion})이 다릅니다. upstream 원본과 패키지를 같은 릴리스로 맞춥니다");
        if (nuspecCommit is not null && nuspecCommit != u.Commit)
            d.Error(w, $"CsCheck {packageVersion} 패키지의 nuspec은 커밋 {nuspecCommit}에서 빌드했습니다(기록은 {u.Commit}). scripts/upstream.ps1로 맞춥니다");
        if (zipComment is not null && zipComment.Trim() != u.Commit)
            d.Error(w, $"reference/{Repo.UpstreamZip}은 커밋 {zipComment.Trim()}에서 받은 것입니다(기록은 {u.Commit})");
    }

    /// <summary>NuGet 전역 캐시에 있는 CsCheck 패키지 nuspec의 빌드 커밋입니다. 캐시에 없으면(복원 전) null입니다.</summary>
    internal static string? NuspecCommit(string packagesRoot, string? version)
    {
        if (version is null) return null;
        var path = Path.Combine(packagesRoot, "cscheck", version.ToLowerInvariant(), "cscheck.nuspec");
        return File.Exists(path) ? UpstreamCommand.NuspecRepository(File.ReadAllText(path))?.Commit : null;
    }

    /// <summary>Directory.Packages.props의 CsCheckVersion 속성 값입니다.</summary>
    internal static string? PackageVersion(string propsPath)
    {
        if (!File.Exists(propsPath)) return null;
        var m = PackageVersionProperty().Match(File.ReadAllText(propsPath));
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    /// <summary>zip 파일의 주석입니다. GitHub 압축 파일은 받은 커밋 해시를 주석에 담습니다. 파일이 없거나 주석이 비면 null입니다.</summary>
    internal static string? ZipComment(string zipPath)
    {
        if (!File.Exists(zipPath)) return null;
        using var zip = ZipFile.OpenRead(zipPath);
        return string.IsNullOrWhiteSpace(zip.Comment) ? null : zip.Comment;
    }

    [GeneratedRegex(@"^(\d+)(?:-(\d+))?$")]
    private static partial Regex Range();

    [GeneratedRegex("^[0-9a-f]{40}$")]
    private static partial Regex Commit();

    [GeneratedRegex(@"<CsCheckVersion\b[^>]*>([^<]+)</CsCheckVersion>")]
    private static partial Regex PackageVersionProperty();
}
