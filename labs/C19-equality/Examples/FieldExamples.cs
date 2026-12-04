using CsCheck;
using CsCheckBook.C19.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C19.Examples;

[Property("Chapter", "C19")]
public class FieldExamples
{
    // <snippet id="C19-fields">
    internal static EqualityFields<OrderLine> Declare(EqualityFields<OrderLine> f) => f
        .Compared((l, v) => l with { Sku = v }, Gens.Sku, name: "Sku")
        .Compared((l, v) => l with { Quantity = v }, Gens.Quantity, name: "Quantity")
        .Compared((l, v) => l with { UnitPrice = v }, Gens.Money, name: "UnitPrice")
        .Ignored((l, v) => l with { Note = v }, Gens.Note, name: "Note");

    [Test, Property("Objective", "C19-O2")]
    public void Declared_fields_cover_equality()
    {
        // 선언한 필드를 모두 같은 값으로 맞추면 같아야 하고(빠진 필드 없음),
        // Compared 필드 하나를 바꾸면 달라져야 하고, Ignored 필드를 바꾸면 같고 해시도 같아야 합니다.
        Gens.OrderLine.Equality(Declare);
    }
    // </snippet>

    [Test, Property("Objective", "C19-O2")]
    public async Task Undeclared_field_is_detected()
    {
        var e = ShouldFail.With(() => Gens.OrderLine.Equality(f => f
            .Compared((l, v) => l with { Sku = v }, Gens.Sku, name: "Sku")
            .Compared((l, v) => l with { UnitPrice = v }, Gens.Money, name: "UnitPrice")
            .Ignored((l, v) => l with { Note = v }, Gens.Note, name: "Note")));
        await Assert.That(e.InnerException?.Message).Contains("not declared as compared or ignored");
    }

    [Test, Property("Objective", "C19-O2")]
    public async Task Ignored_field_declared_as_compared_is_detected()
    {
        var e = ShouldFail.With(() => Gens.OrderLine.Equality(f => f
            .Compared((l, v) => l with { Sku = v }, Gens.Sku, name: "Sku")
            .Compared((l, v) => l with { Quantity = v }, Gens.Quantity, name: "Quantity")
            .Compared((l, v) => l with { UnitPrice = v }, Gens.Money, name: "UnitPrice")
            .Compared((l, v) => l with { Note = v }, Gens.Note, name: "Note")));
        await Assert.That(e.InnerException?.Message).Contains("Compared field 'Note' does not affect equality");
    }

    [Test, Property("Objective", "C19-O2")]
    public async Task Missing_field_in_Equals_is_found()
    {
        // 버그: Equals가 Quantity를 보지 않으므로, Quantity를 바꿔도 같다고 답합니다.
        var e = ShouldFail.With(() => Gens.OrderLineBug1.Equality(f => f
            .Compared((l, v) => l with { Sku = v }, Gens.Sku, name: "Sku")
            .Compared((l, v) => l with { Quantity = v }, Gens.Quantity, name: "Quantity")
            .Compared((l, v) => l with { UnitPrice = v }, Gens.Money, name: "UnitPrice")
            .Ignored((l, v) => l with { Note = v }, Gens.Note, name: "Note")));
        await Assert.That(e.InnerException?.Message).Contains("Compared field 'Quantity' does not affect equality");
    }

    // <snippet id="C19-setter-trap">
    [Test, Property("Objective", "C19-O2")]
    public async Task Assignment_setter_trap()
    {
        // (e, v) => e.Previous = v 는 대입식의 값(v)을 돌려주는 람다입니다. v가 LedgerEntry라 Func<T, V, T>(함수형 세터)
        // 오버로드에 묶이고, 인스턴스 대신 v를 돌려줍니다. CsCheck가 이를 알아채고 실패합니다.
        var e = ShouldFail.With(() => Gens.LedgerEntry.Equality(f => f
            .Compared((x, v) => x.Amount = v, Gens.Money, name: "Amount")
            .Compared((x, v) => x.Previous = v, Gens.LedgerLeaf, name: "Previous")));
        await Assert.That(e.InnerException?.Message).Contains("returned the value it was given");

        // 고치기: 블록으로 쓰면 Action<T, V>(제자리 세터)에 묶입니다.
        Gens.LedgerEntry.Equality(f => f
            .Compared((x, v) => x.Amount = v, Gens.Money, name: "Amount")
            .Compared((x, v) => { x.Previous = v; }, Gens.LedgerLeaf, name: "Previous"));
    }
    // </snippet>
}
