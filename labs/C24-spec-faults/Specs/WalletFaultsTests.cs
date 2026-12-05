using CsCheck;
using CsCheckBook.C24.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C24.Specs;

public class WalletFaultsTests
{
    // <snippet id="C24-caught-by">
    [Test, Property("Objective", "C24-O1"), Property("Practice", "BP-013")]
    public void Every_fault_is_caught_by_the_expected_requirement()
    {
        // 결함마다 전수 탐색을 한 번씩 합니다. 잡은 요구사항까지 고정하면, 결함이나 요구사항이 생각과 다를 때 드러납니다.
        var report = WalletSpec.Create().Faults();
        SpecAssert.CaughtBy(report,
            ("overdraft", "NO-OVERDRAFT"),
            ("refuse everything", "FUNDED-WITHDRAW-SUCCEEDS"),
            ("lost deposit", "DEPOSIT-ADDS"));
    }
    // </snippet>

    [Test, Property("Objective", "C24-O1"), Property("Objective", "C24-O2")]
    public async Task SampleFaults_walks_instead_of_proving()
    {
        // 표본 탐색 판: 상태 공간이 커서 전수 탐색이 안 될 때 씁니다.
        var sampled = WalletSpec.Create().SampleFaults(iter: 200, threads: 1);
        await Assert.That(sampled.Uncaught).IsEmpty();

        // 경로가 짧으면 결함이 적용될 전이를 만나지 못합니다. "잔액이 있을 때 출금"은 두 단계가 필요하므로 한 단계 경로로는 못 찾습니다.
        // NotFound는 "없다"가 아니라 "못 봤다"입니다.
        var shallow = WalletSpec.Create().SampleFaults(maxSteps: 1, iter: 200, threads: 1, throwOnUncaught: false);
        var refuse = shallow.Results.Single(r => r.Fault == "refuse everything");
        await Assert.That(refuse.Outcome).IsEqualTo(FaultOutcome.NotFound);
        await Assert.That(refuse.CaughtBy).IsNull();
        await Assert.That(shallow.Uncaught).Contains("refuse everything");
    }

    // <snippet id="C24-outcomes">
    [Test, Property("Objective", "C24-O2")]
    public async Task Reading_the_results()
    {
        var report = WalletSpec.Create().Faults();
        Out.WriteLine(report.ToString());

        // Results: 선언 순서대로 결함마다 한 줄. Steps는 가장 짧은 반례의 길이입니다.
        await Assert.That(report.Results.Select(r => r.Fault)).IsEquivalentTo(["overdraft", "refuse everything", "lost deposit"]);
        await Assert.That(report.Results.All(r => r.Outcome == FaultOutcome.Caught)).IsTrue();
        await Assert.That(report.Results.Select(r => r.Steps)).IsEquivalentTo([1, 2, 1]);
        await Assert.That(report.CaughtBy("overdraft")).IsEqualTo("NO-OVERDRAFT");
        await Assert.That(report.Uncaught).IsEmpty();
        await Assert.That(report.Inconclusive).IsEmpty();
        await Assert.That(report.Unexercised).IsEmpty();
        await Assert.That(report.ToString()).Contains("refuse everything");

        // 선언하지 않은 이름을 물으면 예외입니다. 이름을 바꾸고 표를 안 고치면 조용히 넘어가지 않습니다.
        await Assert.That(() => report.CaughtBy("no such fault")).Throws<Exception>();
    }
    // </snippet>

    [Test, Property("Objective", "C24-O2")]
    public async Task Unexercised_lists_requirements_no_fault_targets()
    {
        // 어떤 결함도 겨누지 않는 요구사항은 정말 무언가를 검사하는지 알 수 없습니다. 써 볼 결함의 할 일 목록입니다.
        var report = WalletSpec.Create()
            .Invariant("AT-MOST-LIMIT", "잔액은 한도를 넘지 않는다.", w => w.Balance <= Wallet.Limit)
            .Faults();
        await Assert.That(report.Unexercised).Contains("AT-MOST-LIMIT");
    }

    [Test, Property("Objective", "C24-O2")]
    public async Task Inconclusive_when_the_search_gives_up()
    {
        // 탐색이 닫히기 전에 멈추면 결함을 잡을 수 있는지 모릅니다. 예외 대신 Inconclusive로 남습니다.
        var report = WalletSpec.Create(withTwin: false).Faults(maxStates: 1, throwOnUncaught: false);
        var refuse = report.Results.Single(r => r.Fault == "refuse everything");
        await Assert.That(refuse.Outcome).IsEqualTo(FaultOutcome.Inconclusive);
        await Assert.That(report.Inconclusive).Contains("refuse everything");
    }

    // <snippet id="C24-anti-degeneracy">
    [Test, Property("Objective", "C24-O3"), Property("Practice", "BP-013")]
    public async Task Safety_needs_its_anti_degenerate_twin()
    {
        // 짝이 없으면: 모든 출금을 거절하는 지갑도 증명을 통과합니다. 아무것도 하지 않는 시스템은 언제나 안전합니다.
        var refuseAll = Spec.From(Wallet.Initial)
            .Action("Deposit", Wallet.CanDeposit, Wallet.Deposit)
            .Action("Withdraw", w => w with { Refused = true })
            .Invariant("NO-OVERDRAFT", "잔액은 음수가 되지 않는다.", w => w.Balance >= 0)
            .Exhaustive();
        await Assert.That(refuseAll.Closed).IsTrue();

        // Faults가 이 빈틈을 보여 줍니다. "refuse everything"을 잡는 요구사항이 없습니다(NotDetected: 닫힌 탐색이 증명한 "못 잡음").
        var withoutTwin = WalletSpec.Create(withTwin: false).Faults(throwOnUncaught: false);
        await Assert.That(withoutTwin.Results.Single(r => r.Fault == "refuse everything").Outcome).IsEqualTo(FaultOutcome.NotDetected);
        await Assert.That(withoutTwin.Uncaught).IsEquivalentTo(["refuse everything"]);

        // 짝을 넣으면 같은 결함을 두 단계 만에 잡습니다.
        var withTwin = WalletSpec.Create().Faults();
        await Assert.That(withTwin.CaughtBy("refuse everything")).IsEqualTo("FUNDED-WITHDRAW-SUCCEEDS");
    }
    // </snippet>
}
