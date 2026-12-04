using CsCheck;
using CsCheckBook.C19.Sut;

namespace CsCheckBook.C19.Exercises;

/// <summary>C19 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C19Exercises
{
    /// <summary>C19-E1: OrderLineBug1의 필드를 Compared, Ignored로 모두 선언해 Check.Equality로 Equals에서 빠진 필드를 찾으세요.</summary>
    [Test, Explicit, Property("Exercise", "C19-E1")]
    public void Missing_field()
    {
        _ = new OrderLineBug1("A", 1, new Money(1m, "KRW"), "");
        throw new NotImplementedException("과제 C19-E1을 구현하세요.");
    }

    /// <summary>C19-E2: LedgerEntry의 Previous를 (e, v) => e.Previous = v로 선언하면 왜 실패하는지 확인하고, 올바른 선언으로 고치세요.</summary>
    [Test, Explicit, Property("Exercise", "C19-E2")]
    public void Setter_overload_trap()
    {
        _ = new LedgerEntry(new Money(1m, "KRW"), null);
        throw new NotImplementedException("과제 C19-E2를 구현하세요.");
    }

    /// <summary>C19-E3: Payment(closed 계층)와 Discount(union)를 Case로 검사하고, Money.CompareTo의 순서 계약을 Sample로 검사하세요.</summary>
    [Test, Explicit, Property("Exercise", "C19-E3")]
    public void Union_equality()
    {
        _ = new Discount(new Voucher("A", 0.1m));
        throw new NotImplementedException("과제 C19-E3을 구현하세요.");
    }
}
