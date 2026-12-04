using CsCheck;
using CsCheckBook.C17.Sut;

namespace CsCheckBook.C17.Exercises;

/// <summary>C17 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C17Exercises
{
    /// <summary>
    /// C17-E1: SampleAsync로 AsyncStore의 "Set 뒤 Get은 같은 값" 성질을 검사하고,
    /// SampleModelBasedAsync로 Set, Remove 연산을 Dictionary 모델과 비교하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C17-E1")]
    public async Task Async_store_properties()
    {
        await new AsyncStore().SetAsync(0, "");
        throw new NotImplementedException("과제 C17-E1을 구현하세요.");
    }

    /// <summary>C17-E2: 같은 키를 동시에 여러 번 요청했을 때 원본 호출이 한 번인지 SampleAsync로 검사해 SingleFlightCacheBug1의 버그를 찾으세요.</summary>
    [Test, Explicit, Property("Exercise", "C17-E2")]
    public async Task Single_flight_bug()
    {
        await new SingleFlightCacheBug1<int, int>().GetOrAddAsync(0, Task.FromResult);
        throw new NotImplementedException("과제 C17-E2를 구현하세요.");
    }
}
