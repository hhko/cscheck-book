using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace CsCheckBook.Tools;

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

/// <summary>TRX 합계입니다. 실패에는 error, timeout, aborted를 더합니다.</summary>
internal sealed record TrxCounts(int Total, int Passed, int Failed, int Skipped, int Files)
{
    /// <summary>게이트가 이 줄을 읽어 테스트 합계를 기록합니다(Gate.cs TestSummary). 형식을 바꾸지 않습니다.</summary>
    public override string ToString() => $"total: {Total} succeeded: {Passed} failed: {Failed} skipped: {Skipped}";

    public static TrxCounts Read(string dir)
    {
        TrxCounts sum = new(0, 0, 0, 0, 0);
        if (!Directory.Exists(dir)) return sum;
        foreach (var file in Directory.EnumerateFiles(dir, "*.trx", SearchOption.AllDirectories))
        {
            var counters = XDocument.Load(file).Descendants().FirstOrDefault(e => e.Name.LocalName == "Counters");
            int N(string name) => int.TryParse(counters?.Attribute(name)?.Value, CultureInfo.InvariantCulture, out var v) ? v : 0;
            sum = new(sum.Total + N("total"), sum.Passed + N("passed"), sum.Failed + N("failed") + N("error") + N("timeout") + N("aborted"), sum.Skipped + N("notExecuted"), sum.Files + 1);
        }
        return sum;
    }
}

/// <summary>
/// 빌드, 테스트, 과제, 목록, 정리 명령입니다(D-042, scripts/*.ps1에서 옮김). 장, Part, 과제의 프로젝트와 필터는 BookLayout이 SSOT에서 계산합니다.
/// </summary>
internal static partial class RunCommands
{
    static string Config(Args a) => (a.Get("config") ?? "Release") switch
    {
        var c when c is "Release" or "Debug" => c,
        var other => throw new ToolException("--config는 Release 또는 Debug입니다: " + other),
    };

    static void Table(IReadOnlyList<string> columns, IEnumerable<IReadOnlyList<string>> rows)
    {
        Console.WriteLine("| " + string.Join(" | ", columns) + " |");
        Console.WriteLine("|" + string.Join("|", columns.Select(_ => "---")) + "|");
        foreach (var r in rows) Console.WriteLine("| " + string.Join(" | ", r) + " |");
    }

    static string Seconds(Stopwatch sw) => Math.Round(sw.Elapsed.TotalSeconds, 1).ToString(CultureInfo.InvariantCulture);

    // ───── build ─────
    public static int Build(Args a)
    {
        a.Only("chapter", "part", "capstone", "tools", "config", "dry-run");
        var s = Ssot.Load();
        var config = Config(a);
        List<string> projects = [];
        string ProjectOf(ChapterDef c) => c.IsCapstone ? BookLayout.CapstoneSolution : BookLayout.For(s, c).Project;
        if (a.Get("chapter") is { } chapter) projects.Add(ProjectOf(BookLayout.Chapter(s, chapter)));
        else if (a.Get("part") is { } part)
        {
            foreach (var p in BookLayout.PartChapters(s, part).Select(ProjectOf))
                if (!projects.Contains(p)) projects.Add(p);
        }
        else if (a.Has("capstone")) projects.Add(BookLayout.CapstoneSolution);
        else if (a.Has("tools"))
        {
            projects.Add(BookLayout.ToolsProject);
            if (File.Exists(Repo.P(BookLayout.ToolsTests))) projects.Add(BookLayout.ToolsTests);
        }
        else projects.Add(BookLayout.Solution);

        List<IReadOnlyList<string>> rows = [];
        var failed = 0;
        foreach (var p in projects)
        {
            var sw = Stopwatch.StartNew();
            var code = Proc.Run("dotnet", ["build", p, "-c", config, "-nologo"], a.Has("dry-run"));
            sw.Stop();
            if (code != 0) failed++;
            rows.Add([p, code == 0 ? "PASS" : $"FAIL({code})", Seconds(sw)]);
        }
        if (projects.Count > 1) Table(["대상", "결과", "시간(초)"], rows);
        return failed > 0 ? 1 : 0;
    }

    // ───── test ─────
    internal sealed record Target(string Name, string Project, string? Filter, bool AllowEmpty, bool Solution = false, bool Serial = false);

    /// <summary>
    /// 실행 대상을 고릅니다. 기본(전체)과 --capstone은 시간을 재는 테스트([Category("Timing")])를 나머지와 따로, 하나씩 돌립니다(D-023).
    /// 여러 장을 돌릴 때는 장마다 필터에 맞는 테스트가 없어도 실패로 보지 않습니다.
    /// </summary>
    internal static List<Target> TestTargets(Ssot s, Args a)
    {
        var kind = a.Get("kind");
        if (kind is not null && !BookLayout.LabKinds.Contains(kind, StringComparer.Ordinal))
            throw new ToolException($"--kind는 {string.Join(", ", BookLayout.LabKinds)} 중 하나입니다: {kind}");
        var slow = a.Has("slow");

        IEnumerable<Target> Of(ChapterDef c, bool many)
        {
            var r = BookLayout.For(s, c);
            if (kind is not null)
            {
                var k = r.Kinds.TryGetValue(kind, out var run) ? run : throw new ToolException($"{c.Id}에는 {kind} 종류가 없습니다");
                return [new($"{c.Id} {kind}", k.Project, k.Filter, many)];
            }
            if (slow)
            {
                var k = r.Kinds["Slow"];
                return [new($"{c.Id} Slow", k.Project, k.Filter, true)];
            }
            return r.Runs.Select(run => new Target(c.Id, run.Project, run.Filter, many || run.AllowEmpty));
        }

        List<Target> targets = [];
        if (a.Has("tools")) targets.Add(new("tools", BookLayout.ToolsTests, null, false));
        else if (a.Has("capstone"))
        {
            if (kind is not null) throw new ToolException("--capstone에는 --kind를 쓸 수 없습니다(장별 --chapter C3x를 씁니다)");
            if (slow) targets.Add(new("capstone Slow", BookLayout.CapstoneSolution, "/*/*/*/*[Category=Slow]", true, Solution: true));
            else
            {
                targets.Add(new("capstone", BookLayout.CapstoneSolution, "/*/*/*/*[Category!=Timing]", false, Solution: true));
                targets.Add(new("capstone Timing", BookLayout.CapstoneSolution, "/*/*/*/*[Category=Timing]", true, Solution: true, Serial: true));
            }
        }
        else if (a.Get("chapter") is { } chapter) targets.AddRange(Of(BookLayout.Chapter(s, chapter), false));
        else if (a.Get("part") is { } part) targets.AddRange(BookLayout.PartChapters(s, part).SelectMany(c => Of(c, true)));
        else if (slow && kind is null) targets.Add(new("all Slow", BookLayout.Solution, "/*/*/*/*[Category=Slow]", true, Solution: true));
        else if (kind is not null) targets.AddRange(s.Chapters.SelectMany(c => Of(c, true)));
        else if (a.Get("filter") is not null) targets.Add(new("all", BookLayout.Solution, null, false, Solution: true));
        else
        {
            targets.Add(new("all", BookLayout.Solution, "/*/*/*/*[Category!=Timing]", false, Solution: true));
            targets.Add(new("all Timing", BookLayout.Solution, "/*/*/*/*[Category=Timing]", true, Solution: true, Serial: true));
        }
        return a.Get("filter") is { } filter ? [.. targets.Select(t => t with { Filter = filter })] : targets;
    }

    /// <summary>대상 하나의 dotnet test 인자입니다. 같은 프로젝트를 두 번째 돌릴 때는 다시 빌드하지 않습니다.</summary>
    internal static List<string> TestArgs(Target t, string config, string resultsDir, bool noBuild, bool coverage, bool list)
    {
        List<string> args = ["test", t.Solution ? "--solution" : "--project", t.Project, "-c", config];
        if (noBuild) args.Add("--no-build");
        args.AddRange(["--report-trx", "--results-directory", resultsDir]);
        if (t.Filter is not null) args.AddRange(["--treenode-filter", t.Filter]);
        if (t.Serial) args.AddRange(["--max-parallel-test-modules", "1", "--maximum-parallel-tests", "1"]);
        if (t.AllowEmpty) args.AddRange(["--ignore-exit-code", "8"]);
        if (coverage) args.Add("--coverage");
        if (list) args.Add("--list-tests");
        return args;
    }

    public static int Test(Args a)
    {
        a.Only("chapter", "part", "kind", "slow", "capstone", "tools", "coverage", "list", "filter", "skip-build", "results-dir", "config", "dry-run");
        var s = Ssot.Load();
        var config = Config(a);
        var targets = TestTargets(s, a);
        var dir = a.Get("results-dir") is { } given ? Path.GetFullPath(given) : Repo.P("TestResults", "test-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture));
        Directory.CreateDirectory(dir);

        List<IReadOnlyList<string>> rows = [];
        HashSet<string> built = [with(StringComparer.Ordinal)];
        var failed = 0;
        for (var i = 0; i < targets.Count; i++)
        {
            var t = targets[i];
            var sub = Path.Combine(dir, $"{i + 1:00}-{NotSafe().Replace(t.Name, "_")}");
            var args = TestArgs(t, config, sub, a.Has("skip-build") || !built.Add(t.Project), a.Has("coverage"), a.Has("list"));
            var sw = Stopwatch.StartNew();
            var code = Proc.Run("dotnet", args, a.Has("dry-run"));
            sw.Stop();
            var counts = TrxCounts.Read(sub);
            var result = "PASS";
            if (code == 8)
            {
                result = "테스트 없음";
                Console.WriteLine($"필터에 맞는 테스트가 없습니다: {t.Name} {t.Filter}");
            }
            if (code != 0)
            {
                failed++;
                if (code != 8) result = $"FAIL({code})";
            }
            rows.Add([t.Name, result, $"{counts.Total}", $"{counts.Passed}", $"{counts.Failed}", $"{counts.Skipped}", Seconds(sw)]);
        }
        if (targets.Count > 1) Table(["대상", "결과", "합계", "통과", "실패", "건너뜀", "시간(초)"], rows);
        Console.WriteLine("결과 폴더: " + dir);
        Console.WriteLine(TrxCounts.Read(dir));
        return failed > 0 ? 1 : 0;
    }

    // ───── exercise ─────
    public static int Exercise(Args a)
    {
        a.Only("solution", "chapter", "list", "skip-build", "config", "dry-run");
        var s = Ssot.Load();
        if (a.Has("list"))
        {
            var c = BookLayout.Chapter(s, a.Get("chapter") ?? throw new ToolException("--list에는 --chapter가 필요합니다"));
            var exercises = BookLayout.For(s, c).Exercises;
            if (exercises.Count == 0) Console.WriteLine($"{c.Id}에 등록된 과제가 없습니다");
            else Table(["ID", "유형", "제목"], exercises.Select(e => (IReadOnlyList<string>)[e.Id, e.Type, e.Title]));
            return 0;
        }
        var id = a.Sub() is { Length: > 0 } sub ? sub.ToUpperInvariant() : throw new ToolException("과제 ID가 필요합니다(예: C14-E1)");
        var m = ExerciseId().Match(id);
        if (!m.Success) throw new ToolException("과제 ID 형식은 Cnn-Ek입니다: " + id);
        var chapter = BookLayout.Chapter(s, m.Groups[1].Value);
        if (BookLayout.For(s, chapter).Exercises.FirstOrDefault(e => e.Id == id) is not { } ex)
        {
            Console.WriteLine("없는 과제입니다: " + id);
            Console.WriteLine($"목록: dotnet tasks.cs -- exercise --chapter {chapter.Id} --list");
            return 1;
        }
        var run = a.Has("solution") ? ex.Solution : ex.Stub;
        List<string> args = ["test", "--project", run.Project, "-c", Config(a), "--treenode-filter", run.Filter!];
        if (a.Has("skip-build")) args.Add("--no-build");
        var code = Proc.Run("dotnet", args, a.Has("dry-run"));
        if (code == 8)
        {
            Console.WriteLine("아직 코드가 없는 과제입니다: " + id);
            return 1;
        }
        if (!a.Has("solution") && code != 0) Console.WriteLine("스텁이 실패했습니다. 과제를 구현하기 전에는 정상입니다.");
        return code;
    }

    // ───── list ─────
    public static int List(Args a)
    {
        a.Only("part", "chapter");
        var s = Ssot.Load();
        if (a.Get("chapter") is { } id)
        {
            var c = BookLayout.Chapter(s, id);
            Console.WriteLine($"{c.Id} {c.Title} [{c.Status}] 폴더 {c.Project}");
            var exercises = BookLayout.For(s, c).Exercises;
            if (exercises.Count > 0) Table(["ID", "유형", "제목"], exercises.Select(e => (IReadOnlyList<string>)[e.Id, e.Type, e.Title]));
            return 0;
        }
        var chapters = a.Get("part") is { } part ? BookLayout.PartChapters(s, part) : [.. s.Chapters];
        Table(["장", "Part", "상태", "제목", "폴더", "과제"], chapters.Select(c => (IReadOnlyList<string>)
            [c.Id, c.Part, c.Status, c.Title, c.Project, $"{s.Exercises.Exercises.Count(e => e.Chapter == c.Id)}"]));
        return 0;
    }

    // ───── clean ─────
    /// <summary>bin, obj, TestResults 폴더를 지웁니다. bin, obj 안에 또 있는 bin, obj는 바깥 폴더와 함께 지워지므로 따로 세지 않습니다.</summary>
    public static int Clean(Args a)
    {
        a.Only("chapter", "dry-run");
        var dry = a.Has("dry-run");
        string[] roots = a.Get("chapter") is { } chapter ? [Repo.P(BookLayout.Chapter(Ssot.Load(), chapter).Project)] : [Repo.P("labs"), Repo.P("capstone"), Repo.P("tools")];
        List<string> targets = [.. roots.Where(Directory.Exists)
            .SelectMany(r => Directory.EnumerateDirectories(r, "*", SearchOption.AllDirectories))
            .Where(d => Path.GetFileName(d) is "bin" or "obj" or "TestResults" && !Nested().IsMatch(d.Replace('\\', '/')))];
        if (a.Get("chapter") is null && Directory.Exists(Repo.P("TestResults"))) targets.Add(Repo.P("TestResults"));
        foreach (var t in targets)
        {
            Console.WriteLine((dry ? "지울 폴더: " : "삭제: ") + t);
            if (!dry && Directory.Exists(t)) Directory.Delete(t, recursive: true);
        }
        Console.WriteLine(dry ? $"--dry-run: {targets.Count}개 폴더를 지우지 않았습니다" : $"{targets.Count}개 폴더를 지웠습니다");
        return 0;
    }

    // ───── 도구 명령 묶음 ─────
    /// <summary>같은 프로세스 안에서 도구 명령 하나를 돌립니다. 무엇을 돌리는지 먼저 출력합니다.</summary>
    internal static async Task<int> StepAsync(bool dryRun, params string[] args)
    {
        Console.WriteLine("> dotnet tasks.cs -- " + string.Join(' ', args.Select(Proc.Quote)));
        Console.Out.Flush();
        return dryRun ? 0 : await Cli.RunAsync(args);
    }

    static async Task RequireAsync(bool dryRun, params string[] args)
    {
        if (await StepAsync(dryRun, args) != 0) throw new ToolException("실패: " + string.Join(' ', args));
    }

    /// <summary>api: CsCheck 공개 API 인벤토리와 커버리지. 기본은 빌드, usage, coverage입니다(scripts/api.ps1에서 옮김).</summary>
    public static async Task<int> ApiAsync(Args a)
    {
        a.Only("refresh", "version", "diff-from", "planned", "skip-build", "dry-run");
        var dry = a.Has("dry-run");
        if (a.Get("version") is { } version)
        {
            await RequireAsync(dry, "snapshot", "--version", version);
            await RequireAsync(dry, "release-notes");
            if (a.Get("diff-from") is { } from) await RequireAsync(dry, "diff", "--from", from, "--to", version);
            return 0;
        }
        if (a.Has("refresh"))
        {
            await RequireAsync(dry, "snapshot");
            await RequireAsync(dry, "release-notes");
            await RequireAsync(dry, "release-map", "suggest");
        }
        if (a.Has("planned")) return await StepAsync(dry, "coverage", "--planned", "--check");
        if (!a.Has("skip-build") && Build(new Args(dry ? ["--dry-run"] : [])) != 0) throw new ToolException("빌드 실패");
        await RequireAsync(dry, "usage");
        return await StepAsync(dry, "coverage");
    }

    /// <summary>upstream update: 새 릴리스로 reference/와 upstream 기록을 바꾸고 SSOT, 출처를 검사합니다(scripts/upstream.ps1에서 옮김, D-037).</summary>
    public static async Task<int> UpstreamUpdateAsync(Args a)
    {
        a.Only("version", "dry-run");
        var dry = a.Has("dry-run");
        var version = a.Get("version") ?? throw new ToolException("사용법: upstream update --version x");
        await RequireAsync(dry, "upstream", "fetch", "--version", version);
        var validate = await StepAsync(dry, "ssot", "validate");
        var drift = await StepAsync(dry, "sources", "drift");
        Console.WriteLine();
        Console.WriteLine("다음 단계는 사람이 합니다.");
        Console.WriteLine("  1. sources drift가 보고한 출처를 열어 줄 범위(lines)와 본문 인용을 고친 뒤 dotnet tasks.cs -- sources rehash");
        Console.WriteLine("  2. dotnet tasks.cs -- api --version <새 버전> --diff-from <이전 버전>으로 공개 API 차이를 확인");
        Console.WriteLine("  3. 결정(D-###)에 바뀐 점과 fetch가 출력한 \"- reference-sha256: ...\" 줄을 기록");
        Console.WriteLine("  4. dotnet tasks.cs -- build, dotnet tasks.cs -- test, 턴 게이트");
        return validate != 0 || drift != 0 ? 1 : 0;
    }

    /// <summary>check --full: 빌드, 테스트(Slow는 --slow일 때), 최종 판정용 검사 묶음(check --all)을 차례로 돌립니다(scripts/check.ps1에서 옮김).</summary>
    public static async Task<int> CheckFullAsync(Args a)
    {
        a.Only("full", "slow", "dry-run");
        var dry = a.Has("dry-run");
        string[] Dry(params string[] args) => dry ? [.. args, "--dry-run"] : args;
        var failed = 0;
        if (Build(new Args(Dry())) != 0) failed++;
        if (Test(new Args(Dry("--skip-build"))) != 0) failed++;
        if (a.Has("slow") && Test(new Args(Dry("--slow", "--skip-build"))) != 0) failed++;
        if (await StepAsync(dry, "check", "--all") != 0) failed++;
        return failed > 0 ? 1 : 0;
    }

    [GeneratedRegex(@"[^A-Za-z0-9-]")]
    private static partial Regex NotSafe();

    [GeneratedRegex(@"^(C\d{2})-E\d+$")]
    private static partial Regex ExerciseId();

    [GeneratedRegex(@"/(bin|obj)/.+/(bin|obj)$")]
    private static partial Regex Nested();
}
