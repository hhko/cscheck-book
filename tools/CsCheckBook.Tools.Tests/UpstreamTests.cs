using System.IO.Compression;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Generation;
using CsCheckBook.Tools.Model;
using CsCheckBook.Tools.Sources;

namespace CsCheckBook.Tools.Tests;

/// <summary>upstream 기준 커밋(D-036)의 판정: 형식, 패키지 버전과 릴리스, 받아 둔 zip의 커밋을 대조하고, 부록 G와 README에 링크로 드러냅니다.</summary>
public sealed class UpstreamTests
{
    const string Sha = "d32f57134bf24ad86cee1bdc13262def8de62764";
    static readonly string Scratch = Path.Combine(Path.GetTempPath(), "cscheckbook-upstream-tests");

    [After(Class)]
    public static void Cleanup()
    {
        if (Directory.Exists(Scratch)) Directory.Delete(Scratch, true);
    }

    static UpstreamDef Good() => new() { Repo = "https://github.com/AnthonyLloyd/CsCheck", Commit = Sha, Date = "2026-11-29T12:51:19Z", Release = "5.0.2" };

    static List<string> Errors(UpstreamDef? u, string? package = "5.0.2", string? zip = null)
    {
        var d = new Diagnostics();
        SourcesCommand.UpstreamRules(u, package, zip, d);
        return d.Errors;
    }

    [Test]
    public async Task A_matching_upstream_has_no_errors()
    {
        await Assert.That(Errors(Good())).IsEmpty();
        await Assert.That(Errors(Good(), zip: Sha + "\n")).IsEmpty();
    }

    [Test]
    public async Task Missing_upstream_is_an_error() =>
        await Assert.That(Errors(null)).IsEquivalentTo(["ssot/sources.yaml upstream: upstream(repo, commit, date, release)이 없습니다"]);

    [Test]
    [Arguments("d32f571")]
    [Arguments("D32F57134BF24AD86CEE1BDC13262DEF8DE62764")]
    [Arguments("master")]
    public async Task Commit_must_be_a_full_lowercase_hash(string commit)
    {
        var u = Good();
        u.Commit = commit;
        await Assert.That(Errors(u)).IsEquivalentTo(["ssot/sources.yaml upstream: commit은 40자리 소문자 16진수입니다: " + commit]);
    }

    [Test]
    [Arguments("2026-11-29")]
    [Arguments("2026-11-29T21:51:19+09:00")]
    [Arguments("2026-13-29T12:51:19Z")]
    public async Task Date_must_be_utc_iso_8601(string date)
    {
        var u = Good();
        u.Date = date;
        await Assert.That(Errors(u)).IsEquivalentTo(["ssot/sources.yaml upstream: date는 UTC ISO 8601(예: 2026-11-29T12:51:19Z)입니다: " + date]);
    }

    [Test]
    public async Task Repo_must_be_a_github_address()
    {
        var u = Good();
        u.Repo = "http://example.com/CsCheck";
        await Assert.That(Errors(u)).IsEquivalentTo(["ssot/sources.yaml upstream: repo는 https://github.com/ 주소입니다: http://example.com/CsCheck"]);
    }

    [Test]
    public async Task Release_must_match_the_package_version()
    {
        // 패키지만 올리고 upstream 원본을 그대로 두면 인용 출처가 다른 릴리스를 가리킵니다.
        await Assert.That(Errors(Good(), package: "5.0.3")).IsEquivalentTo(["ssot/sources.yaml upstream: 기록한 릴리스(5.0.2)와 CsCheck 패키지 버전(5.0.3)이 다릅니다. upstream 원본과 패키지를 같은 릴리스로 맞춥니다"]);
        await Assert.That(Errors(Good(), package: null)).IsEquivalentTo(["ssot/sources.yaml upstream: Directory.Packages.props에서 CsCheckVersion을 찾지 못했습니다"]);
    }

    [Test]
    public async Task The_downloaded_zip_must_come_from_the_recorded_commit()
    {
        const string other = "0123456789abcdef0123456789abcdef01234567";
        await Assert.That(Errors(Good(), zip: other)).IsEquivalentTo([$"ssot/sources.yaml upstream: reference/CsCheck.zip은 커밋 {other}에서 받은 것입니다(기록은 {Sha})"]);
    }

    [Test]
    public async Task Zip_comment_and_package_version_are_read_from_files()
    {
        var dir = Path.Combine(Scratch, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var zipPath = Path.Combine(dir, "CsCheck.zip");
        using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
        {
            zip.CreateEntry("CsCheck/README.md");
            zip.Comment = Sha;
        }
        var props = Path.Combine(dir, "Directory.Packages.props");
        File.WriteAllText(props, """
            <Project>
              <PropertyGroup>
                <CsCheckVersion Condition="'$(CsCheckVersion)' == ''">5.0.2</CsCheckVersion>
              </PropertyGroup>
            </Project>
            """);

        await Assert.That(SourcesCommand.ZipComment(zipPath)).IsEqualTo(Sha);
        await Assert.That(SourcesCommand.ZipComment(Path.Combine(dir, "none.zip"))).IsNull();
        await Assert.That(SourcesCommand.PackageVersion(props)).IsEqualTo("5.0.2");
        await Assert.That(SourcesCommand.PackageVersion(Path.Combine(dir, "none.props"))).IsNull();
    }

    [Test]
    public async Task Readme_and_appendix_link_the_exact_commit()
    {
        await Assert.That(RenderCommand.UpstreamLink(Good())).IsEqualTo($"[AnthonyLloyd/CsCheck@d32f571](https://github.com/AnthonyLloyd/CsCheck/tree/{Sha})");

        var d = new Diagnostics();
        var line = RenderCommand.RootUpstream(Good(), d);
        await Assert.That(d.Errors).IsEmpty();
        await Assert.That(line).IsEqualTo(
            $"- **upstream 원본**: CsCheck 5.0.2 릴리스 커밋 [AnthonyLloyd/CsCheck@d32f571](https://github.com/AnthonyLloyd/CsCheck/tree/{Sha})(2026-11-29). "
            + "`.\\scripts\\upstream.ps1 -Version 5.0.2`로 `reference/CsCheck/`에 받습니다. 읽기 전용이고 git에 올리지 않습니다.\n");

        var missing = new Diagnostics();
        await Assert.That(RenderCommand.RootUpstream(null, missing)).IsEqualTo("");
        await Assert.That(missing.Errors).IsNotEmpty();
    }
}
