using System.Diagnostics;
using System.Globalization;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Model;
using CsCheckBook.Tools.Tasks;

namespace CsCheckBook.Tools.Gates;

/// <summary>
/// gate --turn | --chapter Cnn [--promote verified|written] | --part Pn | --stage n [--dry-run]:
/// ssot/gates.yaml의 단계를 차례로 실행하고 gate record로 판정, 기록, 승격합니다(scripts/gate.ps1에서 옮김, D-045).
/// 단계는 모두 도구 명령이고 같은 프로세스에서 돕니다. 하나가 실패해도 나머지를 실행한 뒤 판정합니다.
/// </summary>
internal static class GateRunCommand
{
    /// <summary>실행할 단계 하나: 기록에 남을 ID와, 자리표시자를 채운 도구 인자입니다.</summary>
    internal sealed record PlannedStep(string Id, IReadOnlyList<string> Args);

    /// <summary>단계 출력 가운데 기록에 남기는 마지막 줄 수입니다(테스트 합계 줄은 따로 붙입니다).</summary>
    const int DetailLines = 25;

    public static async Task<int> RunAsync(Args a)
    {
        a.Only("turn", "chapter", "promote", "part", "stage", "dry-run");
        var s = Ssot.Load();
        var (level, key, target) = Target(s, a);
        var promote = a.Get("promote");
        if (promote is not null && level != "chapter") throw new ToolException("--promote는 --chapter와 함께 씁니다");
        if (promote is not (null or "verified" or "written")) throw new ToolException($"--promote는 verified 또는 written입니다: {promote}");
        var dry = a.Has("dry-run");
        var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        var results = Repo.P("TestResults", $"gate-{key}-{target}-{stamp}");
        Directory.CreateDirectory(results);
        var steps = Plan(s.Gates, key, target, promote, results, part => [.. BookLayout.PartChapters(s, part).Select(c => c.Id)]);

        List<GateStepResult> records = [];
        foreach (var step in steps)
        {
            Console.WriteLine();
            Console.WriteLine($"── [{step.Id}] {string.Join(' ', step.Args)}");
            Console.WriteLine("> dotnet tasks.cs -- " + string.Join(' ', step.Args.Select(Proc.Quote)));
            var sw = Stopwatch.StartNew();
            var code = 0;
            IReadOnlyList<string> lines = [];
            if (!dry)
            {
                using var capture = new OutputCapture();
                try { code = await Cli.RunAsync([.. step.Args]); }
                catch (Exception e) when (e is not OutOfMemoryException)
                {
                    Console.WriteLine("오류: " + e.Message);
                    code = 1;
                }
                lines = capture.Lines;
            }
            sw.Stop();
            records.Add(new GateStepResult { Id = step.Id, Result = code == 0 ? "PASS" : "FAIL", Ms = sw.ElapsedMilliseconds, Detail = Detail(lines) });
        }

        Console.WriteLine();
        Console.WriteLine("| 단계 | 결과 | 시간(초) |\n|---|---|---|");
        foreach (var r in records) Console.WriteLine($"| {r.Id} | {r.Result} | {(r.Ms / 1000.0).ToString("0.0", CultureInfo.InvariantCulture)} |");
        if (dry)
        {
            Console.WriteLine("(--dry-run: 기록하지 않습니다)");
            return 0;
        }
        var json = Path.Combine(results, "steps.json");
        TextFile.Write(json, Json.Serialize(records));
        Console.WriteLine("> dotnet tasks.cs -- " + string.Join(' ', ["gate", "record", "--level", level, "--target", Proc.Quote(target), "--results", Proc.Quote(Repo.Rel(json)), .. promote is null ? Array.Empty<string>() : ["--promote", promote]]));
        return GateCommands.Record(level, target, promote, records);
    }

    /// <summary>옵션에서 수준(기록용), gates.yaml 수준 ID, 대상을 정합니다.</summary>
    static (string Level, string Key, string Target) Target(Ssot s, Args a)
    {
        var chosen = new[] { a.Has("turn"), a.Get("chapter") is not null, a.Get("part") is not null, a.Get("stage") is not null }.Count(x => x);
        if (chosen != 1) throw new ToolException("--turn, --chapter Cnn, --part Pn, --stage n 가운데 하나만 씁니다");
        if (a.Has("turn")) return ("turn", "turn", "");
        if (a.Get("chapter") is { } chapter) return ("chapter", "chapter", BookLayout.Chapter(s, chapter).Id);
        if (a.Get("part") is { } part)
        {
            var id = part.ToUpperInvariant();
            _ = BookLayout.PartChapters(s, id);
            return ("part", "part", id);
        }
        var stage = a.Get("stage")!;
        if (stage is not ("1" or "2" or "3" or "4")) throw new ToolException($"--stage는 1~4입니다: {stage}");
        return ("stage", "stage-" + stage, stage);
    }

    /// <summary>
    /// 수준의 단계를 includes부터 펼칩니다. gates.json 생성과 게이트 실행이 같은 순서를 씁니다.
    /// </summary>
    internal static List<GateStep> Expand(GatesFile gates, string levelId)
    {
        var levels = gates.Levels.ToDictionary(l => l.Id, StringComparer.Ordinal);
        if (!levels.TryGetValue(levelId, out var level)) throw new ToolException("gates.yaml에 수준이 없습니다: " + levelId);
        return Expand(level, levels, []);
    }

    static List<GateStep> Expand(GateLevel level, Dictionary<string, GateLevel> levels, HashSet<string> seen)
    {
        if (!seen.Add(level.Id)) throw new ToolException("gates.yaml includes 순환: " + level.Id);
        List<GateStep> steps = [];
        foreach (var inc in level.Includes) if (levels.TryGetValue(inc, out var il)) steps.AddRange(Expand(il, levels, seen));
        steps.AddRange(level.Steps);
        return steps;
    }

    /// <summary>
    /// 실행 계획입니다. when(promote=값)이 맞지 않는 단계는 빼고, for_each: each-chapter 단계는 대상 Part의 장마다 펼치며,
    /// 자리표시자 {target}, {chapter}, {results}, {promote}를 채웁니다. 장마다 펼친 단계의 결과 폴더는 results/장 ID입니다. 파일과 떼어 테스트합니다.
    /// </summary>
    internal static List<PlannedStep> Plan(GatesFile gates, string key, string target, string? promote, string results, Func<string, IReadOnlyList<string>> partChapters)
    {
        List<PlannedStep> plan = [];
        foreach (var st in Expand(gates, key))
        {
            if (st.Run != "tool") throw new ToolException($"gates.yaml {key}.{st.Id}: run은 tool만 씁니다(D-045)");
            if (st.When is { Length: > 0 } when)
            {
                var cond = when.Split('=', 2);
                if (cond[0] == "promote" && promote != cond[1]) continue;
            }
            if (st.ForEach == "each-chapter")
                foreach (var chapter in partChapters(target))
                    plan.Add(new($"{st.Id}:{chapter}", Fill(st.Args, target, chapter, Path.Combine(results, chapter), promote)));
            else
                plan.Add(new(st.Id, Fill(st.Args, target, "", results, promote)));
        }
        return plan;
    }

    static List<string> Fill(IEnumerable<string> args, string target, string chapter, string results, string? promote) =>
        [.. args.Select(x => x.Replace("{target}", target, StringComparison.Ordinal).Replace("{chapter}", chapter, StringComparison.Ordinal)
            .Replace("{results}", results, StringComparison.Ordinal).Replace("{promote}", promote ?? "", StringComparison.Ordinal))];

    /// <summary>기록에 남길 출력: 마지막 줄들과, 그 앞에 있더라도 마지막 테스트 합계 줄(gate record가 테스트 수를 읽음)입니다.</summary>
    internal static string Detail(IReadOnlyList<string> lines)
    {
        List<string> detail = [.. lines.Skip(Math.Max(0, lines.Count - DetailLines))];
        if (lines.LastOrDefault(l => l.StartsWith("total: ", StringComparison.Ordinal) && l.Contains(" succeeded:", StringComparison.Ordinal)) is { } summary)
            detail.Add(summary);
        return string.Join('\n', detail);
    }
}
