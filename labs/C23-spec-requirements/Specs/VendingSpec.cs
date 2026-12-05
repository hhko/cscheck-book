using CsCheck;
using CsCheckBook.C23.Sut;

namespace CsCheckBook.C23.Specs;

/// <summary>자판기 요구사항입니다. 상태 하나가 아니라 전이의 순서와 횟수에 관한 요구를 씁니다.</summary>
public static class VendingSpec
{
    static bool Is(VendState s, VendEvent e) => s.Last == e;

    // <snippet id="C23-requirements">
    public static Spec<VendState> Create(VendingMachine machine)
        => Spec.From(VendingMachine.Initial)
        .Print(s => s.ToString())
        .Action("Insert", machine.CanInsert, machine.Insert)
        .Action("Select", machine.CanSelect, machine.Select)
        .Action("Dispense", machine.CanDispense, machine.Dispense)
        .Action("Refund", machine.CanRefund, machine.Refund)

        // 같은 단계에서 둘 이상이 위반되면 먼저 선언한 요구사항이 보고됩니다.
        // 상태 필드로 쓰는 요구사항: 선택 여부는 상태에 있으므로 Never 하나로 됩니다.
        .Never("NO-COIN-WHILE-SELECTED", "상품을 고른 뒤 나오기 전에는 동전을 받지 않는다.",
            (b, a) => b.Selected && Is(a, VendEvent.Coin))
        .Rule("DISPENSE-IS-PAID", "상품은 가격만큼 동전이 있을 때만 나온다.", on: "Dispense",
            then: (b, _) => b.Coins >= VendingMachine.Price)

        // Response: 계기(trigger)가 일어나면 다음 within 단계 안에 응답이 와야 합니다. 같은 단계는 세지 않습니다.
        .Response("SELECT-THEN-DISPENSE", "상품을 고르면 바로 다음에 상품이 나온다.",
            trigger: (_, a) => Is(a, VendEvent.Select), response: (_, a) => Is(a, VendEvent.Dispense), within: 1)

        // Precedes: second는 first가 그 전(또는 같은 단계)에 한 번이라도 있었을 때만 허용됩니다.
        .Precedes("PAY-BEFORE-DISPENSE", "동전을 넣기 전에는 상품이 나오지 않는다.",
            first: (_, a) => Is(a, VendEvent.Coin), second: (_, a) => Is(a, VendEvent.Dispense))

        // NeverAfter: after가 한 번 일어나면 그 뒤로는 never가 일어나면 안 됩니다.
        .NeverAfter("SOLD-OUT-STAYS-SOLD-OUT", "다 팔린 뒤에는 상품이 나오지 않는다.",
            after: (b, a) => b.Stock > 0 && a.Stock == 0, never: (_, a) => Is(a, VendEvent.Dispense))

        // AtMost: 한 실행에서 최대 times번. 횟수가 탐색 상태에 들어가므로 표본이 아니라 증명입니다.
        .AtMost("AT-MOST-CAPACITY", "한 번 채운 재고보다 많이 팔지 않는다.", VendingMachine.Capacity,
            (_, a) => Is(a, VendEvent.Dispense));
    // </snippet>
}
