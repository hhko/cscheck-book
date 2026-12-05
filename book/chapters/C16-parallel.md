<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C16. 병렬, 동시성 테스트

> Part 4. 상태가 있는 시스템, 상태 `verified`, 실습 [`labs/C16-parallel`](../../labs/C16-parallel/README.md), 선수 장 [C15](C15-metamorphic.md)

## 목적

동시 실행 결과의 선형화 가능성을 검사하는 법을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C16-O1 | 선형화 가능성의 의미를 설명합니다. |
| C16-O2 | SampleParallel 기본형과 모델 버전을 사용합니다. |
| C16-O3 | replay와 스레드 접미사가 붙은 시드로 실패를 재생합니다. |
| C16-O4 | 경쟁 조건 버그를 찾아 고칩니다. |

## 배경

동시성 버그는 드물게 나타나고 재현이 어렵습니다. SampleParallel은 순차 접두부와 병렬 연산을 생성해 선형화 가능성을 검사하고, 실패를 재생합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [선형화 가능성](../appendix/E-glossary.md#t-linearizability) | linearizability | 동시 실행 결과가 연산들을 어떤 순서로 하나씩 실행한 결과와 같다는 성질. |
| [경쟁 조건](../appendix/E-glossary.md#t-race-condition) | race condition | 실행 순서에 따라 결과가 달라지는 동시성 결함. |
| [재생](../appendix/E-glossary.md#t-replay) | replay | 실패한 병렬 실행을 시드와 스레드 순서로 다시 실행하는 일. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C16-F1. 병렬 테스트 실패를 재현하려면 어떻게 하나요?**

실패 메시지의 시드(스레드 순서 접미사 포함)를 replay로 넘겨 같은 실행을 재생합니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C16-E1 | B 버그 사냥 | ★★☆ | 경쟁 카운터 | `.\scripts\exercise.ps1 C16-E1` |
| C16-E2 | B 버그 사냥 | ★★★ | 락 없는 스택 | `.\scripts\exercise.ps1 C16-E2` |
| C16-E3 | A 속성 작성 | ★★☆ | 모델 버전 병렬 테스트 | `.\scripts\exercise.ps1 C16-E3` |

### C16-E1. 경쟁 카운터

SampleParallel로 경쟁 조건을 찾습니다.

- 목표: C16-O2, C16-O4
- 스텁: `CsCheckBook.C16.Exercises.C16Exercises.Racy_counter_is_not_linearizable`

### C16-E2. 락 없는 스택

락 없는 스택의 선형화 위반을 찾고 재생합니다.

- 목표: C16-O3, C16-O4
- 스텁: `CsCheckBook.C16.Exercises.C16Exercises.Lock_free_stack_race_and_replay`

### C16-E3. 모델 버전 병렬 테스트

모델을 둔 SampleParallel을 작성합니다.

- 목표: C16-O1, C16-O2
- 스텁: `CsCheckBook.C16.Exercises.C16Exercises.Model_version_parallel_test`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-009** 병렬 테스트 실패는 replay로 재생해 확인합니다.
  - 이유: 동시성 실패는 다시 돌리면 사라질 수 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#13 | improved | Improved SampleParallel speed with a model: replaying the model no longer starts a thread each time. |
| rel:5.0.0#22 | fixed | Fixed SampleParallel false failures and seed replay. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-checktests-sampleparallel-dictionary"></a>`src:checktests-sampleparallel-dictionary`: `Tests/CheckTests.cs:589-600` SampleParallel 기본
- <a id="src-checktests-sampleparallel-replay"></a>`src:checktests-sampleparallel-replay`: `Tests/CheckTests.cs:846-853` 병렬 실패 재생
<!-- /GENERATED -->
