// GENERATED from ssot/templates/lab/Common/ShouldFail.cs — 직접 수정 금지
using System.Text.RegularExpressions;
using CsCheck;

namespace CsCheckBook.Common;

/// <summary>
/// 실패를 시연하는 테스트를 통과(green) 상태로 유지합니다.
/// 동작이 <see cref="CsCheckException"/>으로 실패해야 통과하며, 실패 메시지(시드, 축소 횟수, 반례)를 테스트 출력에 남깁니다.
/// upstream <c>Tests/GenTests.cs</c>의 <c>Assert.Throws&lt;CsCheckException&gt;</c> 패턴을 감싼 것입니다.
/// </summary>
internal static partial class ShouldFail
{
    public static CsCheckException With(Action action)
    {
        try
        {
            action();
        }
        catch (CsCheckException e)
        {
            Out.WriteLine(e.Message);
            return e;
        }
        throw new InvalidOperationException("CsCheckException으로 실패해야 하는데 성공했습니다.");
    }

    public static async Task<CsCheckException> WithAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (CsCheckException e)
        {
            Out.WriteLine(e.Message);
            return e;
        }
        throw new InvalidOperationException("CsCheckException으로 실패해야 하는데 성공했습니다.");
    }

    /// <summary>실패 메시지에서 재현용 시드를 꺼냅니다.</summary>
    public static string SeedOf(CsCheckException e)
    {
        var m = SeedPattern.Match(e.Message);
        return m.Success ? m.Groups["seed"].Value : throw new InvalidOperationException("실패 메시지에 시드가 없습니다: " + e.Message);
    }

    [GeneratedRegex("""Set seed: "(?<seed>[^"]+)"|CsCheck_Seed ?= ?"?(?<seed>[^"\s]+)""")]
    private static partial Regex SeedPattern { get; }
}
