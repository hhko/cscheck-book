using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;
using CsCheck;

namespace CsCheckBook.C00.Facts;

/// <summary>C00의 실행 규칙(과제 스텁, SSOT 태그, Release 빌드)을 lab 자신의 어셈블리로 확인합니다.</summary>
[Property("Chapter", "C00")]
public partial class C00Facts
{
    static readonly Assembly Lab = typeof(C00Facts).Assembly;

    static IEnumerable<MethodInfo> TestMethods(string folder) =>
        Lab.GetTypes()
            .Where(t => t.Namespace == "CsCheckBook.C00." + folder)
            .SelectMany(t => t.GetMethods())
            .Where(m => m.GetCustomAttribute<TestAttribute>() is not null);

    // <snippet id="C00-explicit-rule">
    [Test, Property("Objective", "C00-O3"), Property("Qa", "C00-F2")]
    public async Task Exercise_stubs_are_explicit_and_share_names_with_solutions()
    {
        List<MethodInfo> stubs = [.. TestMethods("Exercises")];
        HashSet<string> solutions = [.. TestMethods("Solutions").Select(m => m.Name)];

        await Assert.That(stubs).IsNotEmpty();
        foreach (var stub in stubs)
        {
            // [Explicit] 테스트는 필터로 직접 고를 때만 실행되므로 기본 실행에서 빠집니다.
            await Assert.That(stub.GetCustomAttribute<ExplicitAttribute>()).IsNotNull();
            // 스텁과 정답은 같은 메서드 이름을 써서 --treenode-filter 하나로 둘을 오갈 수 있습니다.
            await Assert.That(solutions).Contains(stub.Name);
        }
    }
    // </snippet>

    [Test, Property("Objective", "C00-O4")]
    public async Task Every_test_links_to_an_ssot_id()
    {
        string[] folders = ["Examples", "Facts", "Solutions"];
        string[] keys = ["Objective", "Exercise", "Qa"];
        foreach (var method in folders.SelectMany(TestMethods))
        {
            List<string> ids = [.. method.GetCustomAttributes<PropertyAttribute>().Where(p => keys.Contains(p.Name)).Select(p => p.Value)];
            await Assert.That(ids).IsNotEmpty().Because(method.Name + "에는 목표, 과제, 문답 ID 태그가 있어야 합니다");
            foreach (var id in ids) await Assert.That(SsotId.IsMatch(id)).IsTrue().Because(id + "은(는) ssot의 C00 ID 형식이어야 합니다");
        }
    }

    [Test, Property("Objective", "C00-O2")]
    public async Task Lab_is_built_with_the_jit_optimizer_enabled()
    {
        // Release 빌드는 JIT 최적화를 켭니다. 성능 장의 측정과 CsCheck 반복 실행이 이 설정을 전제로 합니다.
        var debuggable = Lab.GetCustomAttribute<DebuggableAttribute>();
        await Assert.That(debuggable?.IsJITOptimizerDisabled ?? false).IsFalse();
    }

    [GeneratedRegex(@"^C00-[OEF]\d+$")]
    private static partial Regex SsotId { get; }
}
