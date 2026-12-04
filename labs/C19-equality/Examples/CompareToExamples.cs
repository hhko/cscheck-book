using CsCheck;
using CsCheckBook.C19.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C19.Examples;

[Property("Chapter", "C19")]
public class CompareToExamples
{
    /// <summary>같은 값이 자주 나오도록 좁힌 금액입니다. 넓으면 CompareTo가 0인 쌍을 거의 만들지 못합니다.</summary>
    internal static readonly Gen<Money> Close = Gen.Select(Gen.Int[0, 3].Select(i => i / 2m), Gen.OneOf("KRW", "USD"), (a, c) => new Money(a, c));

    // <snippet id="C19-compare-to">
    [Test, Property("Objective", "C19-O4")]
    public void CompareTo_contract_with_Sample()
    {
        // Check.Equality는 CompareTo를 보지 않습니다. 순서 계약은 Sample로 직접 씁니다.
        Gen.Select(Close, Close, Close).Sample((a, b, c) =>
            Math.Sign(a.CompareTo(b)) == -Math.Sign(b.CompareTo(a))                     // 반대칭
            && (a.CompareTo(b) == 0) == a.Equals(b)                                     // Equals와 일관
            && (a.CompareTo(b) > 0 && b.CompareTo(c) > 0 ? a.CompareTo(c) > 0 : true)); // 추이
    }
    // </snippet>

    [Test, Property("Objective", "C19-O4")]
    public async Task Comparer_inconsistent_with_Equals_is_found()
    {
        // 금액만 비교하는 정렬 기준은 통화가 다른 두 금액을 0(같은 순위)으로 보지만, Equals는 다르다고 봅니다.
        var byAmount = Comparer<Money>.Create((x, y) => x.Amount.CompareTo(y.Amount));
        var e = ShouldFail.With(() => Gen.Select(Close, Close).Sample((a, b) => (byAmount.Compare(a, b) == 0) == a.Equals(b)));
        await Assert.That(e.Message).IsNotEmpty();
    }
}
