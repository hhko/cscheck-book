using CsCheck;
using CsCheckBook.C18.Sut;

namespace CsCheckBook.C18.Exercises;

/// <summary>C18 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C18Exercises
{
    /// <summary>
    /// C18-E1: 고정 시드 견적 목록(Examples.Quotes.Fixed)에 대한 PricingEngine.Price 결과를 Check.Hash로 고정하세요.
    /// Single(predicate)로 반올림이 결과에 영향을 주는 견적 하나를 찾아 시드로 고정하는 것도 해 보세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C18-E1")]
    public void Pin_pricing_engine()
    {
        _ = PricingEngine.Price(new Quote(1, 1m, 0m, 0m));
        throw new NotImplementedException("과제 C18-E1을 구현하세요.");
    }

    /// <summary>C18-E2: E1의 해시로 PricingEngineBug1을 검사해 리팩터링 버그를 찾고, HashStream으로 직렬화 결과도 비교하세요.</summary>
    [Test, Explicit, Property("Exercise", "C18-E2")]
    public void Refactoring_regression()
    {
        _ = PricingEngineBug1.Price(new Quote(1, 1m, 0m, 0m));
        throw new NotImplementedException("과제 C18-E2를 구현하세요.");
    }
}
