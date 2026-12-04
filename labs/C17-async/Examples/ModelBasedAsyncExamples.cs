using CsCheck;
using CsCheckBook.C17.Sut;

namespace CsCheckBook.C17.Examples;

[Property("Chapter", "C17")]
public class ModelBasedAsyncExamples
{
    internal static (int, string)[] Sorted(Dictionary<int, string> model) => [.. model.OrderBy(p => p.Key).Select(p => (p.Key, p.Value))];

    // <snippet id="C17-model-based-async">
    [Test, Property("Objective", "C17-O2")]
    public async Task Async_store_behaves_like_a_dictionary()
    {
        // 초기 상태 생성기는 Task<(실제, 모델)>을 돌려줍니다. 비동기 초기화(파일 열기, 연결 등)를 그대로 쓸 수 있습니다.
        var initial = Gen.Const(() => Task.FromResult((new AsyncStore(), (Dictionary<int, string>)[])));

        // 비동기 연산은 Func<…, Task>를 받는 Operation 오버로드나 GenOperationAsync.Create로 만듭니다.
        var set = Gen.Select(Gen.Int[0, 5], Gen.String[Gen.Char.AlphaNumeric, 1, 3]).Operation<AsyncStore, Dictionary<int, string>>(
            t => $"Set({t.Item1}, {t.Item2})",
            async (s, t) => await s.SetAsync(t.Item1, t.Item2),
            (m, t) => { m[t.Item1] = t.Item2; return Task.CompletedTask; });
        var remove = GenOperationAsync.Create<AsyncStore, Dictionary<int, string>, int>(Gen.Int[0, 5],
            k => $"Remove({k})",
            async (s, k) => await s.RemoveAsync(k),
            (m, k) => { m.Remove(k); return Task.CompletedTask; });

        await initial.SampleModelBasedAsync(set, remove, equal: (s, m) => Check.Equal(s.Snapshot(), Sorted(m)));
    }
    // </snippet>
}
