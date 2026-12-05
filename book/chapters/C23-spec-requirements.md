<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C23. 요구사항 심화

> Part 6. 명세(Spec) 테스트, 상태 `verified`, 실습 [`labs/C23-spec-requirements`](../../labs/C23-spec-requirements/README.md), 선수 장 [C22](C22-spec-intro.md)

## 목적

시간 순서와 횟수에 관한 요구사항, 위반 분석, 표본 탐색과 경계를 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C23-O1 | Response, Precedes, NeverAfter, AtMost 요구사항을 쓰고 until, over의 함정을 피합니다. |
| C23-O2 | Exhaustive(out violation)로 위반을 받아 SpecViolation을 분석합니다. |
| C23-O3 | 큰 상태 공간은 Check.Sample로 표본 탐색하고 Boundary로 경계를 정합니다. |
| C23-O4 | 사용자 정의 Equals와 대칭 축소가 탐색을 망치는 경우를 구분합니다. |

## 배경

"요청이 오면 결국 응답한다", "확인 전에는 출금하지 않는다" 같은 요구는 상태 하나만 봐서는 판단할 수 없고, 전이의 순서를 봐야 합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [안전성 요구](../appendix/E-glossary.md#t-safety-property) | safety property | 나쁜 일이 절대 일어나지 않는다는 요구. |
| [진행 요구](../appendix/E-glossary.md#t-liveness-property) | liveness property | 좋은 일이 정해진 단계 안에 반드시 일어난다는 요구. |
| [탐색 경계](../appendix/E-glossary.md#t-search-boundary) | boundary | 전수 탐색이 확장하지 않을 상태를 정하는 조건. |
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
| C23-E1 | E 명세 작성 | ★★☆ | 자판기 요구사항 | `.\scripts\exercise.ps1 C23-E1` |
| C23-E2 | E 명세 작성 | ★★★ | 재시도 정책 | `.\scripts\exercise.ps1 C23-E2` |
| C23-E3 | B 버그 사냥 | ★★☆ | 위반 분석 | `.\scripts\exercise.ps1 C23-E3` |

### C23-E1. 자판기 요구사항

Response와 Precedes로 자판기 요구사항을 씁니다.

- 목표: C23-O1
- 스텁: `CsCheckBook.C23.Exercises.C23Exercises.Vending_requirements`

### C23-E2. 재시도 정책

AtMost와 Boundary로 재시도 정책을 명세합니다.

- 목표: C23-O1, C23-O3
- 스텁: `CsCheckBook.C23.Exercises.C23Exercises.Retry_policy`

### C23-E3. 위반 분석

Exhaustive(out violation)로 위반 트레이스를 분석합니다.

- 목표: C23-O2
- 스텁: `CsCheckBook.C23.Exercises.C23Exercises.Analyze_violation`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#10 | improved | Improved Spec Sample, Conform and parallel Exhaustive speed. |
| rel:5.0.0#45 | breaking | Spec checks return SpecReport<S>, Exhaustive takes writeLine first, and AtMost<T> takes times after over. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-spec-md"></a>`src:spec-md` — `docs/Spec.md` Spec 사용 설명서
- <a id="src-specdesign-md"></a>`src:specdesign-md` — `docs/SpecDesign.md` Spec 설계 문서
<!-- /GENERATED -->
