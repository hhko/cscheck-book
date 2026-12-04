<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C04. 좋은 속성 찾기: 패턴 카탈로그

> Part 1. 속성 기반 테스트 첫걸음, 상태 `verified`, 실습 [`labs/C04-property-patterns`](../../labs/C04-property-patterns/README.md), 선수 장 [C03](C03-failure-shrinking-seed.md)

## 목적

속성을 떠올리는 대표 패턴을 익히고, 의미 없는 속성을 피하는 법을 배웁니다.

## 학습목표

| ID | 목표 |
|---|---|
| C04-O1 | 왕복, 불변식, 멱등 패턴으로 속성을 작성합니다. |
| C04-O2 | 오라클, 귀납, 대수 법칙 패턴을 쓰고, 부동소수점은 AreClose, Ulps로 근사 비교합니다. |
| C04-O3 | 답을 먼저 생성하는 속성과 "예외 없음" 속성을 작성합니다. |
| C04-O4 | 동어반복 속성과 공유된 버그 맹점을 피하고, 오라클 자체를 검증합니다. |

## 배경

"무엇을 검사할지"가 PBT에서 가장 어려운 부분입니다. 왕복, 불변식, 멱등, 오라클, 귀납, 대수 법칙 같은 패턴이 출발점이 됩니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [불변식](../appendix/E-glossary.md#t-invariant) | invariant | 연산 전후로 항상 성립해야 하는 조건. |
| [멱등성](../appendix/E-glossary.md#t-idempotence) | idempotence | 한 번 적용한 결과에 다시 적용해도 결과가 같은 성질. |
| [동어반복 속성](../appendix/E-glossary.md#t-tautological-property) | tautological property | 구현을 그대로 다시 계산해 비교하는 속성. 구현과 같은 버그를 공유해 아무것도 검증하지 못합니다. |
| [대수 법칙](../appendix/E-glossary.md#t-algebraic-law) | algebraic law | 교환 법칙, 결합 법칙, 항등원처럼 연산이 지켜야 하는 수학적 관계. |
| [교환 법칙](../appendix/E-glossary.md#t-commutativity) | commutativity | 피연산자의 순서를 바꿔도 결과가 같다는 법칙. |
| [결합 법칙](../appendix/E-glossary.md#t-associativity) | associativity | 연산을 묶는 순서를 바꿔도 결과가 같다는 법칙. 부동소수점 덧셈은 지키지 않습니다. |
| [귀납 속성](../appendix/E-glossary.md#t-induction-property) | inductive property | 작은 입력의 결과와 한 단계 큰 입력의 결과 사이 관계로 정의하는 속성. |
| [ULP](../appendix/E-glossary.md#t-ulp) | unit in the last place | 부동소수점 수에서 인접한 두 표현 가능한 값의 간격. 근사 비교의 단위로 씁니다. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

이 장의 문답은 아직 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C04-E1 | A 속성 작성 | ★☆☆ | 왕복과 멱등 | `.\scripts\exercise.ps1 C04-E1` |
| C04-E2 | A 속성 작성 | ★★☆ | 오라클과 근사 비교 | `.\scripts\exercise.ps1 C04-E2` |
| C04-E3 | B 버그 사냥 | ★★☆ | 런 렝스 버그 | `.\scripts\exercise.ps1 C04-E3` |
| C04-E4 | D 속성 강도 | ★★★ | 정렬 뮤턴트 잡기 | `.\scripts\exercise.ps1 C04-E4` |

### C04-E1. 왕복과 멱등

Varint 왕복과 Slug 멱등 속성을 작성합니다.

- 목표: C04-O1
- 스텁: `CsCheckBook.C04.Exercises.C04Exercises.Varint_round_trips_and_slug_is_idempotent`

### C04-E2. 오라클과 근사 비교

이차 방정식 근을 오라클과 AreClose로 검사합니다.

- 목표: C04-O2
- 스텁: `CsCheckBook.C04.Exercises.C04Exercises.Solver_roots_are_close_to_generated_roots`

### C04-E3. 런 렝스 버그

왕복 속성으로 런 렝스 인코딩 버그를 찾습니다.

- 목표: C04-O1
- 스텁: `CsCheckBook.C04.Exercises.C04Exercises.Round_trip_finds_the_run_length_bug`

### C04-E4. 정렬 뮤턴트 잡기

정렬의 모든 뮤턴트를 잡는 속성 조합을 작성합니다.

- 목표: C04-O1, C04-O4
- 스텁: `CsCheckBook.C04.Exercises.C04Exercises.Properties_kill_all_sorting_mutants`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-001** 구현을 다시 계산하지 말고 구현과 독립적인 규칙(왕복, 불변식, 오라클)을 검사합니다. — 구현을 복제한 속성은 구현과 같은 버그를 공유합니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 직접 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-arrayserializer-varint"></a>`src:arrayserializer-varint` — `Tests/ArraySerializerTests.cs:9-20` Varint 왕복
- <a id="src-checktests-commutative"></a>`src:checktests-commutative` — `Tests/CheckTests.cs:24-37` 덧셈 교환 법칙
- <a id="src-mathx-fsum"></a>`src:mathx-fsum` — `Tests/MathXTests.cs:118-129` 순서를 섞어도 같은 합(메타모픽)
- <a id="src-solveroot-quadratic"></a>`src:solveroot-quadratic` — `Tests/SolveRootTests.cs:168-184` 이차 방정식 근
- <a id="src-allocator-total"></a>`src:allocator-total` — `Tests/Allocator_Tests.cs:26-30` 배분 합계 보존
- <a id="src-fizzbuzz-induction"></a>`src:fizzbuzz-induction` — `Tests/FizzBuzzTests.cs:24-34` FizzBuzz 귀납 속성
<!-- /GENERATED -->
