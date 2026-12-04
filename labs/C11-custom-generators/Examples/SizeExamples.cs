using CsCheck;

namespace CsCheckBook.C11.Examples;

[Property("Chapter", "C11")]
public class SizeExamples
{
    // <snippet id="C11-size">
    [Test, Property("Objective", "C11-O3")]
    public async Task Size_compares_level_by_level()
    {
        // Size는 (I, Next)의 연결 목록이고, 첫 칸부터 차례로 비교합니다. 작을수록 단순한 값입니다.
        await Assert.That(Size.IsLessThan(new Size(1), new Size(2))).IsTrue();
        await Assert.That(Size.IsLessThan(new Size(1, new Size(3)), new Size(1, new Size(5)))).IsTrue();
        await Assert.That(Size.IsLessThan(new Size(2, new Size(0)), new Size(1, new Size(9)))).IsFalse();
        // 한쪽이 null(아직 기준 없음)이면 작다고 하지 않습니다.
        await Assert.That(Size.IsLessThan(null, new Size(1))).IsFalse();

        // Add는 칸별로 더하고, Append는 목록 끝에 다음 기준을 붙입니다.
        var total = new Size(0);
        total.Add(new Size(3));
        total.Add(new Size(4));
        await Assert.That(total.I).IsEqualTo(7ul);
        var head = new Size(1);
        head.Append(new Size(9));
        await Assert.That(head.Next!.I).IsEqualTo(9ul);

        // Below(s)는 앞부분이 s와 같으면 그다음 칸을 돌려줍니다. 중첩 생성기에 min의 나머지를 넘길 때 씁니다.
        var nested = new Size(1, new Size(2, new Size(3)));
        await Assert.That(nested.Below(new Size(1))!.I).IsEqualTo(2ul);
        await Assert.That(nested.Below(new Size(7))).IsNull();
    }
    // </snippet>

    [Test, Property("Objective", "C11-O3")]
    public async Task Generate_stops_early_when_already_larger_than_min()
    {
        // 프리릴리스 2개인 값을 찾은 뒤, 그보다 작은 min(크기 1)을 넘기면 첫 칸에서 바로 멈추고 default를 돌려줍니다.
        var gen = new GenSemVer();
        var pcg = PCG.ThreadPCG;
        string seed;
        Size size;
        do
        {
            seed = pcg.ToString();
            gen.Generate(PCG.Parse(seed), null, out size);
            pcg.Next();
        } while (size.I != 2);

        var stopped = gen.Generate(PCG.Parse(seed), new Size(1), out var partial);
        await Assert.That(stopped).IsNull();
        await Assert.That(partial.Next).IsNull(); // 코어 크기를 붙이기 전에 멈췄습니다.
    }
}
