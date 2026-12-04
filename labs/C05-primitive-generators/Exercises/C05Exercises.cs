using CsCheck;
using CsCheckBook.C05.Sut;

namespace CsCheckBook.C05.Exercises;

/// <summary>C05 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C05Exercises
{
    /// <summary>
    /// C05-E1: Percent.TryOf의 입력 생성기를 만드세요. 보통 값(Gen.Double[-1e6, 1e6])에 특수값(Gen.Double.Special)을 섞고,
    /// 생성한 입력 중 NaN, 무한대가 실제로 나오는지 확인한 뒤 "성공하면 결과는 유한" 속성을 검사하세요.
    /// 힌트: Gen.OneOf 또는 Gen.Frequency는 C07에서 다룹니다. 여기서는 Gen.Bool로 둘 중 하나를 고르세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C05-E1")]
    public void Percent_inputs_mix_normal_and_special_values()
    {
        _ = Percent.TryOf(1, 2, out _);
        throw new NotImplementedException("과제 C05-E1을 구현하세요.");
    }

    /// <summary>C05-E2: Gen.Double.Special로 PercentBug1의 반례를 찾으세요.</summary>
    [Test, Explicit, Property("Exercise", "C05-E2")]
    public void Special_values_break_the_percent_bug()
    {
        _ = PercentBug1.TryOf(1, 2, out _);
        throw new NotImplementedException("과제 C05-E2를 구현하세요.");
    }

    /// <summary>
    /// C05-E3: DateRangeBug1.YearsBetween의 반례를 날짜 생성기로 찾으세요.
    /// 규칙: n = YearsBetween(from, to)이면 from.AddYears(n) &lt;= to &lt; from.AddYears(n + 1).
    /// 힌트: 무작위 날짜로는 반례가 드뭅니다. 어떤 날짜에서 문제가 생길지 생각해 생성기를 좁히세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C05-E3")]
    public void Date_generator_finds_the_leap_year_bug()
    {
        _ = DateRangeBug1.YearsBetween(default, default);
        throw new NotImplementedException("과제 C05-E3을 구현하세요.");
    }
}
