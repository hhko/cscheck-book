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
}
