using CsCheck;
using CsCheckBook.C04.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C04.Examples;

/// <summary>왕복, 불변식, 멱등 패턴입니다.</summary>
[Property("Chapter", "C04")]
public class RoundTripInvariantExamples
{
    /// <summary>같은 값이 길게 이어지는 구간을 만들기 위해 (값, 길이) 쌍 몇 개를 이어 붙입니다.</summary>
    internal static readonly Gen<byte[]> Runs =
        Gen.Select(Gen.Byte[0, 3], Gen.Int[1, 600]).Array[0, 4]
            .Select(runs => runs.SelectMany(r => Enumerable.Repeat(r.Item1, r.Item2)).ToArray());

    // <snippet id="C04-round-trip">
    [Test, Property("Objective", "C04-O1")]
    public void Varint_decode_after_encode_returns_the_value()
    {
        // 왕복: 인코딩한 뒤 디코딩하면 원래 값입니다. 읽은 바이트 수도 인코딩 길이와 같습니다.
        Gen.Long.Sample(n =>
        {
            var bytes = Varint.Encode((ulong)n);
            return Varint.Decode(bytes, out var read) == (ulong)n && read == bytes.Length;
        });
    }
    // </snippet>

    [Test, Property("Objective", "C04-O1")]
    public void Run_length_round_trip_holds_for_random_and_long_runs()
    {
        Gen.Byte.Array.Sample(data => RunLength.Decode(RunLength.Encode(data)).AsSpan().SequenceEqual(data));
        Runs.Sample(data => RunLength.Decode(RunLength.Encode(data)).AsSpan().SequenceEqual(data));
    }

    // <snippet id="C04-invariant">
    [Test, Property("Objective", "C04-O1")]
    public void Run_length_output_keeps_its_shape()
    {
        // 불변식: 출력은 (개수, 값) 쌍이므로 길이가 짝수이고, 개수는 1 이상입니다.
        Runs.Sample(data =>
        {
            var encoded = RunLength.Encode(data);
            return encoded.Length % 2 == 0 && encoded.Where((_, i) => i % 2 == 0).All(count => count >= 1);
        });
    }
    // </snippet>

    [Test, Property("Objective", "C04-O1")]
    public void Allocation_keeps_the_total_and_stays_near_the_exact_share()
    {
        // 불변식: 배분한 합계는 원래 금액이고, 각 몫은 정확한 비례 몫과 1 미만 차이입니다.
        Gen.Select(Gen.Long[0, 1_000_000], Gen.Double[0.1, 100].Array[1, 10]).Sample((total, weights) =>
        {
            var parts = Allocator.Allocate(total, weights);
            var sum = weights.Sum();
            return parts.Sum() == total
                && parts.Select((p, i) => Math.Abs(p - total * (weights[i] / sum))).All(d => d < 1 + 1e-6);
        });
    }

    // <snippet id="C04-idempotent">
    [Test, Property("Objective", "C04-O1")]
    public void Slug_is_idempotent()
    {
        // 멱등: 한 번 적용한 결과에 다시 적용해도 바뀌지 않습니다.
        Gen.String.Sample(s => Slug.Of(Slug.Of(s)) == Slug.Of(s));
    }
    // </snippet>

    [Test, Property("Objective", "C04-O1")]
    public async Task Round_trip_finds_the_long_run_bug()
    {
        var e = ShouldFail.With(() => Runs.Sample(data =>
            RunLengthBug1.Decode(RunLengthBug1.Encode(data)).AsSpan().SequenceEqual(data)));
        await Assert.That(e.Message).IsNotEmpty();
    }
}
