using CsCheck;
using CsCheckBook.C10.Sut;

namespace CsCheckBook.C10.Exercises;

/// <summary>C10 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C10Exercises
{
    /// <summary>
    /// C10-E1: 문자열 생성기 Gen.String[0, 8]을 classify로 길이로 분류하세요("empty", "short"(1~3), "long"(4~8)).
    /// 표를 출력하고, 각 라벨이 실제로 나왔는지 확인하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C10-E1")]
    public void Classify_a_string_generator()
    {
        throw new NotImplementedException("과제 C10-E1을 구현하세요.");
    }

    /// <summary>C10-E2: Gen.Bool이 true와 false를 반반 내는지 Check.ChiSquared로 검정하세요.</summary>
    [Test, Explicit, Property("Exercise", "C10-E2")]
    public void Bool_generator_is_fair()
    {
        throw new NotImplementedException("과제 C10-E2를 구현하세요.");
    }

    /// <summary>
    /// C10-E3: ReservoirSamplerBug1.Sample을 여러 번 돌려 원소별로 뽑힌 횟수를 세고,
    /// 카이제곱 검정으로 편향을 찾으세요. 정상 구현(ReservoirSampler.Sample)은 같은 검정을 통과해야 합니다.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C10-E3")]
    public void Chi_squared_finds_the_reservoir_bias()
    {
        _ = ReservoirSamplerBug1.Sample([1, 2, 3], 2, new Random(1));
        throw new NotImplementedException("과제 C10-E3을 구현하세요.");
    }
}
