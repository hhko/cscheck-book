using CsCheck;
using OrderFlow.Domain;
using OrderFlow.Testing;

namespace OrderFlow.Tests.Domain;

[Property("Chapter", "C31")]
public class ValueObjectTests
{
    static readonly Gen<Money> AnyMoney = DomainGen.Currency.SelectMany(DomainGen.Money);

    static bool Rejects(Action make, string field)
    {
        try
        {
            make();
            return false;
        }
        catch (DomainException e)
        {
            return e.Field == field;
        }
    }

    // <snippet id="C31-equality">
    [Test, Property("Objective", "C31-O1")]
    public void Value_objects_keep_the_equality_contract()
    {
        // 값 객체는 필드가 같으면 같고, 해시도 같아야 합니다. 필드마다 바꾸면 달라지는지도 확인합니다.
        AnyMoney.Equality(f => f
            .Compared((m, c) => Money.Of(c, m.Amount), DomainGen.Currency, name: "Currency")
            .Compared((m, a) => Money.Of(m.Currency, a), DomainGen.Amount, name: "Amount"));
        DomainGen.Quantity.Equality(f => f
            .Compared((_, v) => Quantity.Of(v), Gen.Int[1, 999], name: "Value"));
        // 세터가 대문자로 정규화하므로, 대소문자만 다른 두 문자열은 같은 값으로 봐야 합니다(비교자로 알려 줍니다).
        DomainGen.Sku.Equality(f => f
            .Compared((_, v) => Sku.Parse(v), DomainGen.SkuText, StringComparer.OrdinalIgnoreCase, name: "Code"));
    }
    // </snippet>

    [Test, Property("Objective", "C31-O1"), Property("Rule", "BR-001")]
    public void Money_adds_only_within_one_currency()
    {
        Gen.Select(DomainGen.Currency, DomainGen.Currency, DomainGen.Amount, DomainGen.Amount).Sample((c1, c2, a, b) =>
            c1 == c2
                ? Money.Of(c1, a) + Money.Of(c2, b) == Money.Of(c1, a + b)
                : Rejects(() => _ = Money.Of(c1, a) + Money.Of(c2, b), "currency"));
    }

    [Test, Property("Objective", "C31-O1"), Property("Rule", "BR-001")]
    public void Money_has_at_most_two_decimal_places()
    {
        // 밀리 단위 값 m/1000은 m이 10의 배수일 때만 소수 둘째 자리까지입니다.
        Gen.Int[-99_999, 99_999].Sample(m =>
            Rejects(() => Money.Of("KRW", m / 1000m), "amount") == (m % 10 != 0));
    }

    // <snippet id="C31-scale">
    [Test, Property("Objective", "C31-O1"), Property("Rule", "BR-002")]
    public async Task Same_value_in_another_scale_is_the_same_money()
    {
        await Assert.That(Money.Of("KRW", 1.0m)).IsEqualTo(Money.Of("KRW", 1.00m));

        // decimal은 1.0과 1.00을 다른 비트로 저장합니다. 값이 같으면 Equals, GetHashCode, 표시가 모두 같아야 합니다.
        Gen.Select(DomainGen.Currency, DomainGen.Amount, Gen.Int[1, 6]).Sample((c, a, zeros) =>
        {
            var one = new decimal((int)Math.Pow(10, zeros), 0, 0, false, (byte)zeros);   // 1.0, 1.00, …
            Money x = Money.Of(c, a), y = Money.Of(c, a * one);
            return x == y && x.GetHashCode() == y.GetHashCode() && x.ToString() == y.ToString();
        });
    }
    // </snippet>

    [Test, Property("Objective", "C31-O1"), Property("Rule", "BR-003")]
    public async Task Quantity_is_between_1_and_999()
    {
        await Assert.That(Quantity.Of(1).Value).IsEqualTo(1);
        await Assert.That(Quantity.Of(999).Value).IsEqualTo(999);
        // 경계 근처를 자주 고르고, 가끔 정수 전체에서 고릅니다.
        Gen.Frequency((3, Gen.Int[-5, 1005]), (1, Gen.Int)).Sample(n =>
            Rejects(() => Quantity.Of(n), "quantity") == n is < 1 or > 999);
    }

    // <snippet id="C31-sku">
    /// <summary>ASCII 영문, 숫자와 적당히 섞은 함정 문자입니다. 'ı'와 'ſ'는 ToUpperInvariant로 'I', 'S'가 됩니다.</summary>
    static readonly Gen<char> SkuishChar = Gen.Frequency(
        (6, Gen.Char["ABCXYZabcxyz0189"]),
        (1, Gen.Char["ıſ- _é"]));

    [Test, Property("Objective", "C31-O1"), Property("Rule", "BR-004")]
    public void Sku_is_8_ascii_letters_or_digits_compared_ignoring_case()
    {
        DomainGen.SkuText.Sample(t => Sku.Parse(t.ToLowerInvariant()) == Sku.Parse(t.ToUpperInvariant()));
        SkuishChar.Array[6, 10].Select(cs => new string(cs)).Sample(t =>
            Rejects(() => Sku.Parse(t), "sku") != (t.Length == 8 && t.All(char.IsAsciiLetterOrDigit)));
    }
    // </snippet>
}
