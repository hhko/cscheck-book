using System.IO.Compression;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Gates;
using CsCheckBook.Tools.Model;
using CsCheckBook.Tools.Sources;

namespace CsCheckBook.Tools.Tests;

/// <summary>upstream 갱신(D-037)의 판정: nuspec에서 커밋 찾기, 날짜 정규화, reference/ 재구성, SSOT와 패키지 버전 고치기, 기준선 예외.</summary>
public sealed class UpstreamFetchTests
{
    const string Sha = "d32f57134bf24ad86cee1bdc13262def8de62764";
    static readonly string Scratch = Path.Combine(Path.GetTempPath(), "cscheckbook-upstream-fetch-tests");

    [After(Class)]
    public static void Cleanup()
    {
        if (Directory.Exists(Scratch)) Directory.Delete(Scratch, true);
    }

    static string NewDir()
    {
        var dir = Path.Combine(Scratch, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    [Test]
    public async Task Nuspec_gives_the_build_commit_and_repository()
    {
        const string nuspec = $"""
            <?xml version="1.0" encoding="utf-8"?>
            <package xmlns="http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd">
              <metadata>
                <id>CsCheck</id>
                <version>5.0.2</version>
                <repository type="git" url="https://github.com/AnthonyLloyd/CsCheck.git" branch="refs/heads/master" commit="{Sha}" />
              </metadata>
            </package>
            """;
        await Assert.That(UpstreamCommand.NuspecRepository(nuspec)).IsEqualTo(("https://github.com/AnthonyLloyd/CsCheck", Sha));
        await Assert.That(UpstreamCommand.NuspecRepository("""<package><metadata><repository type="git" url="https://github.com/a/b" /></metadata></package>""")).IsNull();
    }

    [Test]
    public async Task Github_names_come_from_the_repository_url()
    {
        await Assert.That(UpstreamCommand.GitHubName("https://github.com/AnthonyLloyd/CsCheck")).IsEqualTo(("AnthonyLloyd", "CsCheck"));
        await Assert.That(UpstreamCommand.GitHubName("https://github.com/AnthonyLloyd/CsCheck.git")).IsEqualTo(("AnthonyLloyd", "CsCheck"));
        await Assert.That(() => UpstreamCommand.GitHubName("https://gitlab.com/a/b")).Throws<ToolException>();
    }

    [Test]
    public async Task Commit_dates_become_utc_seconds()
    {
        await Assert.That(UpstreamCommand.CommitDate("""{ "commit": { "committer": { "date": "2026-11-29T21:51:19+09:00" } } }""")).IsEqualTo("2026-11-29T12:51:19Z");
        await Assert.That(UpstreamCommand.CommitDate("""{ "commit": { "committer": { "date": "2026-11-29T12:51:19Z" } } }""")).IsEqualTo("2026-11-29T12:51:19Z");
        await Assert.That(() => UpstreamCommand.CommitDate("""{ "message": "API rate limit exceeded" }""")).Throws<ToolException>();
    }

    [Test]
    public async Task Upstream_block_is_rewritten_and_the_rest_stays()
    {
        const string yaml = """
            # 머리 주석
            upstream:
              repo: https://github.com/AnthonyLloyd/CsCheck
              commit: 0123456789abcdef0123456789abcdef01234567
              date: "2026-11-03T00:00:00Z"
              release: "5.0.1"
            sources:
              - { id: src:a, path: A.cs, sha256: "x", description: "그대로" }

            """;
        var u = new UpstreamDef { Repo = "https://github.com/AnthonyLloyd/CsCheck", Commit = Sha, Date = "2026-11-29T12:51:19Z", Release = "5.0.2" };
        var result = UpstreamCommand.WithUpstream(yaml.ReplaceLineEndings("\r\n"), u);

        await Assert.That(result).IsEqualTo($"""
            # 머리 주석
            upstream:
              repo: https://github.com/AnthonyLloyd/CsCheck
              commit: {Sha}
              date: "2026-11-29T12:51:19Z"
              release: "5.0.2"
            sources:
              - {"{"} id: src:a, path: A.cs, sha256: "x", description: "그대로" {"}"}

            """.ReplaceLineEndings("\n"));
        await Assert.That(() => UpstreamCommand.WithUpstream("sources: []\n", u)).Throws<ToolException>();
    }

    [Test]
    public async Task Package_version_changes_only_the_cscheck_property()
    {
        const string props = """<PropertyGroup><CsCheckVersion Condition="'$(CsCheckVersion)' == ''">5.0.1</CsCheckVersion><Other>5.0.1</Other></PropertyGroup>""";
        await Assert.That(UpstreamCommand.WithPackageVersion(props, "5.0.2"))
            .IsEqualTo("""<PropertyGroup><CsCheckVersion Condition="'$(CsCheckVersion)' == ''">5.0.2</CsCheckVersion><Other>5.0.1</Other></PropertyGroup>""");
        await Assert.That(() => UpstreamCommand.WithPackageVersion("<Project />", "5.0.2")).Throws<ToolException>();
    }

    static string Zip(string dir, string top, params string[] files)
    {
        var path = Path.Combine(dir, "download.zip");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        foreach (var f in files)
        {
            using var w = new StreamWriter(zip.CreateEntry(top + "/" + f).Open());
            w.Write("new " + f);
        }
        zip.Comment = Sha;
        return path;
    }

    [Test]
    public async Task Reference_is_rebuilt_from_the_commit_zip()
    {
        var dir = NewDir();
        var reference = Path.Combine(dir, "reference");
        Directory.CreateDirectory(Path.Combine(reference, "CsCheck"));
        File.WriteAllText(Path.Combine(reference, "CsCheck", "old.txt"), "old");
        File.SetAttributes(Path.Combine(reference, "CsCheck", "old.txt"), FileAttributes.ReadOnly);
        var zip = Zip(dir, "CsCheck-" + Sha, "README.md", "CsCheck/Gen.cs");

        UpstreamCommand.ReplaceReference(zip, reference, "CsCheck-" + Sha);

        await Assert.That(File.ReadAllText(Path.Combine(reference, "CsCheck", "CsCheck", "Gen.cs"))).IsEqualTo("new CsCheck/Gen.cs");
        await Assert.That(File.Exists(Path.Combine(reference, "CsCheck", "old.txt"))).IsFalse();
        await Assert.That(SourcesCommand.ZipComment(Path.Combine(reference, "CsCheck.zip"))).IsEqualTo(Sha);
        await Assert.That(Directory.GetDirectories(reference).Select(p => Path.GetFileName(p)!)).IsEquivalentTo(["CsCheck"]);
    }

    [Test]
    public async Task A_zip_without_the_commit_folder_keeps_the_old_reference()
    {
        var dir = NewDir();
        var reference = Path.Combine(dir, "reference");
        Directory.CreateDirectory(Path.Combine(reference, "CsCheck"));
        File.WriteAllText(Path.Combine(reference, "CsCheck", "old.txt"), "old");
        var zip = Zip(dir, "Other-folder", "README.md");

        await Assert.That(() => UpstreamCommand.ReplaceReference(zip, reference, "CsCheck-" + Sha)).Throws<ToolException>();
        await Assert.That(File.ReadAllText(Path.Combine(reference, "CsCheck", "old.txt"))).IsEqualTo("old");
        await Assert.That(Directory.GetDirectories(reference).Select(p => Path.GetFileName(p)!)).IsEquivalentTo(["CsCheck"]);
    }

    [Test]
    public async Task Nuspec_commit_in_the_package_cache_must_match()
    {
        var root = NewDir();
        var pkg = Path.Combine(root, "cscheck", "5.0.2");
        Directory.CreateDirectory(pkg);
        File.WriteAllText(Path.Combine(pkg, "cscheck.nuspec"), """<package><metadata><repository type="git" url="https://github.com/AnthonyLloyd/CsCheck.git" commit="0123456789abcdef0123456789abcdef01234567" /></metadata></package>""");

        var cached = SourcesCommand.NuspecCommit(root, "5.0.2");
        await Assert.That(cached).IsEqualTo("0123456789abcdef0123456789abcdef01234567");
        await Assert.That(SourcesCommand.NuspecCommit(root, "9.9.9")).IsNull();

        var d = new Diagnostics();
        SourcesCommand.UpstreamRules(new UpstreamDef { Repo = "https://github.com/AnthonyLloyd/CsCheck", Commit = Sha, Date = "2026-11-29T12:51:19Z", Release = "5.0.2" }, "5.0.2", null, d, cached);
        await Assert.That(d.Errors).IsEquivalentTo([$"ssot/sources.yaml upstream: CsCheck 5.0.2 패키지의 nuspec은 커밋 0123456789abcdef0123456789abcdef01234567에서 빌드했습니다(기록은 {Sha}). scripts/upstream.ps1로 맞춥니다"]);
    }

    [Test]
    public async Task Changed_reference_needs_a_decision_with_its_hash()
    {
        var none = Ssot.ParseDecisions(["## D-001 다른 결정", "- gates-sha256: aaaa"]);
        var upgrade = Ssot.ParseDecisions(["## D-037 upstream 5.0.3", "- reference-sha256: `bbbb`"]);

        await Assert.That(upgrade[0].ReferenceSha256).IsEquivalentTo(["bbbb"]);
        await Assert.That(GateCommands.ReferenceVerdict("aaaa", "aaaa", none).Errors).IsEmpty();
        await Assert.That(GateCommands.ReferenceVerdict("aaaa", "bbbb", none).Errors).HasSingleItem();
        await Assert.That(GateCommands.ReferenceVerdict("aaaa", "bbbb", upgrade).Errors).IsEmpty();
        await Assert.That(GateCommands.ReferenceVerdict("aaaa", "cccc", upgrade).Errors).HasSingleItem();
        await Assert.That(GateCommands.ReferenceVerdict("aaaa", null, upgrade).Errors).HasSingleItem();
        await Assert.That(GateCommands.ReferenceVerdict(null, "bbbb", none).Warnings).HasSingleItem();
    }

    [Test]
    public async Task Reference_hash_covers_only_the_source_tree()
    {
        static string Tree(string root, string name, string body)
        {
            var dir = Path.Combine(root, name);
            Directory.CreateDirectory(Path.Combine(dir, "Tests"));
            File.WriteAllText(Path.Combine(dir, "README.md"), "readme");
            File.WriteAllText(Path.Combine(dir, "Tests", "GenTests.cs"), body);
            return dir;
        }
        var root = NewDir();
        var original = Tree(Path.Combine(root, "a"), "CsCheck-master", "test");
        var renamed = Tree(Path.Combine(root, "b"), "CsCheck", "test");
        File.WriteAllBytes(Path.Combine(root, "b", "CsCheck.zip"), [1, 2, 3]);
        var edited = Tree(Path.Combine(root, "c"), "CsCheck", "test changed");
        var moved = Tree(Path.Combine(root, "d"), "CsCheck", "test");
        File.Move(Path.Combine(moved, "Tests", "GenTests.cs"), Path.Combine(moved, "Tests", "Other.cs"));

        // 같은 커밋을 다른 이름, 다른 위치에 받아도, 옆에 다른 zip이 있어도 같은 해시입니다.
        await Assert.That(GateCommands.TreeHash(renamed)).IsEqualTo(GateCommands.TreeHash(original));
        // 파일 내용이나 경로가 바뀌면 다릅니다.
        await Assert.That(GateCommands.TreeHash(edited)).IsNotEqualTo(GateCommands.TreeHash(original));
        await Assert.That(GateCommands.TreeHash(moved)).IsNotEqualTo(GateCommands.TreeHash(original));
        await Assert.That(GateCommands.TreeHash(Path.Combine(root, "none"))).IsNull();
    }
}
