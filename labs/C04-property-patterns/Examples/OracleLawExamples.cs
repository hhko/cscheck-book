using CsCheck;
using CsCheckBook.C04.Sut;

namespace CsCheckBook.C04.Examples;

/// <summary>오라클, 귀납, 대수 법칙 패턴과 부동소수점 근사 비교입니다.</summary>
[Property("Chapter", "C04")]
public class OracleLawExamples
{
    // <snippet id="C04-oracle">
    [Test, Property("Objective", "C04-O2")]
    public void Insertion_sort_matches_the_framework_sort()
    {
        // 오라클: 느리지만 믿을 수 있는 다른 구현(여기서는 LINQ Order)과 결과가 같아야 합니다.
        Gen.Int.Array.Sample(a => Sorting.InsertionSort(a).SequenceEqual(a.Order()));
    }
    // </snippet>

    [Test, Property("Objective", "C04-O2")]
    public void Varint_grows_one_byte_per_seven_bits()
    {
        // 귀납: n을 7비트 왼쪽으로 밀면 인코딩이 정확히 1바이트 길어집니다(밀어도 넘치지 않는 범위에서).
        Gen.Long[1, (1L << 56) - 1].Sample(n =>
            Varint.Encode((ulong)n << 7).Length == Varint.Encode((ulong)n).Length + 1);
    }

    // <snippet id="C04-algebraic-laws">
    [Test, Property("Objective", "C04-O2")]
    public void Integer_addition_is_commutative_and_associative()
    {
        // 대수 법칙: 정수 덧셈은 넘쳐도(되돌아도) 교환, 결합 법칙이 성립합니다.
        Gen.Select(Gen.Long, Gen.Long, Gen.Long).Sample((a, b, c) =>
            unchecked(a + b == b + a && (a + b) + c == a + (b + c)));
    }

    [Test, Property("Objective", "C04-O2")]
    public void Double_addition_is_only_approximately_associative()
    {
        // 부동소수점 덧셈은 결합 법칙이 정확히 성립하지 않으므로 상대, 절대 오차로 근사 비교합니다.
        var gen = Gen.Double[-1e6, 1e6];
        Gen.Select(gen, gen, gen).Sample((a, b, c) =>
            Check.AreClose(1e-9, 1e-9, (a + b) + c, a + (b + c)));
    }
    // </snippet>

    // <snippet id="C04-ulps">
    [Test, Property("Objective", "C04-O2")]
    public async Task Ulps_count_representable_doubles_between_two_values()
    {
        // 0.1 + 0.2와 0.3은 표현 가능한 double 한 칸(1 ULP) 차이입니다.
        double a = 0.1, b = 0.2, expected = 0.3;
        await Assert.That(a + b).IsNotEqualTo(expected);
        await Assert.That(Check.UlpsBetween(a + b, expected)).IsEqualTo(1L);
        await Assert.That(Check.AreClose(1, a + b, expected)).IsTrue();

        // Check.Ulps는 ULP 비교의 기본 허용치입니다(CsCheck_Ulps 환경변수, 기본 4).
        await Assert.That(Check.Ulps).IsGreaterThanOrEqualTo(0);
        Gen.Double[0.001, 1000].Sample(x => Check.AreClose(Check.Ulps, Math.Sqrt(x) * Math.Sqrt(x), x));
    }
    // </snippet>
}
