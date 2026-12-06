using System.Text.RegularExpressions;
using CsCheckBook.Tools.Api;
using CsCheckBook.Tools.Content;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Generation;
using CsCheckBook.Tools.Model;
using CsCheckBook.Tools.Policy;

namespace CsCheckBook.Tools.Gates;

/// <summary>
/// 게이트 자기 검증: 저장소의 임시 복사본에 일부러 실수를 넣고 해당 검사가 잡는지 확인한다.
/// 실제 저장소는 건드리지 않는다.
/// </summary>
internal static class SelfTestCommand
{
    sealed record Scenario(string Name, string Check, Action<string> Inject);

    public static int Run(Args a)
    {
        var original = Repo.Root;
        var temp = Path.Combine(Path.GetTempPath(), "cscheckbook-selftest-" + Guid.NewGuid().ToString("N")[..8]);
        Console.WriteLine("selftest: 임시 복사본 " + temp);
        Copy(original, temp);
        List<(string Name, string Check, string Expected, string Actual, bool Ok)> rows = [];
        try
        {
            Repo.Override(temp);
            Prepare(temp);
            var clean = RunAll();
            foreach (var (check, d) in clean)
                rows.Add(("정상 상태", check, "PASS", d.Errors.Count == 0 ? "PASS" : "FAIL: " + d.Errors[0], d.Errors.Count == 0));
            foreach (var sc in Scenarios())
            {
                var backup = Snapshot(temp);
                sc.Inject(temp);
                var d = RunOne(sc.Check);
                rows.Add((sc.Name, sc.Check, "FAIL", d.Errors.Count > 0 ? "FAIL: " + d.Errors[0] : "PASS", d.Errors.Count > 0));
                Restore(temp, backup);
            }
        }
        finally
        {
            Repo.Override(original);
            try { Directory.Delete(temp, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
        Console.WriteLine("| 시나리오 | 검사 | 기대 | 실제 | 판정 |\n|---|---|---|---|---|");
        foreach (var r in rows) Console.WriteLine($"| {r.Name} | {r.Check} | {r.Expected} | {Trim(r.Actual)} | {(r.Ok ? "OK" : "✗")} |");
        var bad = rows.Count(r => !r.Ok);
        Console.WriteLine(bad == 0 ? $"selftest: PASS ({rows.Count}건)" : $"selftest: FAIL ({bad}건 기대와 다름)");
        return bad == 0 ? 0 : 1;
    }

    static string Trim(string s) => (s.Length > 110 ? s[..110] + "…" : s).Replace("|", "\\|", StringComparison.Ordinal);

    static readonly string[] Checks = ["ssot validate", "render --verify", "scaffold --verify", "terms", "ledger", "reference", "gates hash", "progress", "encoding", "usage --verify", "scripts"];

    static List<(string, Diagnostics)> RunAll() => [.. Checks.Select(c => (c, RunOne(c)))];

    static Diagnostics RunOne(string check)
    {
        var s = Ssot.Load();
        return check switch
        {
            "ssot validate" => ValidateCommand.Validate(s),
            "render --verify" => CheckCommand.RenderVerify(s),
            "scaffold --verify" => ScaffoldCommand.Verify(s),
            "terms" => TermsCommand.Lint(s, null, null, false),
            "ledger" => GateCommands.LedgerCheck(s),
            "reference" => GateCommands.ReferenceCheck(),
            "gates hash" => GateCommands.GatesHashCheck(s),
            "progress" => GateCommands.ProgressCheck(false),
            "encoding" => EncodingCommand.Check(),
            "usage --verify" => UsageCommand.Verify(s),
            "scripts" => ScriptsCommand.Check(),
            _ => throw new ToolException("알 수 없는 검사: " + check),
        };
    }

    /// <summary>
    /// 임시 복사본에 기준선을 만든다: C00을 verified로 올린 PASS 게이트와 1단계 기준선, 테스트 원장.
    /// 실제 저장소가 어느 단계에 있든 같은 출발점에서 시작하도록, gate-log를 비우고 C00 밖의 장은 planned로 되돌린다.
    /// </summary>
    static void Prepare(string root)
    {
        var log = Path.Combine(root, "book", "gate-log.jsonl");
        if (File.Exists(log)) File.Delete(log);
        foreach (var ch in Ssot.Load().Curriculum.Chapters.Where(c => c.Id != "C00" && c.Status != "planned"))
            GateCommands.SetStatus(ch.Id, "planned");
        GateLog.Append(new GateRecord { Id = "G-9001", Level = "stage", Target = "1", Result = "PASS", Baseline = true, Time = "selftest", GatesSha256 = GateCommands.GatesHash(), ReferenceSha256 = GateCommands.ReferenceHash(), Steps = [new GateStepResult { Id = "selftest", Result = "PASS" }] });
        var c00 = Ssot.Load().Chapter("C00")!;
        GateLog.Append(new GateRecord { Id = "G-9002", Level = "chapter", Target = "C00", Result = "PASS", Time = "selftest", GatesSha256 = GateCommands.GatesHash(), Promote = new StatusChange { Chapter = "C00", From = c00.Status, To = "verified" }, Steps = [new GateStepResult { Id = "selftest", Result = "PASS" }] });
        GateCommands.SetStatus("C00", "verified");
        var tests = Inventory.Tests(Inventory.Parse());
        TextFile.Write(GateCommands.LedgerPath, Json.Serialize(new LedgerFile { Gate = "G-9002", Tests = tests }));
        var progress = Path.Combine(root, "book", "PROGRESS.md");
        File.WriteAllText(progress, Regex.Replace(File.ReadAllText(progress), @"^(\s*-\s*\[)x(\])", "${1} ${2}", RegexOptions.Multiline));
        var (outputs, _) = RenderCommand.Build(Ssot.Load());
        foreach (var (path, content) in outputs) TextFile.Write(Repo.P(path), content);
    }

    static IEnumerable<Scenario> Scenarios()
    {
        yield return new("생성 블록 직접 수정", "render --verify", root => File.AppendAllText(Path.Combine(root, "book", "TOC.md"), "\n손으로 고친 줄\n"));
        yield return new("공통 헬퍼 복사본 수정", "scaffold --verify", root => File.AppendAllText(Path.Combine(root, "labs", "C00-setup", "Common", "Out.cs"), "\n// 손으로 고침\n"));
        yield return new("미등록 용어 사용", "terms", root => File.AppendAllText(Directory.GetFiles(Path.Combine(root, "book", "chapters"), "C01-*.md")[0], "\n본문에 [[t:no-such-term]] 참조\n"));
        yield return new("금지 표기 사용", "terms", root =>
        {
            var forbidden = Ssot.Load().Glossary.Terms.SelectMany(t => t.Forbidden).First();
            File.AppendAllText(Directory.GetFiles(Path.Combine(root, "book", "chapters"), "C01-*.md")[0], "\n" + forbidden + "\n");
        });
        yield return new("승격된 장의 테스트 삭제", "ledger", root =>
        {
            var file = Path.Combine(root, "labs", "C00-setup", "Examples", "FirstSampleExamples.cs");
            File.WriteAllText(file, Regex.Replace(File.ReadAllText(file), @"\[Test, Property\(""Objective"", ""C00-O2""\)\]\s*public void WriteLine_goes_to_the_test_output\(\)\s*\{[^}]*\}", ""));
        });
        yield return new("결정 없는 Skip 추가", "ledger", root =>
        {
            var file = Path.Combine(root, "labs", "C00-setup", "Examples", "FirstSampleExamples.cs");
            File.WriteAllText(file, File.ReadAllText(file).Replace("[Test, Property(\"Objective\", \"C00-O2\")]", "[Test, Skip(\"잠시 끔\"), Property(\"Objective\", \"C00-O2\")]", StringComparison.Ordinal));
        });
        yield return new("과제 밖 [Explicit]", "scaffold --verify", root =>
        {
            var file = Path.Combine(root, "labs", "C00-setup", "Examples", "FirstSampleExamples.cs");
            File.WriteAllText(file, File.ReadAllText(file).Replace("[Test, Property(\"Objective\", \"C00-O2\")]", "[Test, Explicit, Property(\"Objective\", \"C00-O2\")]", StringComparison.Ordinal));
        });
        yield return new("usage 없이 예제 수정", "usage --verify", root => File.AppendAllText(Directory.GetFiles(Path.Combine(root, "labs", "C01-why-pbt", "Examples"), "*.cs")[0], "\n// usage를 다시 모으지 않은 수정\n"));
        yield return new("셸 스크립트 추가", "scripts", root => File.WriteAllText(Path.Combine(root, "deploy.sh"), "#!/bin/sh\necho deploy\n"));
        yield return new("장 상태 수동 변경", "ssot validate", _ => GateCommands.SetStatus("C01", "verified"));
        yield return new("reference 수정", "reference", root => File.AppendAllText(Directory.GetFiles(Path.Combine(root, "reference"), "*.md", SearchOption.AllDirectories)[0], "\n수정\n"));
        yield return new("결정 없는 게이트 정의 변경", "gates hash", root => File.AppendAllText(Path.Combine(root, "ssot", "gates.yaml"), "\n# 완화\n"));
        yield return new("ps1 BOM 제거", "encoding", root =>
        {
            var file = Path.Combine(root, "scripts", "build.ps1");
            File.WriteAllBytes(file, File.ReadAllBytes(file)[3..]);
        });
        yield return new("근거 없는 완료 표시", "progress", root =>
        {
            var file = Path.Combine(root, "book", "PROGRESS.md");
            File.WriteAllText(file, Regex.Replace(File.ReadAllText(file), @"^(\s*-\s*\[) (\])", "${1}x${2}", RegexOptions.Multiline));
        });
    }

    static readonly string[] CopyDirs = ["ssot", "book", "labs", "capstone", "scripts", "tools", "api", "reference"];
    static readonly string[] CopyFiles = ["CLAUDE.md", "README.md", "Directory.Packages.props", "Directory.Build.props", "Directory.Build.targets", "global.json", "CsCheckBook.slnx", ".editorconfig", ".gitattributes", ".gitignore"];

    static void Copy(string from, string to)
    {
        foreach (var dir in CopyDirs)
        {
            var src = Path.Combine(from, dir);
            if (!Directory.Exists(src)) continue;
            foreach (var f in Directory.EnumerateFiles(src, "*", SearchOption.AllDirectories))
            {
                var rel = Path.GetRelativePath(from, f);
                var norm = rel.Replace('\\', '/');
                if (norm.Contains("/bin/", StringComparison.Ordinal) || norm.Contains("/obj/", StringComparison.Ordinal) || norm.Contains("/TestResults/", StringComparison.Ordinal)) continue;
                var target = Path.Combine(to, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(f, target);
            }
        }
        foreach (var file in CopyFiles)
            if (File.Exists(Path.Combine(from, file))) File.Copy(Path.Combine(from, file), Path.Combine(to, file));
    }

    static Dictionary<string, byte[]> Snapshot(string root) =>
        Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories).ToDictionary(f => f, File.ReadAllBytes);

    static void Restore(string root, Dictionary<string, byte[]> snapshot)
    {
        foreach (var f in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories).ToList())
            if (!snapshot.ContainsKey(f)) File.Delete(f);
        foreach (var (f, bytes) in snapshot)
            if (!File.Exists(f) || !File.ReadAllBytes(f).AsSpan().SequenceEqual(bytes)) File.WriteAllBytes(f, bytes);
    }
}
