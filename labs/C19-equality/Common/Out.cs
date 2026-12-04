// GENERATED from ssot/templates/lab/Common/Out.cs — 직접 수정 금지
namespace CsCheckBook.Common;

/// <summary>
/// CsCheck의 <c>writeLine:</c> 출력을 TUnit 테스트 출력으로 보냅니다.
/// upstream <c>Tests/TUnitX.cs</c>의 <c>TUnitX.WriteLine</c>과 같은 역할입니다.
/// </summary>
internal static class Out
{
    public static void WriteLine(string? message) => TestContext.Current?.OutputWriter.WriteLine(message);
}
