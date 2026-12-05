<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C27. 실전 도입 전략

> Part 7. 실전 모범 사례와 생태계, 상태 `verified`, 실습 [`labs/C27-practical-strategies`](../../labs/C27-practical-strategies/README.md), 선수 장 [C26](C26-spec-case-studies.md)

## 목적

기존 프로젝트에 PBT를 들이는 순서와 기법 선택 기준을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C27-O1 | 문제 유형별로 Sample, ModelBased, Metamorphic, Parallel, Hash, Faster, Spec 중 알맞은 기법을 고릅니다. |
| C27-O2 | 기존 테스트 스위트에 PBT를 들이는 순서와 예제 테스트와의 공존 방식을 정합니다. |
| C27-O3 | 장시간 실행과 뮤턴트로 통과한 테스트를 믿을 근거를 만듭니다. |
| C27-O4 | 구버전을 오라클로 삼고 Faster로 성능까지 확인하는 리팩터링 안전망을 만듭니다. |

## 배경

모든 테스트를 PBT로 바꿀 필요는 없습니다. 문제 유형에 맞는 기법을 고르고, 예제 테스트와 함께 쓰는 것이 실무적입니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [리팩터링 안전망](../appendix/E-glossary.md#t-safety-net) | refactoring safety net | 구조를 바꾸는 동안 동작이 바뀌지 않았음을 확인해 주는 테스트 묶음. |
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
| C27-E1 | A 속성 작성 | ★★☆ | 구버전 오라클 | `.\scripts\exercise.ps1 C27-E1` |
| C27-E2 | D 속성 강도 | ★★★ | 리팩터링 안전망 | `.\scripts\exercise.ps1 C27-E2` |

### C27-E1. 구버전 오라클

구버전을 오라클로 삼아 신버전을 검사합니다.

- 목표: C27-O4
- 스텁: `CsCheckBook.C27.Exercises.C27Exercises.Legacy_oracle`

### C27-E2. 리팩터링 안전망

리팩터링 뮤턴트를 모두 잡는 안전망을 만듭니다.

- 목표: C27-O3, C27-O4
- 스텁: `CsCheckBook.C27.Exercises.C27Exercises.Refactoring_safety_net`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 직접 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-gettingstarted-when"></a>`src:gettingstarted-when` — `docs/GettingStarted.md:113-117` CsCheck를 쓸 상황
- <a id="src-readme-intro"></a>`src:readme-intro` — `README.md` README 머리말과 기능 개요
<!-- /GENERATED -->
