<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C26. Spec 사례 연구

> Part 6. 명세(Spec) 테스트, 상태 `verified`, 실습 [`labs/C26-spec-case-studies`](../../labs/C26-spec-case-studies/README.md), 선수 장 [C25](C25-spec-conformance.md)

## 목적

upstream의 명세 사례를 읽고 축소판을 다시 구현합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C26-O1 | upstream 명세 사례의 상태 설계와 요구사항 패턴을 읽어 냅니다. |
| C26-O2 | 사례 하나를 축소판으로 다시 구현하고 전수 탐색으로 증명합니다. |

## 배경

BlockingQueue, Fencing, RefreshCache, AlternatingBit, FIX, Disruptor, TerminationDetection, SpecScale 사례는 실무 명세의 패턴을 보여 줍니다.

## 새 용어

이 장에서 새로 도입하는 용어는 없습니다.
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
| C26-E1 | E 명세 작성 | ★★★ | 식사하는 철학자 | `.\scripts\exercise.ps1 C26-E1` |
| C26-E2 | E 명세 작성 | ★★★ | 2단계 커밋 축소판 | `.\scripts\exercise.ps1 C26-E2` |

### C26-E1. 식사하는 철학자

교착 상태를 찾고 고친 명세를 증명합니다.

- 목표: C26-O2
- 스텁: `CsCheckBook.C26.Exercises.C26Exercises.Dining_philosophers`

### C26-E2. 2단계 커밋 축소판

2단계 커밋 축소판을 명세로 옮깁니다.

- 목표: C26-O1, C26-O2
- 스텁: `CsCheckBook.C26.Exercises.C26Exercises.Two_phase_commit`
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

- <a id="src-blockingqueue-spec"></a>`src:blockingqueue-spec` — `Tests/Specs/BlockingQueueSpec.cs` BlockingQueue 명세
- <a id="src-fencing-spec"></a>`src:fencing-spec` — `Tests/Specs/FencingSpec.cs` Fencing 토큰 명세
- <a id="src-refreshcache-spec"></a>`src:refreshcache-spec` — `Tests/Specs/RefreshCacheSpec.cs` RefreshCache 명세
- <a id="src-spec-md"></a>`src:spec-md` — `docs/Spec.md` Spec 사용 설명서
<!-- /GENERATED -->
