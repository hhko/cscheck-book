using CsCheck;

namespace CsCheckBook.C05.Examples;

/// <summary>정수 생성기: 범위 인덱서, Uniform, Positive, NonNegative, 극값 분포입니다.</summary>
[Property("Chapter", "C05")]
public class IntegerGeneratorExamples
{
    // <snippet id="C05-range-indexer">
    [Test, Property("Objective", "C05-O1")]
    public void Range_indexers_include_both_ends()
    {
        // gen[start, finish]는 양 끝을 포함하는 범위입니다.
        Gen.Int[-5, 5].Sample(i => i is >= -5 and <= 5);
        Gen.Long[-5, 5].Sample(i => i is >= -5 and <= 5);
        Gen.Short[-5, 5].Sample(i => i is >= -5 and <= 5);
        Gen.SByte[-5, 5].Sample(i => i is >= -5 and <= 5);
        Gen.Byte[1, 6].Sample(i => i is >= 1 and <= 6);
        Gen.UShort[1, 6].Sample(i => i is >= 1 and <= 6);
        Gen.UInt[1, 6].Sample(i => i is >= 1 and <= 6);
        Gen.ULong[1, 6].Sample(i => i is >= 1 and <= 6);
        Gen.Int128[-5, 5].Sample(i => i >= -5 && i <= 5);
        Gen.UInt128[1, 6].Sample(i => i >= 1 && i <= 6);
    }
    // </snippet>

    [Test, Property("Objective", "C05-O1")]
    public async Task Default_generators_cover_their_whole_type()
    {
        // 범위 없는 기본 생성기도 쓸 수 있습니다. 한 번 뽑아(Single) 형식만 확인합니다.
        await Assert.That(Gen.Byte.Single()).IsTypeOf<byte>();
        await Assert.That(Gen.SByte.Single()).IsTypeOf<sbyte>();
        await Assert.That(Gen.Short.Single()).IsTypeOf<short>();
        await Assert.That(Gen.UShort.Single()).IsTypeOf<ushort>();
        await Assert.That(Gen.UInt.Single()).IsTypeOf<uint>();
        await Assert.That(Gen.ULong.Single()).IsTypeOf<ulong>();
        await Assert.That(Gen.Int128.Single()).IsTypeOf<Int128>();
        await Assert.That(Gen.UInt128.Single()).IsTypeOf<UInt128>();
    }

    [Test, Property("Objective", "C05-O1")]
    public void Positive_and_NonNegative_restrict_the_sign()
    {
        Gen.Int.Positive.Sample(i => i > 0);
        Gen.Int.NonNegative.Sample(i => i >= 0);
    }

    // <snippet id="C05-uniform">
    [Test, Property("Objective", "C05-O1")]
    public async Task Default_favours_small_values_but_Uniform_does_not()
    {
        // 기본 Gen.Int는 비트 길이를 고르게 뽑아 작은 값이 자주 나옵니다. Uniform은 전체 범위에 고르게 퍼집니다.
        static double SmallShare(int[] values) => values.Count(v => Math.Abs((long)v) < 65_536) / (double)values.Length;
        await Assert.That(SmallShare(Gen.Int.Array[10_000].Single())).IsGreaterThan(0.3);
        await Assert.That(SmallShare(Gen.Int.Uniform.Array[10_000].Single())).IsLessThan(0.01);
    }
    // </snippet>

    [Test, Property("Objective", "C05-O1")]
    public async Task Uniform_puts_about_half_the_values_in_the_upper_half()
    {
        // 고른 분포라면 값의 절반쯤이 범위의 위쪽 절반(최상위 비트가 1)에 들어갑니다.
        static double Share<T>(Gen<T> gen, Func<T, bool> upper) => gen.Array[4_000].Single().Count(upper) / 4_000.0;
        await Assert.That(Share(Gen.Long.Uniform, v => v < 0)).IsBetween(0.45, 0.55);
        await Assert.That(Share(Gen.UInt.Uniform, v => v >= 1U << 31)).IsBetween(0.45, 0.55);
        await Assert.That(Share(Gen.ULong.Uniform, v => v >= 1UL << 63)).IsBetween(0.45, 0.55);
        await Assert.That(Share(Gen.Int128.Uniform, v => v < 0)).IsBetween(0.45, 0.55);
        await Assert.That(Share(Gen.UInt128.Uniform, v => v >= UInt128.One << 127)).IsBetween(0.45, 0.55);
    }
}
