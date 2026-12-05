using CsCheck;
using CsCheckBook.C23.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C23.Specs;

public class VendingSpecTests
{
    [Test, Property("Objective", "C23-O1")]
    public void Order_and_count_requirements_are_proved()
    {
        // Response의 마감, Precedes와 NeverAfter의 기록, AtMost의 횟수가 탐색 상태에 들어가므로, 닫히면 표본이 아니라 증명입니다.
        var report = VendingSpec.Create(new VendingMachine()).Exhaustive();
        SpecAssert.ClosedWith(report, states: 14, transitions: 19);
        SpecAssert.AllTriggeredAndFired(report);
    }

    [Test, Property("Objective", "C23-O1")]
    public async Task Response_counts_from_the_next_step()
    {
        // "환불하면 동전함이 빈다"는 환불 단계에서 바로 참이 됩니다. 하지만 Response는 계기의 "다음" 단계부터 응답을 찾으므로,
        // 다음 단계에 동전을 넣으면 의무를 못 채운 것으로 봅니다. 같은 단계에서 일어나는 일은 Rule로 씁니다.
        static Spec<VendState> Coins() => Spec.From(VendingMachine.Initial)
            .Action("Insert", s => s.Coins < 2, s => s with { Coins = s.Coins + 1, Last = VendEvent.Coin })
            .Action("Refund", s => s.Coins > 0, s => s with { Coins = 0, Last = VendEvent.Refund });

        Coins().Response("REFUND-EMPTIES", "환불하면 동전함이 빈다.",
                trigger: (_, a) => a.Last == VendEvent.Refund, response: (_, a) => a.Coins == 0, within: 1)
            .Exhaustive(out var asResponse);
        await Assert.That(asResponse!.Id).IsEqualTo("REFUND-EMPTIES");
        await Assert.That(asResponse.Detail).Contains("no response within 1");

        Coins().Rule("REFUND-EMPTIES", "환불하면 동전함이 빈다.", on: "Refund", then: (_, a) => a.Coins == 0)
            .Exhaustive(out var asRule);
        await Assert.That(asRule).IsNull();
    }

    // <snippet id="C23-until-trap">
    [Test, Property("Objective", "C23-O1")]
    public async Task Until_closes_its_scope_before_never_looks()
    {
        // 버그 2: 고른 뒤 동전을 넣으면 받아 주고 선택을 풉니다.
        var buggy = new VendingMachineBug2();

        // until로 쓴 요구사항: "고른 뒤(after)부터 선택이 풀릴 때(until)까지 동전을 받지 않는다."
        // 버그 단계는 동전을 받으면서(never) 선택을 풉니다(until). 범위를 닫는 단계는 범위 밖이라 위반이 아닙니다.
        Spec.From(VendingMachine.Initial)
            .Action("Insert", buggy.CanInsert, buggy.Insert)
            .Action("Select", buggy.CanSelect, buggy.Select)
            .Action("Dispense", buggy.CanDispense, buggy.Dispense)
            .Action("Refund", buggy.CanRefund, buggy.Refund)
            .NeverAfter("NO-COIN-AFTER-SELECT", "상품을 고른 뒤 나오기 전에는 동전을 받지 않는다.",
                after: (_, a) => a.Last == VendEvent.Select, never: (_, a) => a.Last == VendEvent.Coin, until: (_, a) => !a.Selected)
            .Exhaustive(out var withUntil);
        await Assert.That(withUntil).IsNull();

        // 같은 요구를 상태 필드(Selected)로 쓰면 범위가 스스로 닫히지 않아 잡힙니다.
        VendingSpec.Create(buggy).Exhaustive(out var withField);
        await Assert.That(withField!.Id).IsEqualTo("NO-COIN-WHILE-SELECTED");
    }
    // </snippet>

    // <snippet id="C23-over-trap">
    [Test, Property("Objective", "C23-O1")]
    public async Task Over_gives_each_subject_its_own_count()
    {
        // 키 A, B마다 재시도를 두 번까지 하는 정책입니다. 정책 자체는 맞습니다.
        var policy = Spec.From((A: 0, B: 0))
            .Action("RetryA", s => s.A < 2, s => s with { A = s.A + 1 })
            .Action("RetryB", s => s.B < 2, s => s with { B = s.B + 1 });

        // over 없이 쓰면 횟수 하나를 두 키가 나눠 씁니다. A 두 번, B 한 번이면 세 번째라서 맞는 정책을 틀렸다고 합니다.
        policy.AtMost("AT-MOST-TWO-RETRIES", "키마다 재시도는 두 번까지다.", 2, (b, a) => a.A > b.A || a.B > b.B)
            .Exhaustive(out var shared);
        await Assert.That(shared!.Id).IsEqualTo("AT-MOST-TWO-RETRIES");

        // over로 주체마다 따로 셉니다. 보고서의 id는 "AT-MOST-TWO-RETRIES[A]"처럼 주체가 붙습니다.
        var perKey = Spec.From((A: 0, B: 0))
            .Action("RetryA", s => s.A < 2, s => s with { A = s.A + 1 })
            .Action("RetryB", s => s.B < 2, s => s with { B = s.B + 1 })
            .AtMost("AT-MOST-TWO-RETRIES", "키마다 재시도는 두 번까지다.", ["A", "B"], 2,
                (b, a, key) => key == "A" ? a.A > b.A : a.B > b.B)
            .Exhaustive(out var separate);
        await Assert.That(separate).IsNull();
        await Assert.That(perKey.Closed).IsTrue();
    }
    // </snippet>

    // <snippet id="C23-violation">
    [Test, Property("Objective", "C23-O2")]
    public async Task Violation_says_which_requirement_where_and_how()
    {
        // 버그 1: 고른 뒤에도 환불을 받아 줍니다. 위반을 예외 대신 값으로 받아 하나씩 읽습니다.
        VendingSpec.Create(new VendingMachineBug1()).Exhaustive(out var v);

        await Assert.That(v!.Id).IsEqualTo("SELECT-THEN-DISPENSE");
        await Assert.That(v.Quote).IsEqualTo("상품을 고르면 바로 다음에 상품이 나온다.");
        await Assert.That(v.Detail).IsEqualTo("triggered but no response within 1 steps");

        // 가장 짧은 경로와 위반 단계(0부터 셈). 고른 바로 다음 단계가 상품이 아니라 환불입니다.
        await Assert.That(v.Trace.Steps.Select(s => s.Action)).IsEquivalentTo(["Insert", "Insert", "Select", "Refund"]);
        await Assert.That(v.StepIndex).IsEqualTo(3);
        await Assert.That(v.Trace.Steps[v.StepIndex].After.Selected).IsTrue();

        // ToString은 요구사항, 인용, 트레이스를 보여 주고 위반 단계에 >>, 의무가 생긴 단계에 "raised here"를 붙입니다.
        var text = v.ToString();
        Out.WriteLine(text);
        await Assert.That(text).Contains("Requirement: SELECT-THEN-DISPENSE");
        await Assert.That(text).Contains(" >> ");
        await Assert.That(text).Contains("raised here");
    }
    // </snippet>

    [Test, Property("Objective", "C23-O3")]
    public async Task Sample_walks_random_traces()
    {
        // 표본 탐색은 상태를 기억하지 않고 무작위 경로를 걷습니다. 증명은 아니지만 상태 공간이 커도 씁니다.
        var report = VendingSpec.Create(new VendingMachine()).Sample(iter: 200, threads: 1);
        Out.WriteLine(report.ToString());
        await Assert.That(report.Closed).IsFalse();
        await Assert.That(report.TracesWalked).IsEqualTo(200L);
        await Assert.That(report.StepsWalked).IsBetween(200L, 200L * 24);
        await Assert.That(report.DeadlockTraces).IsEqualTo(0L);

        // 환불이 없는 자판기는 동전 두 개를 넣고 재고가 없으면 할 일이 없습니다. 표본 탐색은 그런 경로 수를 셉니다.
        var stuck = Spec.From(VendingMachine.Initial)
            .Action("Insert", s => !s.Selected && s.Coins < 2, s => s with { Coins = s.Coins + 1, Last = VendEvent.Coin })
            .Action("Select", s => !s.Selected && s.Coins >= 2 && s.Stock > 0, s => s with { Selected = true, Last = VendEvent.Select })
            .Action("Dispense", s => s.Selected, s => s with { Coins = s.Coins - 2, Stock = s.Stock - 1, Selected = false, Last = VendEvent.Dispense })
            .Sample(iter: 200, threads: 1);
        await Assert.That(stuck.DeadlockTraces).IsGreaterThan(0L);
    }

    // <snippet id="C23-boundary">
    [Test, Property("Objective", "C23-O3")]
    public async Task Boundary_scopes_an_unbounded_model()
    {
        // 매출 누계는 끝없이 커지므로 상태 공간이 닫히지 않습니다.
        static Spec<(int Sold, int Coins)> Till() => Spec.From((Sold: 0, Coins: 0))
            .Action("Insert", s => s.Coins < 2, s => s with { Coins = s.Coins + 1 })
            .Action("Sell", s => s.Coins == 2, s => (s.Sold + 1, 0))
            .Invariant("COINS-BELOW-THREE", "동전함에는 두 개까지만 있다.", s => s.Coins <= 2);

        var unbounded = Till().Exhaustive(maxStates: 100);
        await Assert.That(unbounded.Closed).IsFalse();
        await Assert.That(unbounded.Note).StartsWith("gave up");

        // Boundary로 탐색할 영역을 정하면 닫히고, 결론은 "경계를 넘지 않는 한 위반이 없다"로 좁아집니다.
        var bounded = Till().Boundary(s => s.Sold < 3).Exhaustive();
        Out.WriteLine(bounded.ToString());
        await Assert.That(bounded.Closed).IsTrue();
        await Assert.That(bounded.Pruned).IsGreaterThan(0);
    }
    // </snippet>

    /// <summary>Equals가 Flag를 보지 않습니다. Flag만 다른 두 상태가 하나로 합쳐집니다.</summary>
    readonly record struct Coarse(int Step, bool Flag)
    {
        public bool Equals(Coarse other) => Step == other.Step;
        public override int GetHashCode() => Step;
    }

    // <snippet id="C23-coarse-equality">
    [Test, Property("Objective", "C23-O4")]
    public async Task Too_coarse_equality_hides_a_violation()
    {
        // Flag가 켜진 상태는 이미 본 상태(Flag가 꺼진 같은 Step)로 여겨져 펼쳐지지 않습니다. 그 뒤의 위반은 아무도 보지 못합니다.
        Spec.From(new Coarse(0, false))
            .Action("Step", s => s.Step < 2, s => s with { Step = s.Step + 1 })
            .Action("Arm", s => !s.Flag, s => s with { Flag = true })
            .Action("Fire", s => s.Flag && s.Step == 2, s => s with { Step = 9 })
            .Invariant("NEVER-NINE", "Step은 9가 되지 않는다.", s => s.Step != 9)
            .Exhaustive(out var coarse);
        await Assert.That(coarse).IsNull();

        // 컴파일러가 만든 동등성(모든 필드 비교)이면 같은 모델에서 위반을 찾습니다.
        Spec.From((Step: 0, Flag: false))
            .Action("Step", s => s.Step < 2, s => s with { Step = s.Step + 1 })
            .Action("Arm", s => !s.Flag, s => s with { Flag = true })
            .Action("Fire", s => s.Flag && s.Step == 2, s => s with { Step = 9 })
            .Invariant("NEVER-NINE", "Step은 9가 되지 않는다.", s => s.Step != 9)
            .Exhaustive(out var exact);
        await Assert.That(exact!.Id).IsEqualTo("NEVER-NINE");
    }
    // </snippet>

    /// <summary>두 고객을 바꿔도 같은 상태로 보는 대칭 동등성입니다.</summary>
    readonly record struct Clients(int One, int Two)
    {
        public bool Equals(Clients other) => (One == other.One && Two == other.Two) || (One == other.Two && Two == other.One);
        public override int GetHashCode() => Math.Min(One, Two) * 31 + Math.Max(One, Two);
    }

    // <snippet id="C23-symmetry">
    [Test, Property("Objective", "C23-O4")]
    public async Task Symmetry_needs_a_symmetric_model()
    {
        // 대칭 축소는 바꿔도 되는 주체를 하나로 봐서 상태를 줄입니다. 모델과 요구사항이 모두 대칭일 때만 맞습니다.
        static Spec<Clients> Model(bool oneHasOverdraft)
        {
            var spec = Spec.From(new Clients(0, 0))
                .Action("UseTwo", s => s.Two < 2, s => s with { Two = s.Two + 1 })
                .Action("UseOne", s => s.One < 2, s => s with { One = s.One + 1 });
            if (oneHasOverdraft) spec = spec.Action("Overdraft", s => s.One == 2 && s.Two == 0, s => s with { One = 9 });
            return spec.Invariant("LIMIT", "누구도 한도 2를 넘지 않는다.", s => s.One <= 2 && s.Two <= 2);
        }

        // 대칭인 모델: 축소해도 결론이 같고 상태만 줄어듭니다.
        var reduced = Model(oneHasOverdraft: false).Exhaustive();
        await Assert.That(reduced.Closed).IsTrue();
        await Assert.That(reduced.States).IsLessThan(9);

        // 고객 One에게만 있는 동작(Overdraft)이 생기면 모델이 대칭이 아닙니다. (2, 0)은 먼저 만난 (0, 2)와 같다고 여겨져
        // 펼쳐지지 않으므로, 위반이 있는데도 탐색은 조용히 통과합니다.
        Model(oneHasOverdraft: true).Exhaustive(out var hidden);
        await Assert.That(hidden).IsNull();

        // 같은 모델을 모든 필드를 비교하는 동등성으로 탐색하면 (2, 0)에 가서 위반을 찾습니다.
        Spec.From((One: 0, Two: 0))
            .Action("UseTwo", s => s.Two < 2, s => s with { Two = s.Two + 1 })
            .Action("UseOne", s => s.One < 2, s => s with { One = s.One + 1 })
            .Action("Overdraft", s => s.One == 2 && s.Two == 0, s => s with { One = 9 })
            .Invariant("LIMIT", "누구도 한도 2를 넘지 않는다.", s => s.One <= 2 && s.Two <= 2)
            .Exhaustive(out var found);
        await Assert.That(found!.Id).IsEqualTo("LIMIT");
    }
    // </snippet>
}
