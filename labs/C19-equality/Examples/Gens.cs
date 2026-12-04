using CsCheck;
using CsCheckBook.C19.Sut;

namespace CsCheckBook.C19.Examples;

/// <summary>C19 예제와 정답이 함께 쓰는 생성기입니다.</summary>
public static class Gens
{
    public static readonly Gen<decimal> Amount = Gen.Int[0, 100_000].Select(c => c / 100m);
    public static readonly Gen<string> Currency = Gen.OneOf("KRW", "USD", "EUR");
    public static readonly Gen<Money> Money = Gen.Select(Amount, Currency, (a, c) => new Money(a, c));
    public static readonly Gen<string> Sku = Gen.String[Gen.Char.AlphaNumeric, 1, 6];
    public static readonly Gen<int> Quantity = Gen.Int[1, 100];
    public static readonly Gen<string> Note = Gen.String;

    public static readonly Gen<OrderLine> OrderLine =
        Gen.Select(Sku, Quantity, Money, Note, (s, q, p, n) => new OrderLine(s, q, p, n));
    public static readonly Gen<OrderLineBug1> OrderLineBug1 =
        Gen.Select(Sku, Quantity, Money, Note, (s, q, p, n) => new OrderLineBug1(s, q, p, n));

    public static readonly Gen<string> Last4 = Gen.Int[0, 9999].Select(i => i.ToString("D4", System.Globalization.CultureInfo.InvariantCulture));
    public static readonly Gen<string> AuthCode = Gen.String[Gen.Char.AlphaNumeric, 6, 6];
    public static readonly Gen<Payment> Payment = Gen.OneOf<Payment>(
        Gen.Select(Last4, Money, AuthCode, (l, m, a) => new Card(l, m, a)),
        Money.Select(m => new Cash(m)));
    public static readonly Gen<Order> Order = Gen.Select(Sku, Payment, (id, p) => new Order(id, p));

    public static readonly Gen<Voucher> Voucher = Gen.Select(Sku, Gen.Int[1, 50].Select(r => r / 100m), (c, r) => new Voucher(c, r));
    public static readonly Gen<Discount> Discount = Gen.OneOf(Money.Select(m => new Discount(m)), Voucher.Select(v => new Discount(v)));

    public static readonly Gen<LedgerEntry> LedgerLeaf = Money.Select(m => new LedgerEntry(m, null));
    public static readonly Gen<LedgerEntry> LedgerEntry = Gen.Select(Money, LedgerLeaf, (m, p) => new LedgerEntry(m, p));
}
