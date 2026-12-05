using CsCheck;
using CsCheckBook.C24.Sut;

namespace CsCheckBook.C24.Specs;

/// <summary>지갑 명세와, 요구사항이 충분한지 확인할 결함입니다.</summary>
public static class WalletSpec
{
    // <snippet id="C24-faults">
    public static Spec<WalletState> Create(bool withTwin = true)
    {
        var spec = Spec.From(Wallet.Initial)
            .Print(w => w.ToString())
            .Action("Deposit", Wallet.CanDeposit, Wallet.Deposit)
            .Action("Withdraw", Wallet.Withdraw)
            .Invariant("NO-OVERDRAFT", "잔액은 음수가 되지 않는다.", w => w.Balance >= 0)
            .Rule("DEPOSIT-ADDS", "입금하면 잔액이 1 늘어난다.", on: "Deposit", then: (b, a) => a.Balance == b.Balance + 1);

        // 퇴화 방지 짝: 모든 출금을 거절하는 지갑도 NO-OVERDRAFT는 지킵니다. 안전 요구사항마다 "해야 할 일은 한다"를 함께 둡니다.
        if (withTwin)
            spec = spec.Never("FUNDED-WITHDRAW-SUCCEEDS", "잔액이 있으면 출금은 거절되지 않는다.", on: "Withdraw",
                (b, a) => b.Balance > 0 && a.Refused);

        // 결함: 그 동작이 일어날 때마다 결과 상태를 perturb(전, 후)가 돌려준 상태로 바꿉니다. Faults가 하나씩 넣고 다시 탐색합니다.
        return spec
            .Fault("overdraft", on: "Withdraw", (b, _) => new(b.Balance - 1, false))
            .Fault("refuse everything", on: "Withdraw", (b, _) => b with { Refused = true })
            .Fault("lost deposit", on: "Deposit", (b, _) => b);
    }
    // </snippet>
}
