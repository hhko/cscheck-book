using System.Text.RegularExpressions;
using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CsCheckBook.Tools.Generation;

/// <summary>curriculum과 ssot/templates/lab으로 lab, capstone 뼈대를 만들고(--verify는 규칙만 검사) lab 자기완결 규칙을 강제한다.</summary>
internal static partial class ScaffoldCommand
{
    public static readonly string[] DefaultHelpers = ["Out", "ShouldFail", "LabSmokeTest"];
    static readonly string[] CapstoneHelpers = ["Out", "ShouldFail", "MutantAssert", "SpecAssert"];

    public static int Run(Args a)
    {
        var s = Ssot.Load();
        if (a.Has("verify"))
            return Verify(s).Report("scaffold --verify", a.Has("quiet"));
        var changed = Apply(s, write: true);
        foreach (var c in changed) Console.WriteLine("  + " + c);
        Console.WriteLine($"scaffold: {changed.Count}개 파일 생성, 갱신");
        return 0;
    }

    public static string Header(string file) => "// GENERATED from ssot/templates/lab/Common/" + file + " — 직접 수정 금지\n";

    /// <summary>생성할 파일과 내용. overwrite=false는 없을 때만 만든다(작성형 파일의 첫 뼈대).</summary>
    public static IEnumerable<(string Path, string Content, bool Overwrite)> Plan(Ssot s)
    {
        var template = Repo.P("ssot", "templates", "lab");
        var csprojTemplate = File.ReadAllText(System.IO.Path.Combine(template, "Lab.csproj.template"));
        foreach (var c in s.Chapters.Where(c => !c.IsCapstone))
        {
            var dir = c.Project;
            var name = c.Id + "-" + c.Slug;
            yield return ($"{dir}/{name}.csproj", csprojTemplate.Replace("{{ChapterId}}", c.Id, StringComparison.Ordinal), false);
            foreach (var h in DefaultHelpers.Concat(c.Helpers).Distinct())
                yield return ($"{dir}/Common/{h}.cs", Header(h + ".cs") + File.ReadAllText(System.IO.Path.Combine(template, "Common", h + ".cs")), true);
        }
        var capstone = s.Chapters.Where(c => c.IsCapstone).ToList();
        if (capstone.Count == 0) yield break;
        var cap = s.Layout.Capstone;
        foreach (var (path, content) in CapstoneSkeleton()) yield return ($"{cap.Dir}/{path}", content, false);
        foreach (var project in new[] { cap.Tests, cap.Learning })
        {
            var dir = LayoutFile.Dir(project);
            foreach (var h in CapstoneHelpers)
                yield return ($"{dir}/Common/{h}.cs", Header(h + ".cs") + File.ReadAllText(System.IO.Path.Combine(template, "Common", h + ".cs")), true);
            yield return ($"{dir}/Generated/ChapterSmokeTests.cs", ChapterSmoke(LayoutFile.Name(project) + ".Generated", capstone), true);
        }
    }

    public static List<string> Apply(Ssot s, bool write)
    {
        List<(string Path, string Content, bool Overwrite)> plan = [.. Plan(s)];
        var changed = Changed(plan, path => File.Exists(Repo.P(path)) ? File.ReadAllText(Repo.P(path)) : null);
        if (write)
            foreach (var (path, content, _) in plan.Where(x => changed.Contains(x.Path)))
                TextFile.Write(Repo.P(path), content);
        return changed;
    }

    /// <summary>
    /// 써야 할 생성물입니다. overwrite가 false(작성형 파일의 첫 뼈대)면 없을 때만, true(Common 헬퍼, 생성 테스트)면 내용이 다를 때(줄바꿈 차이는 무시) 씁니다.
    /// current는 지금 파일 내용(없으면 null)입니다. 파일과 떼어 테스트합니다.
    /// </summary>
    internal static List<string> Changed(IEnumerable<(string Path, string Content, bool Overwrite)> plan, Func<string, string?> current) =>
        [.. plan.Where(x => current(x.Path) is not { } now ? true : x.Overwrite && TextFile.Normalize(now) != TextFile.Normalize(x.Content)).Select(x => x.Path)];

    public static Diagnostics Verify(Ssot s)
    {
        var d = new Diagnostics();
        foreach (var p in Apply(s, write: false)) d.Error(p, "생성물이 템플릿, SSOT와 다르거나 없습니다(직접 수정 금지, tool scaffold로 재생성)");
        var labsDir = Repo.P(s.Layout.Lab.Root);
        var chapterDirs = s.Chapters.Where(c => !c.IsCapstone).Select(c => c.Project).ToHashSet(StringComparer.Ordinal);
        if (Directory.Exists(labsDir))
        {
            foreach (var dir in Directory.GetDirectories(labsDir))
            {
                var rel = Repo.Rel(dir);
                if (!chapterDirs.Contains(rel)) d.Error(rel, "curriculum에 없는 lab 폴더입니다");
            }
            foreach (var csproj in Directory.EnumerateFiles(labsDir, "*.csproj", SearchOption.AllDirectories))
            {
                var rel = Repo.Rel(csproj);
                if (rel.Contains("/bin/", StringComparison.Ordinal) || rel.Contains("/obj/", StringComparison.Ordinal)) continue;
                ProjectRules(d, rel, File.ReadAllText(csproj));
            }
        }
        var files = Inventory.Parse();
        foreach (var f in files.Where(f => f.Path.StartsWith(s.Layout.Lab.Root + "/", StringComparison.Ordinal))) FileRules(d, f, s.Layout.Lab.Folders);
        TestRules(d, Inventory.Tests(files), s.Exercises.Exercises, s.Layout);
        return d;
    }

    /// <summary>lab 프로젝트 파일: 다른 프로젝트 참조와 폴더 밖 파일 끌어오기를 금지합니다(lab끼리 파일 공유 금지).</summary>
    internal static void ProjectRules(Diagnostics d, string rel, string text)
    {
        if (text.Contains("<ProjectReference", StringComparison.Ordinal)) d.Error(rel, "lab은 다른 프로젝트를 참조하지 않습니다(파일 공유 금지)");
        if (CompileItem().IsMatch(text)) d.Error(rel, "lab은 폴더 밖 파일을 Compile/None/Content 항목으로 끌어오지 않습니다");
    }

    /// <summary>lab 소스 파일(labs/Cnn-x/폴더/파일.cs): 허용 폴더, 폴더별 네임스페이스, Sut 의존 방향, 파일마다 using CsCheck.</summary>
    internal static void FileRules(Diagnostics d, CodeFile f, IReadOnlyCollection<string> knownFolders)
    {
        var parts = f.Path.Split('/');
        var folder = parts.Length > 3 ? parts[2] : "";
        var root = f.Tree.GetRoot();
        var ns = root.DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>().FirstOrDefault()?.Name.ToString() ?? "";
        if (folder.Length > 0 && !knownFolders.Contains(folder)) { d.Error(f.Path, "알 수 없는 lab 폴더: " + folder + " (허용: " + string.Join(", ", knownFolders) + ")"); return; }
        var expectedNs = folder switch
        {
            "Common" => "CsCheckBook.Common",
            "" => "",
            _ => "CsCheckBook." + f.Chapter + "." + folder,
        };
        if (expectedNs.Length > 0 && ns != expectedNs && !ns.StartsWith(expectedNs + ".", StringComparison.Ordinal)) d.Error(f.Path, $"네임스페이스는 {expectedNs} 이어야 합니다(현재 {ns})");
        if (folder == "Sut") SutRules(d, f, root);
        if (folder is not ("Common" or "Sut" or "") && !root.DescendantNodes().OfType<UsingDirectiveSyntax>().Any(u => u.Name?.ToString() == "CsCheck") && UsesCsCheck(root))
            d.Error(f.Path, "using CsCheck; 를 파일마다 명시합니다");
    }

    /// <summary>테스트 태그 규칙: [Explicit]는 과제와 Slow에만, 과제 스텁과 정답의 짝(같은 과제 ID, 같은 메서드 이름), 장 태그, exercises.yaml의 FQN.</summary>
    internal static void TestRules(Diagnostics d, IReadOnlyList<TestEntry> tests, IEnumerable<ExerciseDef> exercises, LayoutFile layout)
    {
        var capstoneTestDirs = layout.Capstone.TestProjects.Where(p => p.Length > 0).Select(p => LayoutFile.Dir(p) + "/").ToList();
        foreach (var t in tests)
        {
            var w = t.File + ":" + t.Line + " " + t.Fqn;
            var isLab = t.File.StartsWith(layout.Lab.Root + "/", StringComparison.Ordinal);
            var isExercise = t.Fqn.Contains(".Exercises.", StringComparison.Ordinal);
            if (t.Explicit && !isExercise && !t.Categories.Contains("Slow")) d.Error(w, "[Explicit]는 과제(Exercises)와 [Category(\"Slow\")]에만 허용됩니다");
            if (t.Categories.Contains("Slow") && !t.Explicit) d.Error(w, "Slow 테스트는 [Explicit]도 달아 기본 실행에서 뺍니다");
            if (isExercise && (!t.Explicit || !t.Properties.ContainsKey("Exercise"))) d.Error(w, "과제 스텁은 [Explicit]와 [Property(\"Exercise\", \"Cnn-Ek\")]가 필요합니다");
            if (!isLab && capstoneTestDirs.Any(dir => t.File.StartsWith(dir, StringComparison.Ordinal)) && t.Chapter.Length == 0) d.Error(w, "capstone 테스트에는 [Property(\"Chapter\", \"C3x\")]가 필요합니다");
            foreach (var o in t.Prop("Objective")) if (!o.StartsWith(t.Chapter + "-O", StringComparison.Ordinal)) d.Error(w, $"다른 장의 목표 태그: {o} (이 장 {t.Chapter})");
            foreach (var e in t.Prop("Exercise")) if (!e.StartsWith(t.Chapter + "-E", StringComparison.Ordinal)) d.Error(w, $"다른 장의 과제 태그: {e}");
        }
        // 과제 스텁 ↔ 정답 짝: 같은 Exercise ID, 같은 메서드 이름
        var stubs = tests.Where(t => t.Fqn.Contains(".Exercises.", StringComparison.Ordinal)).ToList();
        var solutions = tests.Where(t => t.Fqn.Contains(".Solutions.", StringComparison.Ordinal) && t.Properties.ContainsKey("Exercise")).ToList();
        foreach (var stub in stubs)
            foreach (var id in stub.Prop("Exercise"))
                if (!solutions.Any(x => x.Prop("Exercise").Contains(id) && Method(x.Fqn) == Method(stub.Fqn))) d.Error(stub.Fqn, $"{id} 스텁과 같은 메서드 이름의 정답이 없습니다");
        foreach (var sol in solutions)
            foreach (var id in sol.Prop("Exercise"))
                if (!stubs.Any(x => x.Prop("Exercise").Contains(id) && Method(x.Fqn) == Method(sol.Fqn))) d.Error(sol.Fqn, $"{id} 정답과 같은 메서드 이름의 스텁이 없습니다");
        foreach (var e in exercises)
        {
            if (e.Stub is not null && !tests.Any(t => t.Fqn == e.Stub)) d.Error("ssot/exercises.yaml " + e.Id, "stub 테스트가 없습니다: " + e.Stub);
            if (e.Solution is not null && !tests.Any(t => t.Fqn == e.Solution)) d.Error("ssot/exercises.yaml " + e.Id, "solution 테스트가 없습니다: " + e.Solution);
        }
    }

    static string Method(string fqn) => fqn[(fqn.LastIndexOf('.') + 1)..];

    static bool UsesCsCheck(SyntaxNode root) =>
        root.DescendantNodes().OfType<IdentifierNameSyntax>().Any(i => i.Identifier.ValueText is "Gen" or "Check" or "CsCheckException" or "Spec");

    static void SutRules(Diagnostics d, CodeFile f, SyntaxNode root)
    {
        foreach (var u in root.DescendantNodes().OfType<UsingDirectiveSyntax>())
        {
            var name = u.Name?.ToString() ?? "";
            if (name.StartsWith("CsCheck", StringComparison.Ordinal) || name.StartsWith("TUnit", StringComparison.Ordinal))
                d.Error(f.Path, "Sut/는 CsCheck, TUnit을 참조하지 않습니다(의존 방향: 구현 → 명세 → 테스트): using " + name);
        }
        // using 지시문 안의 이름은 위에서 이미 보고했으므로 본문의 한정 이름만 봅니다(바깥쪽 이름 하나만).
        foreach (var q in root.DescendantNodes().OfType<QualifiedNameSyntax>().Where(q => q.Parent is not (QualifiedNameSyntax or UsingDirectiveSyntax)))
            if (q.ToString().StartsWith("CsCheck.", StringComparison.Ordinal) || q.ToString().StartsWith("TUnit.", StringComparison.Ordinal))
                d.Error(f.Path, "Sut/는 CsCheck, TUnit을 참조하지 않습니다: " + q);
        foreach (var a in root.DescendantNodes().OfType<AttributeSyntax>())
            if (a.Name.ToString() is "Test" or "TestAttribute") d.Error(f.Path, "Sut/에 테스트를 두지 않습니다");
    }

    static string ChapterSmoke(string ns, List<ChapterDef> chapters)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append("// GENERATED from ssot/curriculum.yaml — 직접 수정 금지\n");
        sb.Append("// capstone 장마다 테스트가 1개 이상 있게 한다([Chapter=Cnn] 필터의 MTP 종료 코드 8 방지).\n");
        sb.Append("namespace ").Append(ns).Append(";\n");
        foreach (var c in chapters)
        {
            sb.Append("\n[Property(\"Chapter\", \"").Append(c.Id).Append("\")]\n");
            sb.Append("public sealed class ").Append(c.Id).Append("ChapterSmokeTest\n{\n");
            sb.Append("    [Test]\n    public void Chapter_is_wired() { }\n}\n");
        }
        return sb.ToString();
    }

    static IEnumerable<(string, string)> CapstoneSkeleton()
    {
        yield return ("src/OrderFlow.Domain/OrderFlow.Domain.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <RootNamespace>OrderFlow.Domain</RootNamespace>
              </PropertyGroup>

            </Project>

            """);
        yield return ("src/OrderFlow.Application/OrderFlow.Application.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <RootNamespace>OrderFlow.Application</RootNamespace>
              </PropertyGroup>

              <ItemGroup>
                <ProjectReference Include="..\OrderFlow.Domain\OrderFlow.Domain.csproj" />
              </ItemGroup>

            </Project>

            """);
        yield return ("src/OrderFlow.Infrastructure/OrderFlow.Infrastructure.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">

              <PropertyGroup>
                <RootNamespace>OrderFlow.Infrastructure</RootNamespace>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" />
              </ItemGroup>

              <ItemGroup>
                <ProjectReference Include="..\OrderFlow.Application\OrderFlow.Application.csproj" />
              </ItemGroup>

            </Project>

            """);
        yield return ("src/OrderFlow.Api/OrderFlow.Api.csproj", """
            <Project Sdk="Microsoft.NET.Sdk.Web">

              <PropertyGroup>
                <RootNamespace>OrderFlow.Api</RootNamespace>
              </PropertyGroup>

              <ItemGroup>
                <ProjectReference Include="..\OrderFlow.Infrastructure\OrderFlow.Infrastructure.csproj" />
              </ItemGroup>

            </Project>

            """);
        yield return ("src/OrderFlow.Api/Program.cs", """
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.MapGet("/health", () => Results.Ok("ok"));

            app.Run();

            /// <summary>WebApplicationFactory&lt;Program&gt;가 진입점을 찾도록 공개한다.</summary>
            public partial class Program;

            """);
        yield return ("tests/OrderFlow.Testing/OrderFlow.Testing.csproj", """
            <Project Sdk="Microsoft.NET.Sdk">

              <!-- 도메인 생성기 라이브러리: 테스트 프로젝트들이 참조하는 테스트 유틸리티 -->
              <PropertyGroup>
                <RootNamespace>OrderFlow.Testing</RootNamespace>
                <CsCheckBookUsage>true</CsCheckBookUsage>
              </PropertyGroup>

              <ItemGroup>
                <PackageReference Include="CsCheck" />
              </ItemGroup>

              <ItemGroup>
                <ProjectReference Include="..\..\src\OrderFlow.Infrastructure\OrderFlow.Infrastructure.csproj" />
              </ItemGroup>

            </Project>

            """);
        foreach (var name in new[] { "OrderFlow.Tests", "OrderFlow.Learning" })
            yield return ($"tests/{name}/{name}.csproj", $$"""
                <Project Sdk="Microsoft.NET.Sdk">

                  <PropertyGroup>
                    <OutputType>Exe</OutputType>
                    <IsTestProject>true</IsTestProject>
                    <TieredCompilation>false</TieredCompilation>
                    <RootNamespace>{{name}}</RootNamespace>
                    <CsCheckBookUsage>true</CsCheckBookUsage>
                  </PropertyGroup>

                  <ItemGroup>
                    <PackageReference Include="TUnit" />
                    <PackageReference Include="CsCheck" />
                    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" />
                  </ItemGroup>

                  <ItemGroup>
                    <ProjectReference Include="..\OrderFlow.Testing\OrderFlow.Testing.csproj" />
                    <ProjectReference Include="..\..\src\OrderFlow.Api\OrderFlow.Api.csproj" />
                  </ItemGroup>

                </Project>

                """);
    }

    [GeneratedRegex(@"<(Compile|None|Content)\s+(Include|Link)\s*=\s*""[^""]*\.\.", RegexOptions.IgnoreCase)]
    private static partial Regex CompileItem();
}
