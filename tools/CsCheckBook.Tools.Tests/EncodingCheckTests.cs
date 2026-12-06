using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Policy;

namespace CsCheckBook.Tools.Tests;

/// <summary>tool encoding 전체 검사: 임시 루트에서 ps1은 BOM이 필요하고 그 밖의 텍스트는 BOM이 없어야 하며 bin, obj는 건너뜁니다.</summary>
[NotInParallel("Repo.Root")]
public sealed class EncodingCheckTests
{
    static void Write(string root, string rel, bool bom)
    {
        var path = Path.Combine(root, rel);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "// 한글", new System.Text.UTF8Encoding(bom));
    }

    [Test]
    public async Task Check_reports_each_wrong_bom_and_skips_build_output()
    {
        var dir = Directory.CreateTempSubdirectory("cscheckbook-enccheck-");
        var original = Repo.Root;
        try
        {
            var root = dir.FullName;
            Write(root, "scripts/good.ps1", bom: true);
            Write(root, "scripts/bad.ps1", bom: false);
            Write(root, "labs/X/Good.cs", bom: false);
            Write(root, "labs/X/Bad.cs", bom: true);
            Write(root, "labs/X/obj/Generated.cs", bom: true);
            Write(root, "labs/X/bin/Release/Copied.json", bom: true);
            Write(root, ".gitignore", bom: true);
            Write(root, "labs/X/notes.bin", bom: true);

            Repo.Override(root);
            var errors = EncodingCommand.Check().Errors;

            await Assert.That(errors.Count).IsEqualTo(3).Because(string.Join(" / ", errors));
            await Assert.That(errors.Any(e => e.StartsWith("scripts/bad.ps1: UTF-8 BOM이 없습니다", StringComparison.Ordinal))).IsTrue();
            await Assert.That(errors.Any(e => e.StartsWith("labs/X/Bad.cs: UTF-8 BOM이 있습니다", StringComparison.Ordinal))).IsTrue();
            await Assert.That(errors.Any(e => e.StartsWith(".gitignore: UTF-8 BOM이 있습니다", StringComparison.Ordinal))).IsTrue();
        }
        finally
        {
            Repo.Override(original);
            dir.Delete(true);
        }
    }

    /// <summary>루트의 진입점(tasks.cs), README.md, .github도 검사합니다. 셔뱅 파일은 BOM과 CRLF가 모두 실행을 깨뜨립니다(D-042).</summary>
    [Test]
    public async Task Check_covers_root_entry_readme_and_github_and_shebang_line_ends()
    {
        var dir = Directory.CreateTempSubdirectory("cscheckbook-enccheck-");
        var original = Repo.Root;
        try
        {
            var root = dir.FullName;
            const string entry = "#!/usr/bin/env -S dotnet --\nreturn 0;\n";
            File.WriteAllText(Path.Combine(root, "good.cs"), entry, new System.Text.UTF8Encoding(false));
            File.WriteAllText(Path.Combine(root, "crlf.cs"), entry.Replace("\n", "\r\n", StringComparison.Ordinal), new System.Text.UTF8Encoding(false));
            File.WriteAllText(Path.Combine(root, "bom.cs"), entry, new System.Text.UTF8Encoding(true));
            File.WriteAllText(Path.Combine(root, "plain.cs"), "class C { }\r\n", new System.Text.UTF8Encoding(false));
            Write(root, "README.md", bom: true);
            Write(root, ".github/workflows/ci.yml", bom: true);

            Repo.Override(root);
            var errors = EncodingCommand.Check().Errors;

            await Assert.That(errors.Count).IsEqualTo(5).Because(string.Join(" / ", errors));
            await Assert.That(errors.Any(e => e.StartsWith("crlf.cs: 셔뱅(#!) 파일의 줄 끝이 CRLF", StringComparison.Ordinal))).IsTrue();
            await Assert.That(errors.Any(e => e.StartsWith("bom.cs: UTF-8 BOM이 있습니다", StringComparison.Ordinal))).IsTrue();
            await Assert.That(errors.Any(e => e.StartsWith("bom.cs: 셔뱅(#!) 파일에 UTF-8 BOM", StringComparison.Ordinal))).IsTrue();
            await Assert.That(errors.Any(e => e.StartsWith("README.md: UTF-8 BOM이 있습니다", StringComparison.Ordinal))).IsTrue();
            await Assert.That(errors.Any(e => e.StartsWith(".github/workflows/ci.yml: UTF-8 BOM이 있습니다", StringComparison.Ordinal))).IsTrue();
        }
        finally
        {
            Repo.Override(original);
            dir.Delete(true);
        }
    }
}
