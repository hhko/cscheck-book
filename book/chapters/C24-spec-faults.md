<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C24. 결함 주입

> Part 6. 명세(Spec) 테스트, 상태 `verified`, 실습 [`labs/C24-spec-faults`](../../labs/C24-spec-faults/README.md), 선수 장 [C23](C23-spec-requirements.md)

## 목적

명세에 결함을 넣어 요구사항이 충분한지 확인합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C24-O1 | Fault를 선언하고 Faults, SampleFaults로 검사합니다. |
| C24-O2 | FaultOutcome, CaughtBy, Unexercised로 결과를 해석합니다. |
| C24-O3 | 퇴화 방지 쌍으로 요구사항이 항상 참이 되는 것을 막습니다. |

## 배경

요구사항이 모두 통과해도 빠진 요구사항이 있을 수 있습니다. 일부러 넣은 결함을 어느 요구사항도 잡지 못하면 그 동작을 지키는 요구사항이 빠진 것입니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [결함 주입](../appendix/E-glossary.md#t-fault-injection) | fault injection | 명세에 일부러 결함을 넣어 요구사항이 그것을 잡는지 확인하는 방법. |
| [결함](../appendix/E-glossary.md#t-fault) | fault | 명세나 구현이 의도와 다르게 동작하게 만드는 오류. |
| [퇴화 방지 쌍](../appendix/E-glossary.md#t-anti-degeneracy) | anti-degeneracy pair | 요구사항이 항상 참이 되는 퇴화를 막으려고 함께 두는 도달 가능성 요구. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C24-F1. 결함이 NotFound로 나오면 무엇을 뜻하나요?**

표본 탐색에서 결함이 적용된 전이를 만나지 못했다는 뜻입니다. 탐색을 늘리거나 전수 탐색을 씁니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C24-E1 | E 명세 작성 | ★★☆ | 결함 표 만들기 | `.\scripts\exercise.ps1 C24-E1` |
| C24-E2 | E 명세 작성 | ★★★ | 빠진 요구사항 | `.\scripts\exercise.ps1 C24-E2` |

### C24-E1. 결함 표 만들기

명세에 결함을 넣고 CaughtBy 표를 고정합니다.

- 목표: C24-O1, C24-O2
- 스텁: `CsCheckBook.C24.Exercises.C24Exercises.Fault_table`

### C24-E2. 빠진 요구사항

잡히지 않는 결함으로 빠진 요구사항을 찾습니다.

- 목표: C24-O2, C24-O3
- 스텁: `CsCheckBook.C24.Exercises.C24Exercises.Missing_requirement`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-013** 요구사항마다 그것을 잡는 결함을 하나 이상 둡니다.
  - 이유: 결함을 잡지 못하는 요구사항은 아무것도 검사하지 않을 수 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#28 | fixed | Fixed an action-scoped Spec.Fault applying to every action in sampled traces. |
| rel:5.0.0#46 | breaking | SampleFaults reports FaultOutcome.NotFound, not NotDetected, for a fault it misses. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-specintro-faults"></a>`src:specintro-faults`: `Tests/Specs/SpecIntroTests.cs:120-124` Spec 입문: 결함이 모두 잡힘
<!-- /GENERATED -->
