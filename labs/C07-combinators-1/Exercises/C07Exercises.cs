using CsCheck;
using CsCheckBook.C07.Sut;

namespace CsCheckBook.C07.Exercises;

/// <summary>C07 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C07Exercises
{
    /// <summary>
    /// C07-E1: 배송비의 단조성을 속성으로 쓰세요. 무거우면 배송비가 같거나 비싸고, 주문 금액이 크면 같거나 쌉니다.
    /// 힌트: Select로 정렬된 쌍(가벼운 쪽, 무거운 쪽)을 만드세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C07-E1")]
    public void Shipping_fee_is_monotone()
    {
        _ = ShippingFee.Of(0, 0);
        throw new NotImplementedException("과제 C07-E1을 구현하세요.");
    }

    /// <summary>C07-E2: OneOf로 구간 경계값을 섞은 무게 생성기를 만들어 ShippingFeeBug1의 반례를 찾으세요.</summary>
    [Test, Explicit, Property("Exercise", "C07-E2")]
    public void Boundary_values_break_the_fee_bug()
    {
        _ = ShippingFeeBug1.Of(0, 0);
        throw new NotImplementedException("과제 C07-E2를 구현하세요.");
    }

    /// <summary>
    /// C07-E3: Gen.Int[1, 1000].Where(i => i % 7 == 0)과 같은 값을 내는 생성기를 Where 없이 Select로 만드세요.
    /// 두 생성기가 같은 값 집합(7의 배수, 7~994)을 내는지 확인하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C07-E3")]
    public void Multiples_of_seven_without_Where()
    {
        throw new NotImplementedException("과제 C07-E3을 구현하세요.");
    }
}
