namespace CsCheckBook.Tools.Core;

internal sealed class Diagnostics
{
    public List<string> Errors { get; } = [];
    public List<string> Warnings { get; } = [];
    public void Error(string where, string message) => Errors.Add(where + ": " + message);
    public void Warn(string where, string message) => Warnings.Add(where + ": " + message);

    public int Report(string title, bool quiet = false)
    {
        foreach (var e in Errors) Console.WriteLine("  ✗ " + e);
        if (!quiet) foreach (var w in Warnings) Console.WriteLine("  ! " + w);
        Console.WriteLine(Errors.Count == 0
            ? $"{title}: PASS (경고 {Warnings.Count})"
            : $"{title}: FAIL (오류 {Errors.Count}, 경고 {Warnings.Count})");
        return Errors.Count == 0 ? 0 : 1;
    }
}
