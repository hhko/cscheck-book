using CsCheck;

namespace CsCheckBook.C09.Examples;

[Property("Chapter", "C09")]
public class DomainGeneratorExamples
{
    [Test, Property("Objective", "C09-O1")]
    public void Composed_generator_always_meets_the_constraints()
    {
        // 거르지 않았는데도 제약이 항상 성립합니다.
        DomainGen.Portfolio.Sample(p =>
            p.Positions.Select(x => x.Instrument.Ticker).Distinct().Count() == p.Positions.Length
            && p.Positions.All(x => x.Quantity > 0 && x.Price > 0 && decimal.Round(x.Price, 2) == x.Price));
    }

    // <snippet id="C09-reuse-domain-gen">
    [Test, Property("Objective", "C09-O1"), Property("Practice", "BP-005")]
    public void One_domain_generator_serves_many_properties()
    {
        // 같은 생성기를 여러 속성에서 재사용합니다. 분포와 제약이 한 곳에서 관리됩니다.
        DomainGen.Portfolio.Sample(p => p.TotalValue == p.Positions.Sum(x => x.Quantity * x.Price));
        DomainGen.Portfolio.Sample(p => p.TotalValue >= 0);
        DomainGen.Portfolio.Sample(p => new Portfolio([.. p.Positions.Reverse()]).TotalValue == p.TotalValue);
    }
    // </snippet>
}
