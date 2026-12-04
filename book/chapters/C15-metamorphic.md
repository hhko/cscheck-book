<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C15. 메타모픽 테스트

> Part IV. 상태가 있는 시스템 · 상태 `verified` · 실습 [`labs/C15-metamorphic`](../../labs/C15-metamorphic/README.md) · 선수 장 [C14](C14-model-based.md)

## 목적

정답을 모를 때 두 실행 사이의 관계로 검사하는 법을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C15-O1 | SampleMetamorphic과 Gen.Metamorphic으로 메타모픽 테스트를 작성합니다. |
| C15-O2 | 메타모픽 관계 카탈로그(순서 무관, 부호 대칭, 분할·병합, 단조성)를 적용합니다. |
| C15-O3 | Sample로 메타모픽 관계를 직접 검사하고, Alabama paradox 같은 사례를 다룹니다. |

## 배경

복잡한 계산은 정답을 알기 어렵습니다. 입력을 바꿨을 때 결과가 어떻게 달라져야 하는지는 알 수 있습니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [메타모픽 테스트](../appendix/E-glossary.md#t-metamorphic-testing) | metamorphic testing | 정답을 모를 때, 입력을 바꾼 두 실행 결과 사이의 관계로 검사하는 테스트. |
| [메타모픽 관계](../appendix/E-glossary.md#t-metamorphic-relation) | metamorphic relation | 두 실행 결과 사이에 성립해야 하는 관계. 예: 정렬된 입력에 원소를 추가해도 정렬 결과의 순서가 유지됩니다. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A·FAQ

이 장의 문답은 아직 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C15-E1 | A 속성 작성 | ★★☆ | 메타모픽 관계 쓰기 | `.\scripts\exercise.ps1 C15-E1` |
| C15-E2 | A 속성 작성 | ★★☆ | Sample 기반 메타모픽 | `.\scripts\exercise.ps1 C15-E2` |
| C15-E3 | B 버그 사냥 | ★★★ | 배분 순서 버그 | `.\scripts\exercise.ps1 C15-E3` |

### C15-E1. 메타모픽 관계 쓰기

할인 배분의 순서 무관 관계를 작성합니다.

- 목표: C15-O1, C15-O2
- 스텁: `CsCheckBook.C15.Exercises.C15Exercises.Order_independent_allocation`

### C15-E2. Sample 기반 메타모픽

부호 대칭 관계를 Sample로 검사합니다.

- 목표: C15-O3
- 스텁: `CsCheckBook.C15.Exercises.C15Exercises.Median_sign_symmetry`

### C15-E3. 배분 순서 버그

메타모픽 관계로 순서 의존 버그를 찾습니다.

- 목표: C15-O2
- 스텁: `CsCheckBook.C15.Exercises.C15Exercises.Order_bug_counterexample`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례·함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 직접 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처·더 읽을거리

- <a id="src-slimcollections-metamorphic"></a>`src:slimcollections-metamorphic` — `Tests/SlimCollectionsTests.cs:105-115` MapSlim 메타모픽 테스트
- <a id="src-allocator-alabama"></a>`src:allocator-alabama` — `Tests/Allocator_Tests.cs:348-352` Alabama paradox 없음
<!-- /GENERATED -->
