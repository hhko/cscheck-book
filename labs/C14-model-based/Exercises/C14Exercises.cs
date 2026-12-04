using CsCheck;
using CsCheckBook.C14.Sut;

namespace CsCheckBook.C14.Exercises;

/// <summary>C14 과제 스텁입니다. 정답은 Solutions 폴더의 같은 이름 메서드에 있습니다.</summary>
public class C14Exercises
{
    /// <summary>
    /// C14-E1: RingBuffer와 List 모델로 SampleModelBased 테스트를 작성하세요. 연산은 Put(0~9)과 Take입니다.
    /// 끝 상태는 ToArray()와 모델 List를 Check.Equal로 비교하세요.
    /// </summary>
    [Test, Explicit, Property("Exercise", "C14-E1")]
    public void Ring_buffer_model()
    {
        _ = new RingBuffer(1);
        throw new NotImplementedException("과제 C14-E1을 구현하세요.");
    }

    /// <summary>C14-E2: 같은 테스트를 RingBufferBug1.Create로 돌려 최소 연산 순서를 찾으세요. 반례의 Operations 줄을 확인하세요.</summary>
    [Test, Explicit, Property("Exercise", "C14-E2")]
    public void Ring_buffer_bug_minimal_operations()
    {
        _ = RingBufferBug1.Create(1);
        throw new NotImplementedException("과제 C14-E2를 구현하세요.");
    }

    /// <summary>C14-E3: SieveLruCache와 단순한 모델을 비교해 SieveLruCacheBug1의 축출 버그를 찾으세요. 키 집합은 Check.EqualUnordered로 비교하세요.</summary>
    [Test, Explicit, Property("Exercise", "C14-E3")]
    public void Sieve_cache_bug()
    {
        _ = SieveLruCacheBug1.Create<int, int>(1);
        throw new NotImplementedException("과제 C14-E3을 구현하세요.");
    }

    /// <summary>C14-E4: RingBufferMutants.All을 모두 잡으세요. 힌트: Take의 반환값을 연산 안에서 비교해야 잡히는 뮤턴트가 있습니다.</summary>
    [Test, Explicit, Property("Exercise", "C14-E4")]
    public void Properties_kill_all_ring_buffer_mutants()
    {
        _ = RingBufferMutants.All;
        throw new NotImplementedException("과제 C14-E4를 구현하세요.");
    }
}
