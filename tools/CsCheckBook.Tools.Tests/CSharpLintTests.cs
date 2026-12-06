using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Policy;

namespace CsCheckBook.Tools.Tests;

/// <summary>tool csharp(CB###) 골든 테스트: 규칙마다 위반 코드는 잡고, C# 15 문법으로 쓴 코드는 통과시킵니다.</summary>
public sealed class CSharpLintTests
{
    static List<string> LintSource(string source)
    {
        var d = new Diagnostics();
        CSharpLintCommand.CheckSource(d, "Sample.cs", source);
        return d.Errors;
    }

    static List<string> LintProject(string project)
    {
        var d = new Diagnostics();
        CSharpLintCommand.CheckProject(d, "Sample.csproj", project);
        return d.Errors;
    }

    static async Task ExpectRule(List<string> errors, string rule)
    {
        var hit = errors.Any(e => e.Contains(rule, StringComparison.Ordinal));
        await Assert.That(hit).IsTrue().Because(rule + "이(가) 보고되어야 합니다. 실제: " + string.Join(" / ", errors));
    }

    [Test]
    public async Task Modern_code_passes()
    {
        const string source = """
            namespace Sample;

            public static class IntExtensions
            {
                extension(int x)
                {
                    public int Twice => x * 2;
                }
            }

            public sealed class Holder
            {
                public int Count { get => field; set => field = value < 0 ? 0 : value; }

                public List<int> Empty() => [];

                public Dictionary<string, int> Map() => [with(StringComparer.Ordinal)];

                public static void Reset(Holder? h) => h?.Count = 0;

                public static int FirstNegativeRow(int[][] grid)
                {
                    var found = -1;
                    outer:
                    for (var r = 0; r < grid.Length; r++)
                    {
                        foreach (var v in grid[r])
                        {
                            if (v < 0) { found = r; break outer; }
                        }
                    }
                    return found;
                }

                public static string Name(int n) => n switch
                {
                    1 => "one",
                    2 => "two",
                    _ => throw new ArgumentOutOfRangeException(nameof(n)),
                };
            }
            """;
        var errors = LintSource(source);
        await Assert.That(errors.Count).IsEqualTo(0).Because(string.Join(" / ", errors));
    }

    [Test]
    public async Task CB000_reports_parse_errors() =>
        await ExpectRule(LintSource("class C { void M() { int x = ; } }"), "CB000");

    [Test]
    public async Task CB001_reports_goto() =>
        await ExpectRule(LintSource("class C { void M() { again: goto again; } }"), "CB001");

    [Test]
    public async Task CB002_reports_this_parameter_extension() =>
        await ExpectRule(LintSource("static class E { public static int Twice(this int x) => x * 2; }"), "CB002");

    [Test]
    public async Task CB003_reports_collection_constructor() =>
        await ExpectRule(LintSource("using System.Collections.Generic; class C { List<int> M() => new List<int>(); }"), "CB003");

    [Test]
    public async Task CB003_reports_target_typed_collection_constructor() =>
        await ExpectRule(LintSource("using System; using System.Collections.Generic; class C { Dictionary<string, int> d = new(StringComparer.Ordinal); }"), "CB003");

    [Test]
    public async Task CB003_reports_qualified_collection_constructor() =>
        await ExpectRule(LintSource("class C { System.Collections.Generic.List<int> M() => new System.Collections.Generic.List<int>(4); }"), "CB003");

    [Test]
    public async Task CB003_reports_target_typed_property_initializer() =>
        await ExpectRule(LintSource("using System; using System.Collections.Generic; class C { HashSet<string> S { get; } = new(StringComparer.Ordinal); }"), "CB003");

    [Test]
    public async Task CB005_reports_is_not_null_then_assign() =>
        await ExpectRule(LintSource("class P { public int V; } class C { void M(P? p) { if (p is not null) p.V = 1; } }"), "CB005");

    [Test]
    public async Task CB104_reports_suppress_message_for_ide_rule() =>
        await ExpectRule(LintSource("""class C { [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0090")] void M() { } }"""), "CB104");

    [Test]
    public async Task CB103_reports_plural_target_frameworks() =>
        await ExpectRule(LintProject("<Project><PropertyGroup><TargetFrameworks>net10.0</TargetFrameworks></PropertyGroup></Project>"), "CB103");

    [Test]
    [Arguments("class P { public int V; } class C { void M(P? p) { if (p is not null) p.V = 1; else p = new(); } }")]
    [Arguments("class C { int count; int A => count; int B => count; }")]
    [Arguments("class C { static int count; int A { get => count; set => count = value; } }")]
    [Arguments("class C { string M(object o) => o switch { int i => \"i\", _ => throw new System.ArgumentException() }; }")]
    public async Task Legitimate_code_is_not_flagged(string source)
    {
        var errors = LintSource(source);
        await Assert.That(errors).IsEmpty().Because(string.Join(" / ", errors));
    }

    [Test]
    public async Task CB004_reports_throw_arm_in_type_switch() =>
        await ExpectRule(LintSource("""class C { string M(object o) => o switch { int i => "i", string s => s, _ => throw new System.ArgumentException() }; }"""), "CB004");

    [Test]
    public async Task CB005_reports_null_check_then_assign() =>
        await ExpectRule(LintSource("class P { public int V { get; set; } } class C { void M(P? p) { if (p != null) p.V = 1; } }"), "CB005");

    [Test]
    public async Task CB006_reports_backing_field_of_one_property() =>
        await ExpectRule(LintSource("class C { private int count; public int Count { get => count; set => count = value; } }"), "CB006");

    [Test]
    public async Task CB104_reports_pragma_disabling_ide_rule() =>
        await ExpectRule(LintSource("#pragma warning disable IDE0028\nclass C { }"), "CB104");

    [Test]
    public async Task CB100_reports_lang_version_override() =>
        await ExpectRule(LintProject("<Project><PropertyGroup><LangVersion>14</LangVersion></PropertyGroup></Project>"), "CB100");

    [Test]
    public async Task CB101_reports_nowarn_ide() =>
        await ExpectRule(LintProject("<Project><PropertyGroup><NoWarn>IDE0028</NoWarn></PropertyGroup></Project>"), "CB101");

    [Test]
    public async Task CB102_reports_code_style_enforcement_off() =>
        await ExpectRule(LintProject("<Project><PropertyGroup><EnforceCodeStyleInBuild>false</EnforceCodeStyleInBuild></PropertyGroup></Project>"), "CB102");

    [Test]
    public async Task CB103_reports_other_target_framework() =>
        await ExpectRule(LintProject("<Project><PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>"), "CB103");

    const string FileBasedEntry = "#!/usr/bin/env -S dotnet --\n#:package YamlDotNet\n#:property PublishAot=false\n#:include tools/A.cs\n\nreturn await Sample.Cli.RunAsync(args);\n";

    /// <summary>#!로 시작하는 파일 기반 앱(tasks.cs, D-042)은 #: 지시문을 허용해 파싱합니다.</summary>
    [Test]
    public async Task File_based_entry_parses()
    {
        var errors = LintSource(FileBasedEntry);
        await Assert.That(errors.Count).IsEqualTo(0).Because(string.Join(" / ", errors));
    }

    /// <summary>셔뱅이 없는 파일의 #: 지시문은 파일 기반 앱이 아니므로 파싱 오류(CB000)입니다.</summary>
    [Test]
    public async Task CB000_reports_directive_outside_file_based_app() =>
        await ExpectRule(LintSource("#:property PublishAot=false\nclass C { }"), "CB000");

    [Test]
    public async Task CB105_reports_file_property_that_disables_rules()
    {
        foreach (var property in new[] { "NoWarn=IDE0028", "EnforceCodeStyleInBuild=false", "LangVersion=preview", "TreatWarningsAsErrors=false" })
            await ExpectRule(LintSource(FileBasedEntry.Replace("PublishAot=false", property, StringComparison.Ordinal)), "CB105");
    }

    [Test]
    public async Task Plain_project_passes()
    {
        var errors = LintProject("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><ChapterId>C00</ChapterId></PropertyGroup></Project>");
        await Assert.That(errors.Count).IsEqualTo(0).Because(string.Join(" / ", errors));
    }
}
