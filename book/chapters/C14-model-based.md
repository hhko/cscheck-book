<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C14. 모델 기반 테스트

> Part 4. 상태가 있는 시스템, 상태 `verified`, 실습 [`labs/C14-model-based`](../../labs/C14-model-based/README.md), 선수 장 [C13](C13-settings-ci-logging.md)

## 목적

실제 구현과 단순한 모델에 같은 연산을 적용해 비교하는 테스트를 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C14-O1 | SampleModelBased와 Gen.Operation으로 모델 기반 테스트를 작성합니다. |
| C14-O2 | Check.Equal과 EqualUnordered의 비교 의미를 이해합니다. |
| C14-O3 | 반환값은 연산 안에서 검사하고, print와 classify로 연산 커버리지를 확인합니다. |

## 배경

상태가 있는 객체는 연산 순서에 따라 버그가 드러납니다. 모델 기반 테스트는 연산 순서를 생성하고 축소해 버그를 일으키는 최소 순서를 찾습니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [모델 기반 테스트](../appendix/E-glossary.md#t-model-based-testing) | model-based testing | 같은 연산을 실제 구현과 단순한 모델에 적용하고 결과 상태를 비교하는 테스트. |
| [모델](../appendix/E-glossary.md#t-model) | model | 실제 구현과 같은 동작을 하는, 단순하고 믿을 수 있는 대체 구현. |
| [연산](../appendix/E-glossary.md#t-operation) | operation | 모델 기반 테스트에서 실제 구현과 모델에 함께 적용하는 동작 하나. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C14-F1. 연산의 반환값은 어디서 검사하나요?**

연산 람다 안에서 실제 구현과 모델의 반환값을 비교합니다. 최종 상태 비교는 반환값을 보지 않습니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C14-E1 | A 속성 작성 | ★★☆ | 원형 버퍼 모델 | `.\scripts\exercise.ps1 C14-E1` |
| C14-E2 | B 버그 사냥 | ★★☆ | 원형 버퍼 버그 | `.\scripts\exercise.ps1 C14-E2` |
| C14-E3 | B 버그 사냥 | ★★★ | SIEVE 캐시 버그 | `.\scripts\exercise.ps1 C14-E3` |
| C14-E4 | D 속성 강도 | ★★★ | 원형 버퍼 뮤턴트 | `.\scripts\exercise.ps1 C14-E4` |

### C14-E1. 원형 버퍼 모델

원형 버퍼의 모델 기반 테스트를 작성합니다.

- 목표: C14-O1
- 스텁: `CsCheckBook.C14.Exercises.C14Exercises.Ring_buffer_model`

### C14-E2. 원형 버퍼 버그

모델 기반 테스트로 버그의 최소 연산 순서를 찾습니다.

- 목표: C14-O1, C14-O3
- 스텁: `CsCheckBook.C14.Exercises.C14Exercises.Ring_buffer_bug_minimal_operations`

### C14-E3. SIEVE 캐시 버그

SIEVE 캐시의 축출 버그를 찾습니다.

- 목표: C14-O1, C14-O2
- 스텁: `CsCheckBook.C14.Exercises.C14Exercises.Sieve_cache_bug`

### C14-E4. 원형 버퍼 뮤턴트

원형 버퍼의 뮤턴트를 모두 잡습니다.

- 목표: C14-O3
- 스텁: `CsCheckBook.C14.Exercises.C14Exercises.Properties_kill_all_ring_buffer_mutants`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-008** 연산의 반환값은 연산 안에서 모델과 비교합니다.
  - 이유: 최종 상태만 비교하면 반환값 버그를 놓칩니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#11 | improved | Improved SampleModelBased speed: its classify table is counts only. |
| rel:5.0.0#12 | improved | Improved Check.Equal and Check.EqualUnordered speed for sets and bags. |
| rel:5.0.0#20 | fixed | Fixed Check.Equal for dictionaries, ImmutableArray, rank 3+ arrays, ReadOnlySet and strings. |
| rel:5.0.0#23 | fixed | Fixed SampleModelBased writing timed operation tables when only writeLine is set. |
| rel:5.0.0#24 | fixed | Fixed classify tables: Op1 counting Op10, a throwing writeLine, and overflow on long runs. |
| rel:5.0.0#40 | removed | Removed Check.ModelEqual; models default to Check.Equal, so bags count duplicates. |
| rel:5.0.2#1 | fixed | Fixed Check.Equal to compare FrozenSet, FrozenDictionary and subclasses of the known set and dictionary types as unordered collections. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-sievelru-modelbased"></a>`src:sievelru-modelbased`: `Tests/SieveLruCacheTests.cs:86-98` SIEVE LRU 캐시 모델 기반 테스트
- <a id="src-checktests-modelbased-classify"></a>`src:checktests-modelbased-classify`: `Tests/CheckTests.cs:412-429` 모델 기반 테스트의 연산 분류 표
- <a id="src-checktests-equal-bag"></a>`src:checktests-equal-bag`: `Tests/CheckTests.cs:218-223` Check.Equal의 백 비교
<!-- /GENERATED -->
