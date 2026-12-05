namespace CsCheckBook.C23.Sut;

/// <summary>방금 일어난 일입니다. 상태에 담아 두면 요구사항이 (전, 후) 상태만 보고도 "무엇이 일어났는지" 알 수 있습니다.</summary>
public enum VendEvent { None, Coin, Select, Dispense, Refund }

/// <summary>
/// 자판기 상태입니다. 동전은 1단위, 가격은 2, 재고는 2개로 줄였습니다. 요구사항은 금액이 아니라 순서와 횟수에 관한 것이기 때문입니다.
/// </summary>
public readonly record struct VendState(int Coins, int Stock, bool Selected, VendEvent Last)
{
    public override string ToString() => $"coins={Coins} stock={Stock} selected={(Selected ? 1 : 0)} last={Last}";
}

/// <summary>자판기 동작입니다. 각 동작은 가능 조건(Can…)과 결과(…) 쌍이고, 버그 변형은 그중 일부를 바꿉니다.</summary>
public class VendingMachine
{
    public const int Price = 2;
    public const int Capacity = 2;

    public static readonly VendState Initial = new(0, Capacity, false, VendEvent.None);

    public virtual bool CanInsert(VendState s) => !s.Selected && s.Coins < Price;
    public virtual VendState Insert(VendState s) => s with { Coins = s.Coins + 1, Last = VendEvent.Coin };

    public virtual bool CanSelect(VendState s) => !s.Selected && s.Coins >= Price && s.Stock > 0;
    public virtual VendState Select(VendState s) => s with { Selected = true, Last = VendEvent.Select };

    public virtual bool CanDispense(VendState s) => s.Selected;
    public virtual VendState Dispense(VendState s) => s with { Coins = s.Coins - Price, Stock = s.Stock - 1, Selected = false, Last = VendEvent.Dispense };

    public virtual bool CanRefund(VendState s) => !s.Selected && s.Coins > 0;
    public virtual VendState Refund(VendState s) => s with { Coins = 0, Last = VendEvent.Refund };
}

/// <summary>버그: 상품을 고른 뒤에도 환불을 받아 주고 선택은 그대로 둡니다. 돈을 돌려받고 상품도 받습니다.</summary>
public sealed class VendingMachineBug1 : VendingMachine
{
    public override bool CanRefund(VendState s) => s.Coins > 0;
}

/// <summary>버그: 상품을 고른 뒤 동전을 더 넣으면 받아 주고 선택을 풀어 버립니다.</summary>
public sealed class VendingMachineBug2 : VendingMachine
{
    public override bool CanInsert(VendState s) => s.Selected || s.Coins < Price;
    public override VendState Insert(VendState s) => s with { Coins = s.Coins + 1, Selected = false, Last = VendEvent.Coin };
}
