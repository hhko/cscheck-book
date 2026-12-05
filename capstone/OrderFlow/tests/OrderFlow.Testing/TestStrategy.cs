namespace OrderFlow.Testing;

/// <summary>규칙마다 고른 검증 기법입니다(C30 테스트 전략 표). docs/business-rules.md의 모든 규칙이 여기 있어야 합니다.</summary>
public static class TestStrategy
{
    static readonly (string Rule, string Technique)[] Entries =
    [
        ("BR-001", "예제 + 속성: 통화가 다르면 예외"),
        ("BR-002", "Check.Equality: 표현이 달라도 같은 값"),
        ("BR-003", "경계 예제 + 속성"),
        ("BR-004", "Check.Equality + 속성: 대소문자 무시"),
        ("BR-010", "오라클: 독립 계산과 비교"),
        ("BR-011", "불변식"),
        ("BR-012", "불변식: 배분 합계 보존, 단조성"),
        ("BR-013", "메타모픽: 라인 순서 섞기"),
        ("BR-014", "경계 예제 + 오라클"),
        ("BR-015", "불변식"),
        ("BR-020", "SampleModelBased"),
        ("BR-021", "SampleModelBased"),
        ("BR-022", "SampleParallel"),
        ("BR-030", "왕복: JSON, EF Core SQLite"),
        ("BR-031", "SampleAsync: 동시 조회 호출 수"),
        ("BR-040", "Spec 초기 상태 + 예제"),
        ("BR-041", "Spec Rule + Exhaustive"),
        ("BR-042", "Spec Rule + Exhaustive"),
        ("BR-043", "Spec NeverAfter + Exhaustive"),
        ("BR-044", "Spec Rule, AtMost + Exhaustive"),
        ("BR-045", "Spec Response + Exhaustive"),
        ("BR-046", "Spec Never + Exhaustive"),
        ("BR-050", "API SampleAsync: 같은 키 두 번"),
        ("BR-051", "API SampleAsync: 잘못된 필드"),
        ("BR-052", "API 왕복: 조회 JSON을 다시 생성"),
        ("BR-053", "비교 횟수 상한(선형) + 정렬 대조군 + Check.BigO + Faster"),
    ];

    public static readonly IReadOnlyDictionary<string, string> Techniques = Entries.ToDictionary(e => e.Rule, e => e.Technique, StringComparer.Ordinal);
}
