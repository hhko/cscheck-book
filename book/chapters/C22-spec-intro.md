<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C22. Spec 입문

> Part 6. 명세(Spec) 테스트, 상태 `verified`, 실습 [`labs/C22-spec-intro`](../../labs/C22-spec-intro/README.md), 선수 장 [C21](C21-bigo-and-causal.md)

## 목적

요구사항을 상태 기계로 옮기고 전수 탐색으로 증명합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C22-O1 | Spec.From, Action, Terminal로 요구사항을 상태 기계로 옮깁니다. |
| C22-O2 | Invariant, Reachable, Never, Rule 요구사항과 Print를 사용합니다. |
| C22-O3 | Check.Exhaustive 결과(SpecReport)를 읽고 상태, 전이 수를 테스트에 고정합니다. |
| C22-O4 | Check.Mermaid로 상태도를 문서에 넣습니다. |

## 배경

문서의 요구사항을 테스트로 옮기면 그 테스트가 문서와 코드를 함께 검증합니다. 상태 공간이 작으면 전수 탐색으로 모든 경우를 증명할 수 있습니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [명세](../appendix/E-glossary.md#t-specification) | specification | 시스템이 지켜야 할 동작을 상태와 요구사항으로 적은 것. CsCheck에서는 Spec<S>입니다. |
| [상태 기계](../appendix/E-glossary.md#t-state-machine) | state machine | 상태와 상태 사이의 전이로 동작을 표현한 모델. |
| [요구사항](../appendix/E-glossary.md#t-requirement) | requirement | 명세가 검사하는 조건 하나. ID와 문서 인용문을 함께 적습니다. |
| [모델 검사](../appendix/E-glossary.md#t-model-checking) | model checking | 상태 기계의 도달 가능한 상태를 모두 탐색해 요구사항을 증명하는 방법. |
| [전수 탐색](../appendix/E-glossary.md#t-exhaustive-search) | exhaustive search | 도달 가능한 모든 상태와 전이를 빠짐없이 방문하는 탐색. |
| [상태 공간](../appendix/E-glossary.md#t-state-space) | state space | 명세에서 도달할 수 있는 모든 상태의 집합. |
| [교착 상태](../appendix/E-glossary.md#t-deadlock) | deadlock | 종료 상태가 아닌데 할 수 있는 동작이 하나도 없는 상태. |
| [종료 상태](../appendix/E-glossary.md#t-terminal-state) | terminal state | 동작이 끝나는 것이 의도된 상태. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C22-F1. 상태 공간이 크면 전수 탐색을 못 하나요?**

Boundary로 탐색 경계를 정하거나 Check.Sample로 표본 탐색을 합니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C22-E1 | E 명세 작성 | ★★☆ | 신호등 명세 | `.\scripts\exercise.ps1 C22-E1` |
| C22-E2 | E 명세 작성 | ★★☆ | 주문 상태 명세 | `.\scripts\exercise.ps1 C22-E2` |

### C22-E1. 신호등 명세

신호등 상태 기계를 명세로 옮겨 증명합니다.

- 목표: C22-O1, C22-O2, C22-O3
- 스텁: `CsCheckBook.C22.Exercises.C22Exercises.Traffic_light_spec`

### C22-E2. 주문 상태 명세

주문 상태 기계의 상태, 전이 수를 고정합니다.

- 목표: C22-O1, C22-O3, C22-O4
- 스텁: `CsCheckBook.C22.Exercises.C22Exercises.Order_state_spec`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-012** 전수 탐색 결과의 상태, 전이 수를 테스트에 고정합니다.
  - 이유: 명세가 조용히 작아지거나 커지는 것을 잡습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#3 | added | Added a Self-loops column and SpecReport.Deadlock to Spec reports. |
| rel:5.0.0#45 | breaking | Spec checks return SpecReport<S>, Exhaustive takes writeLine first, and AtMost<T> takes times after over. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-specintro-exhaustive"></a>`src:specintro-exhaustive`: `Tests/Specs/SpecIntroTests.cs:101-114` Spec 입문: 전수 탐색 증명
- <a id="src-specintro-mermaid"></a>`src:specintro-mermaid`: `Tests/Specs/SpecIntroTests.cs:155-172` Spec 입문: Mermaid 상태도
- <a id="src-spec-md"></a>`src:spec-md`: `docs/Spec.md` Spec 사용 설명서
<!-- /GENERATED -->
