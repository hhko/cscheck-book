namespace CsCheckBook.C24.Sut;

/// <summary>지갑 상태입니다. Refused는 방금 출금이 거절됐는지입니다. 금액은 1단위, 한도는 2로 줄였습니다.</summary>
public readonly record struct WalletState(int Balance, bool Refused)
{
    public override string ToString() => $"balance={Balance} refused={(Refused ? 1 : 0)}";
}

/// <summary>입금과 출금만 있는 지갑입니다. 출금은 언제나 할 수 있고, 잔액이 없으면 거절합니다.</summary>
public static class Wallet
{
    public const int Limit = 2;

    public static readonly WalletState Initial = new(0, false);

    public static bool CanDeposit(WalletState w) => w.Balance < Limit;
    public static WalletState Deposit(WalletState w) => new(w.Balance + 1, false);

    public static WalletState Withdraw(WalletState w) => w.Balance > 0 ? new(w.Balance - 1, false) : w with { Refused = true };
}
