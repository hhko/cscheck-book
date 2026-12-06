using System.Diagnostics;
using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Tasks;

/// <summary>
/// 외부 명령 실행: 실행할 명령을 먼저 출력하고(명령 투명성, PLAN 7.7), --dry-run이면 출력만 합니다.
/// 출력은 자식 프로세스가 그대로 이어 씁니다. 작업 폴더는 저장소 루트입니다.
/// </summary>
internal static class Proc
{
    /// <summary>공백이나 셸 특수문자(* ? [ ] 등)가 든 인자는 큰따옴표로 감쌉니다. 큰따옴표는 PowerShell, bash, cmd 모두에서 글롭을 막습니다.</summary>
    public static string Quote(string arg) =>
        arg.Length == 0 ? "\"\"" : arg.Any(ch => char.IsWhiteSpace(ch) || "*?[]&|;<>()!'`".Contains(ch)) ? "\"" + arg + "\"" : arg;

    public static string Format(string exe, IEnumerable<string> args) => string.Join(' ', [exe, .. args.Select(Quote)]);

    public static int Run(string exe, IReadOnlyList<string> args, bool dryRun)
    {
        Console.WriteLine("> " + Format(exe, args));
        Console.Out.Flush();
        if (dryRun) return 0;
        ProcessStartInfo start = new(exe) { WorkingDirectory = Repo.Root, UseShellExecute = false };
        foreach (var a in args) start.ArgumentList.Add(a);
        using var p = Process.Start(start) ?? throw new ToolException("실행하지 못했습니다: " + exe);
        p.WaitForExit();
        return p.ExitCode;
    }
}
