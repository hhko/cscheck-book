using CsCheck;
using CsCheckBook.C17.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C17.Examples;

[Property("Chapter", "C17")]
public class SampleAsyncExamples
{
    static readonly Gen<(int Key, string Value)> Entries = Gen.Select(Gen.Int[0, 20], Gen.String[Gen.Char.AlphaNumeric, 1, 5]);

    // <snippet id="C17-sample-async">
    [Test, Property("Objective", "C17-O1")]
    public async Task Sample_async_with_a_predicate()
    {
        // Task<bool>을 돌려주는 속성: 넣은 값을 다시 읽으면 같습니다.
        await Entries.SampleAsync(async (key, value) =>
        {
            var store = new AsyncStore();
            await store.SetAsync(key, value);
            return await store.GetAsync(key) == value;
        });
    }

    [Test, Property("Objective", "C17-O1")]
    public async Task Sample_async_with_an_assertion()
    {
        // Task를 돌려주는 검사: 예외를 던지면 실패입니다. TUnit 단언도 그대로 씁니다.
        await Gen.Int[0, 20].SampleAsync(async key =>
        {
            var store = new AsyncStore();
            await store.SetAsync(key, "v");
            await Assert.That(await store.RemoveAsync(key)).IsTrue();
            await Assert.That(await store.GetAsync(key)).IsNull();
        });
    }
    // </snippet>

    [Test, Property("Objective", "C17-O1")]
    public async Task Sample_async_with_classify()
    {
        // Task<string>을 돌려주면 분류 표를 냅니다.
        List<string> lines = [];
        await Entries.Array[0, 5].SampleAsync(async entries =>
        {
            var store = new AsyncStore();
            foreach (var (k, v) in entries) await store.SetAsync(k, v);
            return store.Snapshot().Length == entries.Length ? "distinct keys" : "overwritten";
        }, lines.Add);
        foreach (var line in lines) Out.WriteLine(line);
        await Assert.That(lines.Any(l => l.Contains("distinct keys"))).IsTrue();
    }
}
