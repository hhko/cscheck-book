using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Gates;

internal sealed class GateRecord
{
    public string Id { get; set; } = "";
    public string Level { get; set; } = "";
    public string Target { get; set; } = "";
    public string Time { get; set; } = "";
    public string? Commit { get; set; }
    public bool Dirty { get; set; }
    public string Result { get; set; } = "";
    public List<GateStepResult> Steps { get; set; } = [];
    public TestCounts? Tests { get; set; }
    public string GatesSha256 { get; set; } = "";
    public string? ReferenceSha256 { get; set; }
    public StatusChange? Promote { get; set; }
    public List<StatusChange> Demote { get; set; } = [];
    public bool Baseline { get; set; }
}

internal sealed class GateStepResult
{
    public string Id { get; set; } = "";
    public string Result { get; set; } = "";
    public long Ms { get; set; }
    public string? Detail { get; set; }
}

internal sealed class TestCounts
{
    public int Total { get; set; }
    public int Passed { get; set; }
    public int Failed { get; set; }
    public int Skipped { get; set; }
}

internal sealed class StatusChange
{
    public string Chapter { get; set; } = "";
    public string From { get; set; } = "";
    public string To { get; set; } = "";
}

internal static class GateLog
{
    public static string PathOf => Repo.P("book", "gate-log.jsonl");

    public static List<GateRecord> Load()
    {
        if (!File.Exists(PathOf)) return [];
        return [.. File.ReadAllLines(PathOf).Where(l => l.Trim().Length > 0)
            .Select(l => System.Text.Json.JsonSerializer.Deserialize<GateRecord>(l, Json.Options) ?? throw new ToolException("gate-log 줄을 읽지 못했습니다: " + l))];
    }

    public static void Append(GateRecord record)
    {
        var line = System.Text.Json.JsonSerializer.Serialize(record, new System.Text.Json.JsonSerializerOptions(Json.Options) { WriteIndented = false });
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PathOf)!);
        File.AppendAllText(PathOf, line + "\n", new System.Text.UTF8Encoding(false));
    }

    public static GateRecord? Baseline(IEnumerable<GateRecord> log) => log.LastOrDefault(r => r.Baseline && r.Result == "PASS");

    /// <summary>게이트 기록으로 정해지는 장 상태. 기록이 없으면 null(=planned/coded는 손으로 둘 수 있음).</summary>
    public static Dictionary<string, string> StatusByGates(IEnumerable<GateRecord> log)
    {
        Dictionary<string, string> map = [with(StringComparer.Ordinal)];
        foreach (var r in log)
        {
            if (r.Result == "PASS" && r.Promote is { } p) map[p.Chapter] = p.To;
            foreach (var d in r.Demote) map[d.Chapter] = d.To;
        }
        return map;
    }

    public static string NextId(IEnumerable<GateRecord> log)
    {
        var max = log.Select(r => int.TryParse(r.Id.AsSpan(2), out var n) ? n : 0).DefaultIfEmpty(0).Max();
        return "G-" + (max + 1).ToString("0000", System.Globalization.CultureInfo.InvariantCulture);
    }
}
