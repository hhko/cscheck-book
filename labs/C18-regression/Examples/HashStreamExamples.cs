using System.Text.Json;
using CsCheck;
using CsCheckBook.C18.Sut;

namespace CsCheckBook.C18.Examples;

[Property("Chapter", "C18")]
public class HashStreamExamples
{
    /// <summary>JSON으로 직렬화한 바이트를 저장하지 않고 바로 해시합니다.</summary>
    internal static int JsonHash<T>(T value)
    {
        var hs = new HashStream();
        var bytes = JsonSerializer.SerializeToUtf8Bytes(value);
        hs.Write(bytes, 0, bytes.Length);
        return hs.GetHashCode();
    }

    // <snippet id="C18-hashstream">
    [Test, Property("Objective", "C18-O3")]
    public async Task Hash_the_serialized_output()
    {
        // HashStream은 쓰기만 하는 Stream입니다. 직렬화기에 넘기면 출력 전체를 메모리에 모으지 않고 해시합니다.
        var quotes = Quotes.Fixed();
        decimal[] Prices(Func<Quote, decimal> price) => [.. quotes.Select(price)];

        await Assert.That(JsonHash(Prices(PricingEngineRefactored.Price))).IsEqualTo(JsonHash(Prices(PricingEngine.Price)));
        await Assert.That(JsonHash(Prices(PricingEngineBug1.Price))).IsNotEqualTo(JsonHash(Prices(PricingEngine.Price)));

        // Stream 직렬화기도 그대로 씁니다.
        var streamed = new HashStream();
        JsonSerializer.Serialize(streamed, Prices(PricingEngine.Price));
        await Assert.That(streamed.GetHashCode()).IsEqualTo(JsonHash(Prices(PricingEngine.Price)));
    }
    // </snippet>

    [Test, Property("Objective", "C18-O3")]
    public void Chunks_do_not_change_the_hash()
    {
        // 직렬화기는 바이트를 여러 번 나눠 씁니다. 어떻게 나눠 써도 해시는 같습니다(upstream HashStream_Parts).
        Gen.Byte.Array[0, 31].Array[1, 10].Sample(chunks =>
        {
            var parts = new HashStream();
            foreach (var c in chunks) parts.Write(c, 0, c.Length);
            var whole = new HashStream();
            byte[] all = [.. chunks.SelectMany(c => c)];
            whole.Write(all, 0, all.Length);
            return parts.GetHashCode() == whole.GetHashCode();
        });
    }
}
