using System.Diagnostics;
using System.Text.RegularExpressions;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Policy;

namespace CsCheckBook.Tools.Tests;

/// <summary>
/// 진입점 tasks.cs(D-042) 검사: 로직 없이 도구 소스를 그대로 컴파일하는지, dotnet run이 가로채는 옵션 이름을 도구가 쓰지 않는지,
/// 루트를 진입 파일 폴더에서 찾는지 확인합니다.
/// </summary>
public sealed partial class TasksEntryTests
{
    const string Shebang = "#!/usr/bin/env -S dotnet --";

    static string RepoRoot()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
            if (File.Exists(Path.Combine(d.FullName, "tasks.cs")) && Directory.Exists(Path.Combine(d.FullName, "ssot"))) return d.FullName;
        throw new InvalidOperationException("tasks.cs가 있는 저장소 루트를 찾지 못했습니다");
    }

    static string[] Lines() => File.ReadAllText(Path.Combine(RepoRoot(), "tasks.cs")).Split('\n');

    static IEnumerable<string> Directive(string name) =>
        Lines().Where(l => l.StartsWith($"#:{name} ", StringComparison.Ordinal)).Select(l => l[(name.Length + 3)..].Trim());

    [Test]
    public async Task Entry_starts_with_the_forwarding_shebang()
    {
        await Assert.That(Lines()[0]).IsEqualTo(Shebang);
    }

    /// <summary>#:include 목록이 도구 프로젝트의 소스(Program.cs 제외)와 같아야 합니다. 와일드카드는 빌드 캐시를 끄므로 쓰지 않습니다.</summary>
    /// <summary>Linux, macOS에서 ./tasks.cs로 실행하려면 git이 실행 비트를 기록해야 합니다(git add --chmod=+x). Windows 체크아웃은 파일 권한을 보지 않으므로 git 인덱스로 확인합니다.</summary>
    [Test]
    public async Task Entry_is_recorded_as_executable_in_git()
    {
        var (code, output) = Git.Run("ls-files", "--stage", "--", "tasks.cs");
        await Assert.That(code).IsEqualTo(0);
        await Assert.That(output).StartsWith("100755 ");
    }

    [Test]
    public async Task Includes_match_the_tool_project_sources()
    {
        var root = RepoRoot();
        var tools = Path.Combine(root, "tools", "CsCheckBook.Tools");
        HashSet<string> expected = [.. Directory.EnumerateFiles(tools, "*.cs", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(root, f).Replace('\\', '/'))
            .Where(f => !f.Contains("/bin/", StringComparison.Ordinal) && !f.Contains("/obj/", StringComparison.Ordinal) && !f.EndsWith("/Program.cs", StringComparison.Ordinal))];
        HashSet<string> actual = [.. Directive("include")];
        await Assert.That(actual.Any(f => f.Contains('*', StringComparison.Ordinal))).IsFalse();
        await Assert.That(actual.Except(expected).ToList()).IsEmpty().Because("tasks.cs에만 있는 #:include");
        await Assert.That(expected.Except(actual).ToList()).IsEmpty().Because("tasks.cs에 빠진 도구 소스");
    }

    /// <summary>도구 소스는 주제 폴더에 둡니다. 프로젝트 루트에는 Program.cs만 있고, 폴더마다 README.md 표에 한 줄이 있어야 합니다.</summary>
    [Test]
    public async Task Tool_sources_live_in_topic_folders_listed_in_the_readme()
    {
        var tools = Path.Combine(RepoRoot(), "tools", "CsCheckBook.Tools");
        var rootFiles = Directory.EnumerateFiles(tools, "*.cs").Select(f => Path.GetFileName(f)).ToList();
        await Assert.That(rootFiles).IsEquivalentTo(["Program.cs"]);
        HashSet<string> folders = [.. Directory.EnumerateDirectories(tools).Select(d => Path.GetFileName(d)!).Where(n => n is not ("bin" or "obj"))];
        HashSet<string> listed = [.. ReadmeFolder().Matches(File.ReadAllText(Path.Combine(tools, "README.md"))).Select(m => m.Groups[1].Value)];
        await Assert.That(listed).IsEquivalentTo(folders);
    }

    /// <summary>네임스페이스는 폴더를 따르고(CsCheckBook.Tools.폴더), 폴더 이름은 도구의 타입 이름과 겹치지 않습니다.</summary>
    [Test]
    public async Task Namespaces_follow_folders_and_folders_do_not_shadow_types()
    {
        var tools = Path.Combine(RepoRoot(), "tools", "CsCheckBook.Tools");
        List<string> wrong = [];
        HashSet<string> types = [with(StringComparer.Ordinal)];
        foreach (var dir in Directory.EnumerateDirectories(tools).Where(d => Path.GetFileName(d) is not ("bin" or "obj")))
        {
            var folder = Path.GetFileName(dir);
            foreach (var file in Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories))
            {
                var text = File.ReadAllText(file);
                var namespaces = text.Split('\n').Where(l => l.StartsWith("namespace ", StringComparison.Ordinal)).ToList();
                if (namespaces is not [var only] || only != $"namespace CsCheckBook.Tools.{folder};") wrong.Add($"{folder}/{Path.GetFileName(file)}");
                types.UnionWith(TypeDeclaration().Matches(text).Select(m => m.Groups[1].Value));
            }
        }
        await Assert.That(wrong).IsEmpty();
        var folders = Directory.EnumerateDirectories(tools).Select(d => Path.GetFileName(d)!);
        await Assert.That(folders.Where(types.Contains)).IsEmpty();
    }

    /// <summary>
    /// 파일 이름은 그 파일이 선언한 타입 하나의 이름입니다. 그 타입만 쓰는 작은 레코드는 같은 파일에 둘 수 있습니다.
    /// 여러 곳이 함께 쓰는 DTO 묶음만 예외로 &lt;주제&gt;Models.cs에 둡니다.
    /// </summary>
    [Test]
    public async Task File_names_match_a_declared_type()
    {
        var tools = Path.Combine(RepoRoot(), "tools", "CsCheckBook.Tools");
        var wrong = Directory.EnumerateDirectories(tools).Where(d => Path.GetFileName(d) is not ("bin" or "obj"))
            .SelectMany(d => Directory.EnumerateFiles(d, "*.cs", SearchOption.AllDirectories))
            .Where(f => Path.GetFileNameWithoutExtension(f) is var name && !name.EndsWith("Models", StringComparison.Ordinal)
                && !TypeDeclaration().Matches(File.ReadAllText(f)).Any(m => m.Groups[1].Value == name))
            .Select(f => Path.GetRelativePath(tools, f).Replace('\\', '/'))
            .ToList();
        await Assert.That(wrong).IsEmpty();
    }

    [GeneratedRegex(@"^(?:internal|public)\s+(?:(?:static|sealed|partial|abstract|readonly)\s+)*(?:class|record|enum|struct|interface)\s+(?:struct\s+)?(\w+)", RegexOptions.Multiline)]
    private static partial Regex TypeDeclaration();

    [GeneratedRegex(@"^\| `([A-Za-z]+)/` \|", RegexOptions.Multiline)]
    private static partial Regex ReadmeFolder();

    [Test]
    public async Task Packages_match_the_tool_project_references()
    {
        var csproj = File.ReadAllText(Path.Combine(RepoRoot(), "tools", "CsCheckBook.Tools", "CsCheckBook.Tools.csproj"));
        HashSet<string> expected = [.. PackageReference().Matches(csproj).Select(m => m.Groups[1].Value)];
        HashSet<string> actual = [.. Directive("package")];
        await Assert.That(actual.SetEquals(expected)).IsTrue().Because($"tasks.cs {string.Join(", ", actual)} / csproj {string.Join(", ", expected)}");
    }

    /// <summary>진입점은 전달만 합니다: 다른 프로젝트 참조나 PublishAot=false 밖의 속성, 두 줄 이상의 코드가 없어야 합니다.</summary>
    [Test]
    public async Task Entry_holds_no_logic()
    {
        var lines = Lines();
        await Assert.That(Directive("project").ToList()).IsEmpty();
        await Assert.That(Directive("property").ToList()).IsEquivalentTo(["PublishAot=false"]);
        var code = lines.Skip(1).Where(l => l.Length > 0 && !l.StartsWith("#:", StringComparison.Ordinal) && !l.StartsWith("//", StringComparison.Ordinal)).ToList();
        await Assert.That(code).IsEquivalentTo(["return await CsCheckBook.Tools.Core.Cli.RunAsync(args);"]);
    }

    /// <summary>
    /// dotnet tasks.cs로 실행할 때 --를 빠뜨리면 dotnet run이 자기 옵션을 먼저 가져갑니다. -c, --no-build 같은 옵션은 아무 말 없이 사라집니다.
    /// 도구 옵션 이름이 dotnet run 옵션과 겹치지 않아야 --를 빠뜨려도 조용히 틀리지 않습니다. SDK가 새 옵션을 더하면 이 테스트가 잡습니다.
    /// </summary>
    [Test]
    public async Task Tool_options_do_not_collide_with_dotnet_run_options()
    {
        ProcessStartInfo start = new("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        foreach (var a in new[] { "run", "--help" }) start.ArgumentList.Add(a);
        start.Environment["DOTNET_CLI_UI_LANGUAGE"] = "en";
        start.Environment["DOTNET_NOLOGO"] = "1";
        using var p = Process.Start(start)!;
        var help = await p.StandardOutput.ReadToEndAsync();
        await p.StandardError.ReadToEndAsync();
        await p.WaitForExitAsync();

        // 도움말에 나오지 않지만 dotnet run이 받는 옵션(실측: --property, -p, --verbosity)도 넣습니다.
        HashSet<string> dotnetRun = [with(StringComparer.OrdinalIgnoreCase), "property", "p", "verbosity"];
        foreach (Match m in OptionLine().Matches(help))
            foreach (Match name in OptionName().Matches(m.Groups[1].Value)) dotnetRun.Add(name.Groups[1].Value);
        await Assert.That(dotnetRun.Count).IsGreaterThan(15).Because("dotnet run --help를 해석하지 못했습니다: " + help[..Math.Min(help.Length, 300)]);

        var sources = Directory.EnumerateFiles(Path.Combine(RepoRoot(), "tools", "CsCheckBook.Tools"), "*.cs").Select(File.ReadAllText);
        HashSet<string> tool = [with(StringComparer.OrdinalIgnoreCase), .. Args.Valued, .. sources.SelectMany(s => OptionUse().Matches(s).Select(m => m.Groups[1].Value))];
        await Assert.That(tool.Intersect(dotnetRun, StringComparer.OrdinalIgnoreCase).ToList()).IsEmpty();
    }

    [Test]
    public async Task Root_is_found_from_the_entry_file_folder_first()
    {
        var repo = Directory.CreateTempSubdirectory("cscheckbook-root-");
        var outside = Directory.CreateTempSubdirectory("cscheckbook-outside-");
        try
        {
            File.WriteAllText(Path.Combine(repo.FullName, "Directory.Packages.props"), "<Project />");
            Directory.CreateDirectory(Path.Combine(repo.FullName, "ssot"));
            await Assert.That(Repo.FindRoot([repo.FullName, outside.FullName])).IsEqualTo(repo.FullName);
            await Assert.That(Repo.FindRoot([null, outside.FullName, Path.Combine(repo.FullName, "ssot")])).IsEqualTo(repo.FullName);
            await Assert.That(() => Repo.FindRoot([null, outside.FullName])).Throws<ToolException>();
        }
        finally
        {
            repo.Delete(true);
            outside.Delete(true);
        }
    }

    /// <summary>tool csharp 전체 검사가 루트의 tasks.cs를 대상에 넣습니다.</summary>
    [Test]
    [NotInParallel("Repo.Root")]
    public async Task Csharp_check_covers_the_entry()
    {
        var files = CSharpLintCommand.AllFiles().Select(f => Path.GetRelativePath(Repo.Root, f).Replace('\\', '/')).ToList();
        await Assert.That(files).Contains("tasks.cs");
    }

    [Test]
    public async Task Runtime_without_dynamic_code_or_reflection_json_is_refused()
    {
        await Assert.That(Cli.RuntimeProblem(true, true)).IsNull();
        await Assert.That(Cli.RuntimeProblem(false, true)).IsNotNull();
        await Assert.That(Cli.RuntimeProblem(true, false)).IsNotNull();
    }

    [GeneratedRegex(@"<PackageReference\s+Include=""([^""]+)""")]
    private static partial Regex PackageReference();

    [GeneratedRegex(@"^\s+(-[^\s<,]+(?:,\s*-[^\s<,]+)*)", RegexOptions.Multiline)]
    private static partial Regex OptionLine();

    [GeneratedRegex(@"-{1,2}([A-Za-z?][\w-]*)")]
    private static partial Regex OptionName();

    [GeneratedRegex(@"\.(?:Has|Get)\(""([a-z][\w-]*)""\)")]
    private static partial Regex OptionUse();
}
