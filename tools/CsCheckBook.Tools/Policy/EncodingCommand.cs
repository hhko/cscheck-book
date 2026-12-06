using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Policy;

/// <summary>
/// 인코딩 정책 검사(D-018): *.ps1은 UTF-8 BOM이 있어야 하고, 그 밖의 텍스트 파일은 BOM이 없어야 한다.
/// Git은 BOM을 바꾸지 않으므로 편집기, 에이전트가 BOM을 지우거나 붙이는 실수를 이 검사가 잡는다.
/// #!로 시작하는 파일(파일 기반 앱 tasks.cs, D-042)은 BOM이 있거나 줄 끝이 CRLF면 셔뱅 실행이 깨지므로 둘 다 막는다.
/// </summary>
internal static partial class EncodingCommand
{
    static readonly string[] BomRequired = [".ps1"];

    static readonly HashSet<string> BomForbidden =
    [
        with(StringComparer.OrdinalIgnoreCase),
        ".cs", ".csproj", ".props", ".targets", ".slnx", ".md", ".yaml", ".yml", ".json", ".jsonl", ".template", ".txt", ".xml",
    ];

    static readonly string[] Roots = ["ssot", "book", "labs", "capstone", "scripts", "tools", "api", ".github"];

    static readonly string[] RootFiles = ["CLAUDE.md", "README.md", "global.json", "Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props", "CsCheckBook.slnx", ".editorconfig", ".gitattributes", ".gitignore"];

    public static int Run(Args a) => Check().Report("encoding", a.Has("quiet"));

    public static Diagnostics Check()
    {
        var d = new Diagnostics();
        IEnumerable<string> files = [.. RootFiles.Select(f => Repo.P(f)).Where(File.Exists),
            .. Directory.EnumerateFiles(Repo.Root, "*.cs", SearchOption.TopDirectoryOnly),
            .. Roots.Select(r => Repo.P(r)).Where(Directory.Exists).SelectMany(dir => Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))];
        foreach (var full in files)
        {
            var rel = Repo.Rel(full);
            if (Excluded().IsMatch(rel)) continue;
            var ext = Path.GetExtension(full);
            var name = Path.GetFileName(full);
            var required = BomRequired.Contains(ext, StringComparer.OrdinalIgnoreCase);
            var forbidden = BomForbidden.Contains(ext) || name.StartsWith('.');
            if (!required && !forbidden) continue;
            var hasBom = HasBom(full);
            if (required && !hasBom) d.Error(rel, "UTF-8 BOM이 없습니다(PowerShell 5.1에서 한글이 깨집니다). BOM을 붙여 저장하세요");
            if (forbidden && hasBom) d.Error(rel, "UTF-8 BOM이 있습니다(.editorconfig charset = utf-8). BOM 없이 저장하세요");
            if (ext.Equals(".cs", StringComparison.OrdinalIgnoreCase) && ShebangProblem(full) is { } problem) d.Error(rel, problem);
        }
        return d;
    }

    /// <summary>셔뱅 파일 검사: BOM이 앞에 있으면 커널이 #!를 못 읽고, CRLF면 env가 "dotnet\r"을 찾습니다.</summary>
    internal static string? ShebangProblem(string path)
    {
        var bytes = File.ReadAllBytes(path);
        var start = bytes is [0xEF, 0xBB, 0xBF, ..] ? 3 : 0;
        if (bytes.Length < start + 2 || bytes[start] != (byte)'#' || bytes[start + 1] != (byte)'!') return null;
        if (start == 3) return "셔뱅(#!) 파일에 UTF-8 BOM이 있습니다. Linux, macOS에서 ./파일로 실행되지 않습니다";
        return bytes.AsSpan().IndexOf("\r\n"u8) >= 0 ? "셔뱅(#!) 파일의 줄 끝이 CRLF입니다. LF로 저장하세요(Linux, macOS에서 env가 dotnet\\r을 찾습니다)" : null;
    }

    internal static bool HasBom(string path)
    {
        Span<byte> head = stackalloc byte[3];
        using var stream = File.OpenRead(path);
        return stream.Read(head) == 3 && head is [0xEF, 0xBB, 0xBF];
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"(^|/)(bin|obj|TestResults|artifacts)/")]
    private static partial System.Text.RegularExpressions.Regex Excluded();
}
