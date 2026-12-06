using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Tests;

/// <summary>인자 해석 골든 테스트: ssot/gates.yaml이 쓰는 "--키 값" 형식이 값을 잃지 않는지 확인합니다(D-019).</summary>
public sealed class ArgsTests
{
    [Test]
    public async Task Contract_reads_trx_folder()
    {
        var a = new Args(["C00", "--trx", "TestResults/x"]);
        await Assert.That(a.Sub()).IsEqualTo("C00");
        await Assert.That(a.Get("trx")).IsEqualTo("TestResults/x");
    }

    [Test]
    public async Task Status_reads_min_level()
    {
        var a = new Args(["--min", "verified"]);
        await Assert.That(a.Get("min")).IsEqualTo("verified");
        await Assert.That(a.Positional.Count).IsEqualTo(0);
    }

    /// <summary>gates.json의 도구 단계마다 "--키 값" 쌍이 값을 잃지 않는지 봅니다. 게이트 정의가 바뀌면 이 테스트도 함께 따라갑니다.</summary>
    [Test]
    public async Task Every_gate_step_keeps_its_option_values()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "scripts", "gates.json"))) dir = dir.Parent;
        await Assert.That(dir).IsNotNull();
        using var json = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(dir!.FullName, "scripts", "gates.json")));
        List<string> lost = [];
        var pairs = 0;
        foreach (var level in json.RootElement.GetProperty("levels").EnumerateObject())
            foreach (var step in level.Value.GetProperty("steps").EnumerateArray().Where(s => s.GetProperty("run").GetString() == "tool"))
            {
                string[] args = [.. step.GetProperty("args").EnumerateArray().Select(x => x.GetString()!)];
                var parsed = new Args(args);
                for (var i = 0; i + 1 < args.Length; i++)
                    if (args[i].StartsWith("--", StringComparison.Ordinal) && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
                    {
                        pairs++;
                        if (parsed.Get(args[i][2..]) != args[i + 1]) lost.Add($"{level.Name}/{step.GetProperty("id").GetString()}: {args[i]} {args[i + 1]}");
                    }
            }
        await Assert.That(pairs).IsGreaterThan(5);
        await Assert.That(lost).IsEmpty();
    }

    [Test]
    [Arguments("--chapter", "C14")]
    [Arguments("--level", "turn")]
    [Arguments("--results", "TestResults/r")]
    [Arguments("--promote", "verified")]
    [Arguments("--part", "P4")]
    public async Task Valued_options_take_the_next_argument(string key, string value)
    {
        var a = new Args([key, value, "rest"]);
        await Assert.That(a.Get(key[2..])).IsEqualTo(value);
        await Assert.That(a.Positional).IsEquivalentTo(["rest"]);
    }

    [Test]
    public async Task Flags_and_equals_form_still_work()
    {
        var a = new Args(["--quiet", "--trx=out"]);
        await Assert.That(a.Has("quiet")).IsTrue();
        await Assert.That(a.Get("quiet")).IsNull();
        await Assert.That(a.Get("trx")).IsEqualTo("out");
    }
}
