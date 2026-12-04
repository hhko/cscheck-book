using CsCheck;
using CsCheckBook.C11.Sut;

namespace CsCheckBook.C11.Examples;

/// <summary>결정론을 어기는 생성기: pcg 대신 Random.Shared에서 뽑습니다. 같은 시드로도 다른 값이 나와 재현이 깨집니다.</summary>
public sealed class GenNonDeterministic : Gen<int>
{
    public override int Generate(PCG pcg, Size? min, out Size size)
    {
        var value = Random.Shared.Next();
        size = new Size((ulong)value);
        return value;
    }
}

[Property("Chapter", "C11")]
public class DeterminismExamples
{
    // <snippet id="C11-determinism">
    [Test, Property("Objective", "C11-O4")]
    public void Same_seed_gives_the_same_value()
    {
        // Gen.Seed는 PCG 시드 문자열을 만듭니다. 시드마다 생성을 두 번 해서 결과가 같은지 봅니다.
        var gen = new GenSemVer();
        Gen.Seed.Sample(seed =>
            gen.Generate(PCG.Parse(seed), null, out _).ToString() == gen.Generate(PCG.Parse(seed), null, out _).ToString()
            && PCG.Parse(seed).ToString() == seed);
    }
    // </snippet>

    [Test, Property("Objective", "C11-O4")]
    public async Task Outside_randomness_breaks_replay()
    {
        var gen = new GenNonDeterministic();
        var seed = Gen.Seed.Single();
        var first = gen.Generate(PCG.Parse(seed), null, out _);
        var second = gen.Generate(PCG.Parse(seed), null, out _);
        await Assert.That(second).IsNotEqualTo(first);
    }

    [Test, Property("Objective", "C11-O4")]
    public async Task Version_order_is_consistent()
    {
        // 결정적인 생성기 위에서 비교 규칙(반대칭)을 검사합니다.
        var gen = new GenSemVer();
        gen.Select(gen).Sample((a, b) => Math.Sign(SemVer.Compare(a, b)) == -Math.Sign(SemVer.Compare(b, a)));
        await Assert.That(SemVer.Compare(SemVer.Parse("1.0.0-alpha"), SemVer.Parse("1.0.0"))).IsLessThan(0);
    }
}
