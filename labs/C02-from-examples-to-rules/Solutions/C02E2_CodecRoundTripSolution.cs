using CsCheck;
using CsCheckBook.C02.Sut;

namespace CsCheckBook.C02.Solutions;

public class C02E2_CodecRoundTripSolution
{
    [Test, Property("Exercise", "C02-E2"), Property("Objective", "C02-O3")]
    public void Decode_after_encode_returns_the_original()
    {
        Gen.String[Gen.Char["xy\\\n"], 0, 20]
            .Sample(s => StringCodec.Decode(StringCodec.Encode(s)) == s, iter: 1_000);
    }
}
