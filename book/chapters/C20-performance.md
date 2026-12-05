<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C20. 성능 테스트

> Part 5. 회귀, 동등성, 성능, 상태 `verified`, 실습 [`labs/C20-performance`](../../labs/C20-performance/README.md), 선수 장 [C19](C19-equality.md)

## 목적

Faster로 두 구현의 속도를 통계적으로 비교하는 법을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C20-O1 | Faster를 실행하고 출력(배율, sigma)을 해석합니다. |
| C20-O2 | repeat, timeout, raiseexception과 EqualSkip, IInvoke를 사용합니다. |
| C20-O3 | FasterAsync로 비동기 코드를 비교합니다. |
| C20-O4 | 계층형 컴파일과 warmUp, allocAll로 측정을 정확하게 합니다. |

## 배경

성능 측정은 잡음이 많습니다. Faster는 두 구현을 번갈아 실행하고 부호 검정으로 어느 쪽이 빠른지 판단합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [부호 검정](../appendix/E-glossary.md#t-sign-test) | sign test | 두 측정값 중 어느 쪽이 큰 횟수로 차이를 판단하는 통계 검정. Faster가 씁니다. |
| [시그마](../appendix/E-glossary.md#t-sigma) | sigma | 결론을 내리는 데 필요한 통계적 확신의 정도. |
| [계층형 컴파일](../appendix/E-glossary.md#t-tiered-compilation) | tiered compilation | .NET이 처음에는 빠르게 덜 최적화된 코드를 만들고 자주 쓰는 코드를 다시 최적화하는 방식. |
| [예열](../appendix/E-glossary.md#t-warm-up) | warm-up | 측정 전에 코드를 미리 실행해 JIT 최적화를 끝내는 일. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C20-F1. Faster 결과가 실행마다 다릅니다.**

성능 측정은 잡음이 있습니다. Release 빌드, warmUp, 충분한 sigma로 판단하고 수치는 예시로만 인용합니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C20-E1 | A 속성 작성 | ★★☆ | 두 구현 비교 | `.\scripts\exercise.ps1 C20-E1` |
| C20-E2 | A 속성 작성 | ★★☆ | 측정 위생 | `.\scripts\exercise.ps1 C20-E2` |

### C20-E1. 두 구현 비교

Faster로 두 합계 구현을 비교합니다.

- 목표: C20-O1, C20-O2
- 스텁: `CsCheckBook.C20.Exercises.C20Exercises.Compare_two_sums`

### C20-E2. 측정 위생

warmUp과 allocAll로 측정을 정확하게 합니다.

- 목표: C20-O3, C20-O4
- 스텁: `CsCheckBook.C20.Exercises.C20Exercises.Measurement_hygiene`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-011** 성능 비교는 Release 빌드와 warmUp으로 하고 수치는 예시로만 인용합니다.
  - 이유: 측정 환경에 따라 결과가 달라집니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#4 | added | Added Faster warmUp, Check.WarmUp and CsCheck_WarmUp: wait for tiered compilation to finish before measuring. |
| rel:5.0.0#16 | improved | Improved Faster output: it shows the JIT mode, and warns when the code may be unoptimised tier 0. |
| rel:5.0.0#32 | fixed | Fixed Gen Faster favouring slower on large inputs: each function now gets its own freshly generated copy. |
| rel:5.0.0#33 | fixed | Fixed FasterAsync for 8-tuple Gens having no writeLine. |
| rel:5.0.0#34 | fixed | Fixed Faster returning before its threads stopped, and holding thread-pool threads for the whole run. |
| rel:5.0.0#35 | fixed | Fixed Faster with a seed replaying the same inputs on every thread. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-checktests-faster-matrix"></a>`src:checktests-faster-matrix`: `Tests/CheckTests.cs:138-148` Faster 기본 예
- <a id="src-checktests-faster-warmup"></a>`src:checktests-faster-warmup`: `Tests/CheckTests.cs:626-638` Faster warmUp
- <a id="src-perf-md"></a>`src:perf-md`: `plugins/cscheck/skills/writing-cscheck-tests/references/performance.md` 성능 테스트 권고
<!-- /GENERATED -->
