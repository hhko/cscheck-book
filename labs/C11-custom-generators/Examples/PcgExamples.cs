using CsCheck;

namespace CsCheckBook.C11.Examples;

[Property("Chapter", "C11")]
public class PcgExamples
{
    // <snippet id="C11-pcg">
    [Test, Property("Objective", "C11-O2")]
    public async Task Pcg_state_round_trips_through_its_seed_string()
    {
        var pcg = new PCG(stream: 7, seed: 12_345);
        await Assert.That(pcg.Stream).IsEqualTo(7u);
        await Assert.That(pcg.Seed).IsEqualTo(12_345ul);

        // 시드 문자열(ToString)은 지금 상태(State)와 스트림을 담습니다. Parse하면 같은 수열을 이어서 냅니다.
        var text = pcg.ToString();
        var copy = PCG.Parse(text);
        await Assert.That(copy.State).IsEqualTo(pcg.State);
        uint[] original = [pcg.Next(), pcg.Next(100), (uint)(pcg.Next64() >> 40), (uint)(pcg.Next128() >> 100)];
        uint[] replay = [copy.Next(), copy.Next(100), (uint)(copy.Next64() >> 40), (uint)(copy.Next128() >> 100)];
        await Assert.That(replay).IsEquivalentTo(original);

        // 범위를 주는 Next는 [0, max)에서 고르게 뽑습니다.
        await Assert.That(pcg.Next64(10)).IsLessThan(10ul);
        await Assert.That(pcg.Next128(10)).IsLessThan((UInt128)10);
    }
    // </snippet>

    [Test, Property("Objective", "C11-O2")]
    public async Task Earlier_state_can_be_printed_for_replay()
    {
        // ToString(state)는 지난 상태를 시드 문자열로 만듭니다. Check.Single이 실패 시드를 알릴 때 이렇게 합니다.
        var pcg = PCG.ThreadPCG;
        var before = pcg.State;
        var first = pcg.Next();
        var replay = PCG.Parse(pcg.ToString(before));
        await Assert.That(replay.Next()).IsEqualTo(first);
    }
}
