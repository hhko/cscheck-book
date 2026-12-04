namespace CsCheckBook.C07.Sut;

/// <summary>
/// 배송비(원): 주문 금액 50,000원 이상은 무료. 그 밖에는 무게로 정합니다.
/// 2,000g 이하 3,000원, 5,000g 이하 5,000원, 그보다 무거우면 8,000원입니다(경계는 아래 구간에 포함).
/// </summary>
public static class ShippingFee
{
    public const int FreeFrom = 50_000;

    public static int Of(int grams, int amount) => amount >= FreeFrom ? 0 : grams switch
    {
        <= 2_000 => 3_000,
        <= 5_000 => 5_000,
        _ => 8_000,
    };
}

/// <summary>무게 구간 경계를 위 구간에 넣습니다(2,000g이 5,000원).</summary>
public static class ShippingFeeBug1
{
    public static int Of(int grams, int amount) => amount >= ShippingFee.FreeFrom ? 0 : grams switch
    {
        < 2_000 => 3_000,
        < 5_000 => 5_000,
        _ => 8_000,
    };
}
