using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Policy;

/// <summary>
/// 스크립트 정책(D-042, D-045): 저장소 작업은 C# 도구와 진입점 tasks.cs로 합니다. 셸 스크립트(.ps1, .psm1, .psd1, .sh, .bash, .zsh, .cmd, .bat)는 두지 않습니다.
/// 옮기는 동안 남아 있는 스크립트는 <see cref="Retiring"/> 목록에만 있을 수 있고, 지운 파일은 목록에서도 빼야 합니다. 목록은 C6에서 비웁니다.
/// reference/(upstream 원본)와 bin, obj, TestResults, .git은 보지 않습니다.
/// </summary>
internal static class ScriptsCommand
{
    static readonly string[] Extensions = [".ps1", ".psm1", ".psd1", ".sh", ".bash", ".zsh", ".cmd", ".bat"];
    static readonly string[] SkippedDirs = [".git", "bin", "obj", "TestResults", "node_modules"];

    /// <summary>C# 이전(D-042)이 끝나면 지울 스크립트입니다. 새 스크립트를 여기에 더하지 않습니다.</summary>
    internal static readonly string[] Retiring =
    [
        "capstone/OrderFlow/mutation/sweep.ps1",
        "labs/C29-ai-and-test-gaps/Gaps/sweep.ps1",
        "scripts/_common.ps1",
        "scripts/api.ps1",
        "scripts/build.ps1",
        "scripts/check.ps1",
        "scripts/clean.ps1",
        "scripts/exercise.ps1",
        "scripts/list.ps1",
        "scripts/syntax.ps1",
        "scripts/test.ps1",
        "scripts/tool.ps1",
        "scripts/upstream.ps1",
    ];

    public static int Run(Args a) => Check().Report("scripts", a.Has("quiet"));

    public static Diagnostics Check() => Evaluate(Files(), Retiring);

    /// <summary>판정입니다. 목록 밖의 스크립트와, 목록에 있지만 이미 없는 파일을 오류로 냅니다. 파일과 떼어 테스트합니다.</summary>
    internal static Diagnostics Evaluate(IEnumerable<string> files, IReadOnlyCollection<string> retiring)
    {
        var d = new Diagnostics();
        HashSet<string> found = [with(StringComparer.Ordinal)];
        foreach (var f in files.Order(StringComparer.Ordinal))
        {
            found.Add(f);
            if (!retiring.Contains(f))
                d.Error(f, "셸 스크립트를 두지 않습니다. 저장소 작업은 tools/CsCheckBook.Tools의 명령으로 만들고 dotnet tasks.cs -- <명령>으로 부릅니다(D-042)");
        }
        foreach (var f in retiring.Where(f => !found.Contains(f)))
            d.Error("tools/CsCheckBook.Tools/Policy/ScriptsCommand.cs", $"{f}는 이미 없습니다. Retiring 목록에서 빼세요");
        return d;
    }

    /// <summary>저장소의 셸 스크립트(저장소 기준 상대 경로)입니다.</summary>
    internal static IEnumerable<string> Files()
    {
        Stack<string> dirs = [];
        dirs.Push(Repo.Root);
        while (dirs.Count > 0)
        {
            var dir = dirs.Pop();
            foreach (var sub in Directory.EnumerateDirectories(dir))
            {
                var name = Path.GetFileName(sub);
                if (SkippedDirs.Contains(name, StringComparer.Ordinal)) continue;
                if (dir == Repo.Root && name == "reference") continue;
                dirs.Push(sub);
            }
            foreach (var f in Directory.EnumerateFiles(dir))
                if (Extensions.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase)) yield return Repo.Rel(f);
        }
    }
}
