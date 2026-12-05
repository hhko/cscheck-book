<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C03. 실패, 축소, 시드 재현

> Part 1. 속성 기반 테스트 첫걸음, 상태 `verified`, 실습 [`labs/C03-failure-shrinking-seed`](../../labs/C03-failure-shrinking-seed/README.md), 선수 장 [C02](C02-from-examples-to-rules.md)

## 목적

실패 메시지를 읽고, 같은 실패를 재현하고, 더 단순한 반례를 얻는 법을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C03-O1 | 실패 메시지(seed, shrinks, skipped, total, 마지막 줄의 반례)를 해석합니다. |
| C03-O2 | seed: 인자와 CsCheck_Seed로 실패를 재현하고 축소를 이어 갑니다. |
| C03-O3 | print:로 반례 출력을 읽기 쉽게 바꾸고, InnerException으로 원래 예외를 확인합니다. |
| C03-O4 | 반례를 예제 테스트로 승격하고, Where로 반례를 제외해 다른 종류의 실패를 찾습니다. |

## 배경

예제 테스트의 실패와 달리 PBT의 실패 입력은 생성된 값입니다. 같은 실패를 재현할 수 있어야 고칠 수 있고, 반례가 단순할수록 원인을 빨리 찾습니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [축소](../appendix/E-glossary.md#t-shrinking) | shrinking | 실패한 입력을, 실패를 유지한 채 더 단순한 입력으로 줄이는 과정. |
| [시드](../appendix/E-glossary.md#t-seed) | seed | 난수 생성기의 시작 상태. 실패 메시지의 시드로 같은 입력을 다시 만들 수 있습니다. |
| [건너뜀](../appendix/E-glossary.md#t-skipped) | skipped | 축소 중 이미 찾은 반례보다 크다고 판단해 검사하지 않은 후보의 수. 오류가 아닙니다. |
| [재현](../appendix/E-glossary.md#t-reproduction) | reproduction | 실패를 같은 입력으로 다시 일으키는 일. 시드가 있으면 결정적으로 재현됩니다. |
| [최소 반례](../appendix/E-glossary.md#t-minimal-counterexample) | minimal counterexample | 축소가 찾은 가장 단순한 반례. 실패 메시지의 마지막 줄에 나옵니다. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C03-F1. 실패 메시지의 skipped는 오류인가요?**

아닙니다. 축소 중 이미 찾은 반례보다 크다고 판단해 검사하지 않은 후보의 수입니다.

**C03-F2. CI에서 실패한 테스트를 로컬에서 재현하려면 어떻게 하나요?**

실패 메시지의 시드를 seed: 인자나 CsCheck_Seed 환경변수로 넘기면 같은 입력이 다시 만들어집니다.

<sub>확인 테스트: `CsCheckBook.C03.Facts.C03Facts.Seed_recreates_the_same_input`</sub>
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C03-E1 | B 버그 사냥 | ★☆☆ | 거리 계산 버그 | `.\scripts\exercise.ps1 C03-E1` |
| C03-E2 | B 버그 사냥 | ★★☆ | 버전 비교 버그 | `.\scripts\exercise.ps1 C03-E2` |
| C03-E3 | A 속성 작성 | ★★☆ | 시드로 재현하기 | `.\scripts\exercise.ps1 C03-E3` |

### C03-E1. 거리 계산 버그

실패 메시지를 읽고 최소 반례를 확인합니다.

- 목표: C03-O1, C03-O2
- 스텁: `CsCheckBook.C03.Exercises.C03Exercises.Distance_bug_counterexample_overflows_int`

### C03-E2. 버전 비교 버그

반례를 예제 테스트로 승격합니다.

- 목표: C03-O1, C03-O4
- 스텁: `CsCheckBook.C03.Exercises.C03Exercises.Version_bug_counterexample_becomes_an_example`

### C03-E3. 시드로 재현하기

시드를 고정해 같은 실패를 재현하고 print로 출력합니다.

- 목표: C03-O2, C03-O3
- 스텁: `CsCheckBook.C03.Exercises.C03Exercises.Seed_replays_and_print_formats_the_counterexample`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-006** 실패 메시지의 시드로 재현한 뒤 원인을 고칩니다.
  - 이유: 재현 없이 고치면 고쳐졌는지 확인할 수 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#14 | improved | Improved CsCheckException: InnerException is set, and the stack trace points at the test. |
| rel:5.0.0#21 | fixed | Fixed Sample hiding failures and printing the wrong value when the generator throws. |
| rel:5.0.0#52 | breaking | CsCheckException.Message no longer includes the inner exception's message. |
| rel:5.0.0#53 | breaking | Seeds and Check.Hash expected values change for Gen.Decimal, Gen.Double, Gen.Float. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-gentests-abs-minvalue"></a>`src:gentests-abs-minvalue`: `Tests/GenTests.cs:489-494` Math.Abs(int.MinValue) 반례를 찾는 테스트
- <a id="src-checktests-throwing-generator-seed"></a>`src:checktests-throwing-generator-seed`: `Tests/CheckTests.cs:332-346` 생성기 예외도 시드로 재현
- <a id="src-comparison-md"></a>`src:comparison-md`: `docs/Comparison.md` 다른 PBT 라이브러리와 비교(축소 방식, 버전 간 시드 호환)
<!-- /GENERATED -->
