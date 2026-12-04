<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C17. 비동기 코드 테스트

> Part IV. 상태가 있는 시스템 · 상태 `verified` · 실습 [`labs/C17-async`](../../labs/C17-async/README.md) · 선수 장 [C16](C16-parallel.md)

## 목적

비동기 코드를 표본 검사와 모델 기반으로 검사하는 법을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C17-O1 | SampleAsync의 여러 형태를 사용합니다. |
| C17-O2 | SampleModelBasedAsync와 비동기 연산을 사용합니다. |
| C17-O3 | 중복 호출 병합 캐시를 검증하고, Gen.Operation에 async 람다를 쓰면 안 되는 이유를 설명합니다. |

## 배경

async 코드는 대기 중 다른 작업이 끼어듭니다. SampleAsync와 SampleModelBasedAsync는 Task를 돌려주는 속성과 연산을 지원합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [중복 호출 병합](../appendix/E-glossary.md#t-single-flight) | single-flight | 같은 키에 대한 동시 요청을 한 번의 실제 호출로 합치는 기법. |
| [캐시 쇄도](../appendix/E-glossary.md#t-cache-stampede) | cache stampede | 캐시가 비는 순간 많은 요청이 동시에 원본을 호출하는 현상. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A·FAQ

### 자주 묻는 질문

**C17-F1. Gen.Operation에 async 람다를 쓸 수 있나요?**

CsCheck 5.0부터 컴파일 오류입니다. 비동기 연산은 GenOperationAsync.Create와 SampleModelBasedAsync를 씁니다.

<sub>확인 테스트: `CsCheckBook.C17.Facts.C17Facts.Async_lambda_in_Gen_Operation_is_a_compile_error`</sub>
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C17-E1 | A 속성 작성 | ★★☆ | 비동기 저장소 | `.\scripts\exercise.ps1 C17-E1` |
| C17-E2 | B 버그 사냥 | ★★★ | 중복 호출 병합 | `.\scripts\exercise.ps1 C17-E2` |

### C17-E1. 비동기 저장소

SampleAsync로 비동기 저장소를 검사합니다.

- 목표: C17-O1, C17-O2
- 스텁: `CsCheckBook.C17.Exercises.C17Exercises.Async_store_properties`

### C17-E2. 중복 호출 병합

중복 호출 병합 캐시의 버그를 찾습니다.

- 목표: C17-O3
- 스텁: `CsCheckBook.C17.Exercises.C17Exercises.Single_flight_bug`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례·함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#42 | removed | Removed GenOperationAsync<T>. Gen.Operation with an async lambda is a compile error. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처·더 읽을거리

- <a id="src-cachetests-stampede"></a>`src:cachetests-stampede` — `Tests/CacheTests.cs:30-54` 캐시 쇄도 없음 검증
- <a id="src-checktests-modelbasedasync"></a>`src:checktests-modelbasedasync` — `Tests/CheckTests.cs:396-405` 비동기 모델 기반 테스트
<!-- /GENERATED -->
