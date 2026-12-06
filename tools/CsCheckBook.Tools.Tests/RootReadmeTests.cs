using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Generation;

namespace CsCheckBook.Tools.Tests;

/// <summary>루트 README 생성 블록(D-021)의 회귀 테스트: 작업 트리의 다른 파일이나 클론 위치가 표를 바꾸지 않고, 깨진 입력은 예외 대신 진단이 됩니다.</summary>
public sealed class RootReadmeTests
{
    static readonly string Scratch = Path.Combine(Path.GetTempPath(), "cscheckbook-tests");

    /// <summary>테스트가 만든 임시 루트를 지웁니다. 실행할 때마다 임시 폴더에 쌓이지 않게 합니다.</summary>
    [After(Class)]
    public static void Cleanup()
    {
        if (Directory.Exists(Scratch)) Directory.Delete(Scratch, true);
    }

    static string NewRoot(string parentName)
    {
        var root = Path.Combine(Scratch, Guid.NewGuid().ToString("N"), parentName, "repo");
        Directory.CreateDirectory(root);
        File.WriteAllText(Path.Combine(root, "global.json"), """{ "sdk": { "version": "11.0.100", "rollForward": "latestFeature", "allowPrerelease": false } }""");
        File.WriteAllText(Path.Combine(root, "Directory.Packages.props"), """
            <Project>
              <PropertyGroup><V>1.2.3</V><V>5.0.2</V></PropertyGroup>
              <ItemGroup>
                <PackageVersion Include="CsCheck" Version="$(V)" />
                <PackageVersion Include="Unused" Version="9.9.9" />
                <PackageVersion Include="Stray" Version="1.0.0" />
              </ItemGroup>
            </Project>
            """);
        Write(root, "labs/A/A.csproj", """<Project><ItemGroup><PackageReference Include="CsCheck" /></ItemGroup></Project>""");
        Write(root, "labs/A/obj/Gen.csproj", """<Project><ItemGroup><PackageReference Include="Stray" /></ItemGroup></Project>""");
        Write(root, "scratch/Try.csproj", """<Project><ItemGroup><PackageReference Include="Stray" /></ItemGroup></Project>""");
        return root;
    }

    static void Write(string root, string rel, string text)
    {
        var path = Path.Combine(root, rel);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    [Test]
    [Arguments("plain")]
    [Arguments("obj")]
    [Arguments("reference")]
    public async Task Versions_come_only_from_tracked_project_roots(string parentName)
    {
        var d = new Diagnostics();
        var block = RenderCommand.RootVersions(NewRoot(parentName), d);
        await Assert.That(d.Errors).IsEmpty();
        await Assert.That(block).Contains("- **.NET SDK `11.0.100`**");
        await Assert.That(block).Contains("| CsCheck | 5.0.2 | labs |");
        await Assert.That(block).DoesNotContain("Unused");
        await Assert.That(block).DoesNotContain("Stray");
    }

    [Test]
    public async Task Broken_inputs_become_diagnostics()
    {
        var root = NewRoot("broken");
        Write(root, "tools/Bad/Bad.csproj", "<Project>");
        File.WriteAllText(Path.Combine(root, "global.json"), """{ "sdk": { } }""");
        var d = new Diagnostics();
        RenderCommand.RootVersions(root, d);
        await Assert.That(d.Errors.Count).IsEqualTo(2).Because(string.Join(" / ", d.Errors));
        await Assert.That(d.Errors.Any(e => e.StartsWith("global.json", StringComparison.Ordinal))).IsTrue();
        await Assert.That(d.Errors.Any(e => e.Contains("tools/Bad/Bad.csproj", StringComparison.Ordinal))).IsTrue();
    }

    [Test]
    public async Task Parts_table_handles_empty_parts_and_flags_bad_titles()
    {
        var d = new Diagnostics();
        var table = RenderCommand.PartsTable([("P1", "Part 1. 첫걸음", ["C01", "C04"]), ("P2", "Part 2. 빈 Part", []), ("P3", "Part III. 옛 표기", ["C05"])], d);
        await Assert.That(table).Contains("| 1 | 첫걸음 | C01~C04 |");
        await Assert.That(table).Contains("| 2 | 빈 Part | - |");
        await Assert.That(d.Errors.Count).IsEqualTo(1);
        await Assert.That(d.Errors[0]).Contains("P3 제목은 \"Part 3. \"으로 시작해야 합니다");
    }
}
