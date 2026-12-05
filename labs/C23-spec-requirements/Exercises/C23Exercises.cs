using CsCheck;
using CsCheckBook.C23.Sut;

namespace CsCheckBook.C23.Exercises;

/// <summary>C23 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C23Exercises
{
    /// <summary>
    /// C23-E1: VendingMachine으로 명세를 만들고 순서에 관한 요구사항 두 개를 쓰세요.
    /// "상품을 고르면 바로 다음에 상품이 나온다"(Response), "동전을 넣은 뒤에만 고를 수 있다"(Precedes).
    /// 전수 탐색으로 증명하고 상태, 전이 수를 고정하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C23-E1")]
    public void Vending_requirements()
    {
        _ = VendingMachine.Initial;
        throw new NotImplementedException("과제 C23-E1을 구현하세요.");
    }

    /// <summary>
    /// C23-E2: 재시도 정책을 명세로 옮기세요. 요청은 실패하거나 성공하고, 실패하면 최대 두 번 다시 보냅니다(처음 포함 세 번).
    /// 시계(Tick)는 언제나 흐르므로 상태 공간이 닫히지 않습니다. Boundary로 경계를 정하고 AtMost로 보내는 횟수를 증명하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C23-E2")]
    public void Retry_policy()
    {
        throw new NotImplementedException("과제 C23-E2를 구현하세요.");
    }

    /// <summary>
    /// C23-E3: VendingMachineBug2(고른 뒤 동전을 넣으면 선택이 풀림)를 Specs/VendingSpec.Create로 탐색하세요.
    /// 위반을 예외로 받아 어떤 요구사항인지 확인하고, Exhaustive(out violation)로 몇 번째 단계에서 어떤 동작이 위반했는지 분석하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C23-E3")]
    public void Analyze_violation()
    {
        _ = new VendingMachineBug2();
        throw new NotImplementedException("과제 C23-E3을 구현하세요.");
    }
}
