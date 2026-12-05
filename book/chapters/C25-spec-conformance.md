<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C25. 구현 적합성

> Part 6. 명세(Spec) 테스트, 상태 `verified`, 실습 [`labs/C25-spec-conformance`](../../labs/C25-spec-conformance/README.md), 선수 장 [C24](C24-spec-faults.md)

## 목적

실제 구현이 명세를 따르는지 Conform, ConformExhaustive로 검증합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C25-O1 | Conform으로 구현을 명세의 무작위 트레이스에 따라 실행하고 Transition을 해석합니다. |
| C25-O2 | ConformExhaustive와 clone:으로 모든 전이에서 구현을 검사합니다. |
| C25-O3 | 구현의 비결정성을 다룹니다. |
| C25-O4 | GenTrace와 Trace로 트레이스를 직접 생성하고 출력합니다. |

## 배경

명세를 증명해도 구현은 명세와 다르게 동작할 수 있습니다. 의존 방향은 구현 → 명세 → 테스트이며, 테스트가 둘을 연결합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [적합성](../appendix/E-glossary.md#t-conformance) | conformance | 구현이 명세의 전이를 그대로 따르는 성질. |
| [트레이스](../appendix/E-glossary.md#t-trace) | trace | 초기 상태에서 시작한 전이의 나열. |
| [비결정성](../appendix/E-glossary.md#t-nondeterminism) | nondeterminism | 같은 상태와 동작에서 여러 결과가 가능한 성질. |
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
| C25-E1 | E 명세 작성 | ★★☆ | 큐 적합성 | `.\scripts\exercise.ps1 C25-E1` |
| C25-E2 | B 버그 사냥 | ★★★ | 큐 off-by-one | `.\scripts\exercise.ps1 C25-E2` |

### C25-E1. 큐 적합성

Conform으로 큐 구현이 명세를 따르는지 검사합니다.

- 목표: C25-O1, C25-O2
- 스텁: `CsCheckBook.C25.Exercises.C25Exercises.Queue_conformance`

### C25-E2. 큐 off-by-one

ConformExhaustive로 구현 버그를 찾습니다.

- 목표: C25-O2
- 스텁: `CsCheckBook.C25.Exercises.C25Exercises.Queue_off_by_one`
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
| rel:5.0.0#2 | added | Added Spec.ConformExhaustive: checks an implementation on every transition of the proof. |
| rel:5.0.0#10 | improved | Improved Spec Sample, Conform and parallel Exhaustive speed. |
| rel:5.0.1#2 | improved | Improved Spec.ConformExhaustive now fully parallel. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-blockingqueue-tests"></a>`src:blockingqueue-tests` — `Tests/Specs/BlockingQueueTests.cs` BlockingQueue 명세 테스트와 적합성
- <a id="src-spec-md"></a>`src:spec-md` — `docs/Spec.md` Spec 사용 설명서
<!-- /GENERATED -->
