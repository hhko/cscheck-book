using System.Text.RegularExpressions;

namespace CsCheckBook.Tools;

internal static partial class SourcesCommand
{
    public static int Run(Args a)
    {
        var s = Ssot.Load();
        return a.Sub() switch
        {
            "rehash" => Rehash(s),
            "drift" => Drift(s).Report("sources drift"),
            _ => throw new ToolException("사용법: sources rehash | sources drift"),
        };
    }

    public static string? Text(SourceDef x)
    {
        var path = Repo.P("reference", "CsCheck-master", x.Path);
        if (!File.Exists(path)) return null;
        var lines = TextFile.Normalize(File.ReadAllText(path)).Split('\n');
        if (x.Lines is null) return string.Join('\n', lines.Select(l => l.TrimEnd()));
        var m = Range().Match(x.Lines);
        if (!m.Success) return null;
        var from = int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        var to = m.Groups[2].Success ? int.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture) : from;
        if (from < 1 || to > lines.Length || from > to) return null;
        return string.Join('\n', lines.Skip(from - 1).Take(to - from + 1).Select(l => l.TrimEnd()));
    }

    public static string? Hash(SourceDef x) => Text(x) is { } t ? Hashing.Sha256(t)[..16] : null;

    static int Rehash(Ssot s)
    {
        var path = Repo.P("ssot", "sources.yaml");
        var text = File.ReadAllText(path);
        var changed = 0;
        foreach (var x in s.Sources.Sources)
        {
            var h = Hash(x);
            if (h is null) { Console.WriteLine("  ✗ " + x.Id + ": 파일 또는 줄 범위가 없습니다"); continue; }
            if (h == x.Sha256) continue;
            var pattern = new Regex("(id:\\s*" + Regex.Escape(x.Id) + "\\s*,[^\\n]*?sha256:\\s*)(\"[^\"]*\"|[^,}\\s]*)");
            if (!pattern.IsMatch(text)) { Console.WriteLine("  ✗ " + x.Id + ": 한 줄 항목에 sha256 필드가 없습니다"); continue; }
            text = pattern.Replace(text, m => m.Groups[1].Value + "\"" + h + "\"", 1);
            changed++;
        }
        TextFile.Write(path, text);
        Console.WriteLine($"sources rehash: {changed}개 갱신");
        return 0;
    }

    public static Diagnostics Drift(Ssot s)
    {
        var d = new Diagnostics();
        foreach (var x in s.Sources.Sources)
        {
            var h = Hash(x);
            if (h is null) { d.Error(x.Id, "파일 또는 줄 범위가 없습니다: " + x.Path + ":" + x.Lines); continue; }
            if (h == x.Sha256) continue;
            var hint = "";
            if (x.Symbol is not null)
            {
                var lines = File.ReadAllLines(Repo.P("reference", "CsCheck-master", x.Path));
                var at = Array.FindIndex(lines, l => l.Contains(x.Symbol, StringComparison.Ordinal));
                if (at >= 0) hint = $" (심벌 {x.Symbol}은 지금 {at + 1}행)";
            }
            d.Error(x.Id, "내용이 바뀌었습니다" + hint);
        }
        return d;
    }

    [GeneratedRegex(@"^(\d+)(?:-(\d+))?$")]
    private static partial Regex Range();
}
