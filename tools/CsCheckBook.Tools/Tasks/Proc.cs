using System.Diagnostics;
using System.Text;
using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Tasks;

/// <summary>
/// 외부 명령 실행: 실행할 명령을 먼저 출력하고(명령 투명성, PLAN 7.7), --dry-run이면 출력만 합니다.
/// 출력은 자식 프로세스가 그대로 이어 씁니다. <see cref="Forward"/>가 켜져 있으면(게이트가 출력을 모을 때) 자식 출력을 줄 단위로 Console에 넘깁니다.
/// 작업 폴더는 저장소 루트입니다.
/// </summary>
internal static class Proc
{
    /// <summary>자식 프로세스의 출력을 Console로 넘길지입니다. <see cref="OutputCapture"/>가 켜고 끕니다.</summary>
    internal static bool Forward { get; set; }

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
        var forward = Forward;
        if (forward)
        {
            start.RedirectStandardOutput = true;
            start.RedirectStandardError = true;
            start.StandardOutputEncoding = Encoding.UTF8;
            start.StandardErrorEncoding = Encoding.UTF8;
            // 출력을 넘겨받으면 dotnet CLI가 콘솔 코드 페이지(예: 949)로 쓰므로 UTF-8로 고정합니다.
            start.Environment["DOTNET_CLI_FORCE_UTF8_ENCODING"] = "true";
        }
        using var p = Process.Start(start) ?? throw new ToolException("실행하지 못했습니다: " + exe);
        if (forward)
        {
            p.OutputDataReceived += (_, e) => { if (e.Data is not null) Console.Out.WriteLine(e.Data); };
            p.ErrorDataReceived += (_, e) => { if (e.Data is not null) Console.Out.WriteLine(e.Data); };
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
        }
        p.WaitForExit();
        return p.ExitCode;
    }
}
