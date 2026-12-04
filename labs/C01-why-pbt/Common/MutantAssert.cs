// GENERATED from ssot/templates/lab/Common/MutantAssert.cs — 직접 수정 금지
namespace CsCheckBook.Common;

/// <summary>
/// 속성 강도(D 유형) 검증: 같은 검사가 정상 구현에서는 통과하고, 모든 뮤턴트에서는 실패해야 합니다.
/// </summary>
internal static class MutantAssert
{
    /// <summary>검사가 통과하는(검출하지 못한) 뮤턴트 이름 목록을 돌려줍니다.</summary>
    public static IReadOnlyList<string> Survivors<T>(Action<T> check, params IEnumerable<(string Name, T Impl)> mutants)
    {
        List<string> survivors = [];
        foreach (var (name, impl) in mutants)
        {
            try
            {
                check(impl);
                survivors.Add(name);
                Out.WriteLine("살아남음: " + name);
            }
            catch (Exception e)
            {
                Out.WriteLine("검출: " + name + " (" + e.GetType().Name + ")");
            }
        }
        return survivors;
    }

    /// <summary>정상 구현은 통과하고 모든 뮤턴트는 검출되어야 합니다.</summary>
    public static void KillsAll<T>(Action<T> check, T correct, params IEnumerable<(string Name, T Impl)> mutants)
    {
        check(correct);
        var survivors = Survivors(check, mutants);
        if (survivors.Count > 0)
            throw new InvalidOperationException("검출되지 않은 뮤턴트: " + string.Join(", ", survivors));
    }
}
