using System.Text.RegularExpressions;

namespace CsCheckBook.Tools.Core;

internal static partial class Repo
{
    public static string Root
    {
        get => field ??= Environment.GetEnvironmentVariable("CSCHECKBOOK_ROOT") ?? FindRoot();
        private set;
    }

    /// <summary>selftest가 임시 복사본을 저장소 루트로 쓰게 한다.</summary>
    public static void Override(string root) => Root = root;

    /// <summary>
    /// tasks.cs로 실행하면 실행 파일이 임시 캐시 폴더에 있으므로, 진입 파일의 폴더(EntryPointFileDirectoryPath)를 먼저 봅니다(D-042).
    /// 그다음 현재 폴더, 실행 파일 위치 순입니다.
    /// </summary>
    static string FindRoot() => FindRoot([AppContext.GetData("EntryPointFileDirectoryPath") as string, Environment.CurrentDirectory, AppContext.BaseDirectory]);

    internal static string FindRoot(IEnumerable<string?> starts)
    {
        foreach (var start in starts.OfType<string>())
            for (var d = new DirectoryInfo(start); d is not null; d = d.Parent)
                if (File.Exists(Path.Combine(d.FullName, "Directory.Packages.props")) && Directory.Exists(Path.Combine(d.FullName, "ssot")))
                    return d.FullName;
        throw new ToolException("저장소 루트(Directory.Packages.props와 ssot/가 있는 폴더)를 찾지 못했습니다.");
    }

    public static string P(params string[] parts) => Path.Combine([Root, .. parts]);
    public static string Rel(string full) => Path.GetRelativePath(Root, full).Replace('\\', '/');

    public static string CsCheckVersion
    {
        get
        {
            var m = CsCheckVersionPattern().Match(File.ReadAllText(P("Directory.Packages.props")));
            return m.Success ? m.Groups[1].Value.Trim() : throw new ToolException("Directory.Packages.props에서 CsCheckVersion을 찾지 못했습니다.");
        }
    }

    /// <summary>reference/ 아래 upstream 소스 폴더와 받은 zip의 이름입니다(D-038). 버전과 커밋은 ssot/sources.yaml의 upstream이 정합니다.</summary>
    public const string UpstreamFolder = "CsCheck";
    public const string UpstreamZip = "CsCheck.zip";

    /// <summary>교재 기준 TFM(Directory.Build.props). api.txt 기준선과 usage가 이 TFM을 쓴다.</summary>
    public const string PrimaryTfm = "net11.0";

    public static string ApiDir(string? version = null) => P("api", version ?? CsCheckVersion);

    [GeneratedRegex(@"<CsCheckVersion[^>]*>([^<]+)</CsCheckVersion>")]
    private static partial Regex CsCheckVersionPattern();
}
