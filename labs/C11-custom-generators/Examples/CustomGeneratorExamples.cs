using CsCheck;
using CsCheckBook.C11.Sut;

namespace CsCheckBook.C11.Examples;

[Property("Chapter", "C11")]
public class CustomGeneratorExamples
{
    static readonly GenSemVer Versions = new();

    [Test, Property("Objective", "C11-O1")]
    public void Custom_generator_works_with_every_combinator()
    {
        // Gen<T>를 상속하면 Sample, Select, Array 같은 조합자를 그대로 씁니다.
        Versions.Sample(v => SemVer.Parse(v.ToString()).ToString() == v.ToString());
        Versions.Array[2, 6].Sample(vs =>
        {
            var sorted = vs.Order(Comparer<SemVer>.Create(SemVer.Compare)).ToArray();
            return sorted.Zip(sorted.Skip(1)).All(p => SemVer.Compare(p.First, p.Second) <= 0);
        });
    }

    [Test, Property("Objective", "C11-O1")]
    public async Task Generate_returns_a_value_and_its_size()
    {
        // 엔진이 부르는 Generate를 직접 불러 봅니다. Gen<T>와 IGen<T> 어느 쪽으로 불러도 같습니다.
        var seed = PCG.ThreadPCG.ToString();
        Gen<SemVer> asBase = Versions;
        var v1 = asBase.Generate(PCG.Parse(seed), null, out var size1);
        IGen<SemVer> asInterface = Versions;
        var v2 = asInterface.Generate(PCG.Parse(seed), null, out var size2);
        await Assert.That(v2.ToString()).IsEqualTo(v1.ToString());
        await Assert.That(size2.I).IsEqualTo(size1.I);
        await Assert.That(size1.I).IsEqualTo((ulong)v1.PreRelease.Length);
    }

    [Test, Property("Objective", "C11-O1")]
    public async Task Shrinking_reaches_the_simplest_failing_version()
    {
        // 크기 순서 덕분에 "프리릴리스가 있다"는 실패의 반례는 식별자 하나, 코어 0.0.0으로 줄어듭니다.
        // 축소는 더 작은 크기의 값을 무작위로 찾는 과정입니다. 그런 값은 480번에 한 번꼴이라 반복을 넉넉히 줍니다.
        var e = CsCheckBook.Common.ShouldFail.With(() => Versions.Sample(v => v.PreRelease.Length == 0, iter: 10_000));
        await Assert.That(e.Message.TrimEnd().Split('\n')[^1]).StartsWith("0.0.0-");
    }
}
