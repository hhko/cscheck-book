using CsCheck;
using CsCheckBook.C19.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C19.Examples;

[Property("Chapter", "C19")]
public class ContractExamples
{
    // <snippet id="C19-equality-contract">
    [Test, Property("Objective", "C19-O1")]
    public void Equality_checks_the_contract()
    {
        // 같은 시드로 두 번 만든 값은 같아야 하고(반사성), Equals는 대칭이며, 같은 값은 해시도 같아야 합니다.
        // 서로 다른 시드로 만든 두 값에도 대칭성과 해시 일관성을 확인합니다.
        Check.Equality(Gen.Int);
        Gens.Money.Equality();
        Gens.OrderLine.Equality();
    }
    // </snippet>

    /// <summary>Equals를 재정의하지 않은 클래스: 내용이 같아도 참조가 다르면 다릅니다.</summary>
    sealed class SkuRef(string sku)
    {
        public string Sku => sku;
    }

    [Test, Property("Objective", "C19-O1")]
    public async Task Reference_equality_breaks_reflexivity_over_values()
    {
        var e = ShouldFail.With(() => Gens.Sku.Select(s => new SkuRef(s)).Equality());
        await Assert.That(e.Message).IsNotEmpty();
    }

    [Test, Property("Objective", "C19-O1")]
    public async Task Contract_alone_does_not_see_a_missing_field()
    {
        // Equals와 GetHashCode가 같은 필드를 빠뜨리면 계약(대칭, 해시 일관성)은 지켜집니다. 필드 선언이 필요한 이유입니다.
        Gens.OrderLineBug1.Equality();
        await Assert.That(new OrderLineBug1("A", 1, new Money(1m, "KRW"), "")).IsEqualTo(new OrderLineBug1("A", 2, new Money(1m, "KRW"), ""));
    }
}
