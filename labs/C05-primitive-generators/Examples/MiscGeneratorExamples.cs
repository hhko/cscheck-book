using CsCheck;

namespace CsCheckBook.C05.Examples;

/// <summary>Bool, Guid, Enum 생성기와 Gen.Single, gen.Single()입니다.</summary>
[Property("Chapter", "C05")]
public class MiscGeneratorExamples
{
    public enum Light { Red, Amber, Green }

    // <snippet id="C05-misc">
    [Test, Property("Objective", "C05-O5")]
    public async Task Bool_Guid_and_Enum_generators()
    {
        var flags = Gen.Bool.Array[1_000].Single();
        await Assert.That(flags.Count(b => b)).IsBetween(400, 600);

        Gen.Guid.Sample(g => g != Guid.Empty);
        Gen.Enum<Light>().Sample(Enum.IsDefined);
    }

    [Test, Property("Objective", "C05-O5")]
    public async Task Gen_Single_is_a_float_generator_and_Single_draws_a_value()
    {
        // Gen.Single은 float 생성기입니다(Gen.Float와 같은 형식).
        Gen<float> floats = Gen.Single;
        floats.Sample(float.IsFinite);

        // gen.Single()은 생성기에서 값 하나를 뽑는 확장 메서드입니다. 이름이 같아 헷갈립니다.
        float one = Gen.Single.Single();
        var digit = Gen.Int[0, 9].Single();
        await Assert.That(float.IsFinite(one)).IsTrue();
        await Assert.That(digit).IsBetween(0, 9);
    }
    // </snippet>
}
