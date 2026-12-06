namespace CsCheckBook.Tools.Core;

internal static class Git
{
    public static (int Code, string Output) Run(params string[] args)
    {
        var psi = new System.Diagnostics.ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true, WorkingDirectory = Repo.Root };
        foreach (var a in args) psi.ArgumentList.Add(a);
        using var p = System.Diagnostics.Process.Start(psi)!;
        var output = p.StandardOutput.ReadToEnd();
        p.StandardError.ReadToEnd();
        p.WaitForExit();
        return (p.ExitCode, output);
    }

    public static string? Head()
    {
        var (code, output) = Run("rev-parse", "--short=10", "HEAD");
        return code == 0 ? output.Trim() : null;
    }

    public static bool Dirty()
    {
        var (code, output) = Run("status", "--porcelain");
        return code == 0 && output.Trim().Length > 0;
    }

    /// <summary>HEAD 대비 바뀐 파일(스테이지, 작업 트리, 추적 안 된 파일). git이 없으면 null.</summary>
    public static List<string>? ChangedFiles()
    {
        var (code, output) = Run("status", "--porcelain", "-uall");
        if (code != 0) return null;
        return [.. output.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Length > 3 ? l[3..].Trim().Trim('"') : "")
            .Select(l => l.Contains(" -> ", StringComparison.Ordinal) ? l[(l.IndexOf(" -> ", StringComparison.Ordinal) + 4)..] : l)
            .Where(l => l.Length > 0)];
    }

    /// <summary>
    /// 커밋이 HEAD의 히스토리에 있는지 봅니다. 객체만 남은 커밋(고쳐 쓴 히스토리의 옛 해시)은 원격 클론에 없으므로 거절합니다.
    /// 얕은 클론에서는 옛 커밋을 모르므로 CI는 전체 히스토리를 받아야 합니다(fetch-depth: 0).
    /// </summary>
    public static bool InHistory(string hash) => Run("merge-base", "--is-ancestor", hash, "HEAD").Code == 0;
}
