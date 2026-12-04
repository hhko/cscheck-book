<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C01. 기존 테스트의 한계와 PBT가 필요한 이유

> Part 1. 속성 기반 테스트 첫걸음 · 상태 `verified` · 실습 [`labs/C01-why-pbt`](../../labs/C01-why-pbt/README.md) · 선수 장 [C00](C00-setup.md)

## 목적

예제 기반 테스트가 무엇을 보장하고 무엇을 놓치는지 코드로 확인하고, 속성 기반 테스트가 그 틈을 어떻게 메우는지 이해합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C01-O1 | 예제 기반 테스트의 한계(선택 편향, 경계값 누락, 조합 폭발, 공유된 오해)를 코드로 확인합니다. |
| C01-O2 | 통과하는 예제 테스트와 100% 라인 커버리지에도 남는 버그(중간값 계산의 정수 오버플로, 서로게이트 쌍을 자르는 문자열 절단)를 속성 하나로 찾습니다. |
| C01-O3 | 뮤턴트 검출 수로 예제 테스트와 속성의 강도를 비교합니다. |
| C01-O4 | PBT가 더하는 것(규칙 서술, 입력 자동 탐색, 축소, 시드 재현)과 비용, 예제 테스트가 더 나은 경우를 설명합니다. |
| C01-O5 | CsCheck가 지원하는 테스트 스타일(random, model-based, metamorphic, parallel, regression, performance, spec)과 교재의 학습 경로를 파악합니다. |

## 배경

예제 기반 테스트는 작성자가 떠올린 입력만 검사합니다. 테스트가 모두 통과하고 라인 커버리지가 100%여도, 작성자와 구현이 같은 오해를 공유하면 버그는 남습니다. 속성 기반 테스트는 QuickCheck(1999)에서 시작해 FsCheck, Hedgehog를 거쳐 CsCheck로 이어졌습니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [예제 기반 테스트](../appendix/E-glossary.md#t-example-based-testing) | example-based testing | 작성자가 고른 입력과 기대 출력을 하나씩 적어 검사하는 테스트. |
| [속성 기반 테스트](../appendix/E-glossary.md#t-property-based-testing) | property-based testing | 입력 전체에 대해 성립해야 하는 규칙을 적고, 입력은 생성기가 무작위로 만들어 검사하는 테스트. |
| [테스트 대상](../appendix/E-glossary.md#t-sut) | system under test | 테스트가 검증하는 코드. |
| [선택 편향](../appendix/E-glossary.md#t-selection-bias) | selection bias | 작성자가 떠올린 입력만 검사해서 생기는 사각지대. |
| [경계값](../appendix/E-glossary.md#t-boundary-value) | boundary value | 범위의 양 끝과 그 바로 안팎의 값. 버그가 몰리는 곳입니다. |
| [조합 폭발](../appendix/E-glossary.md#t-combinatorial-explosion) | combinatorial explosion | 입력 차원이 늘수록 검사할 조합 수가 기하급수적으로 늘어나는 현상. |
| [라인 커버리지](../appendix/E-glossary.md#t-line-coverage) | line coverage | 테스트가 실행한 코드 줄의 비율. 실행했다는 사실만 알려 주고 검증 강도는 알려 주지 않습니다. |
| [뮤턴트](../appendix/E-glossary.md#t-mutant) | mutant | 테스트 강도를 재려고 원래 코드에 작은 결함을 일부러 넣은 변형. |
| [뮤테이션 테스트](../appendix/E-glossary.md#t-mutation-testing) | mutation testing | 뮤턴트를 만들어 테스트가 몇 개를 잡는지로 테스트 스위트의 강도를 재는 방법. |
| [테스트 오라클](../appendix/E-glossary.md#t-test-oracle) | test oracle | 올바른 결과를 알려 주는 기준. 단순한 참조 구현이나 이전 버전이 흔한 예입니다. |
| [무작위 테스트](../appendix/E-glossary.md#t-random-testing) | random testing | 무작위로 생성한 입력으로 코드를 실행해 검사하는 테스트. 속성 기반 테스트의 바탕입니다. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A·FAQ

### 자주 묻는 질문

**C01-F1. 예제 테스트를 모두 지워야 하나요?**

아닙니다. 예제 테스트는 문서 역할과 특정 회귀 고정에 좋습니다. PBT는 규칙을 검사하고, 찾은 반례는 예제 테스트로 남겨 함께 씁니다.

**C01-F2. 라인 커버리지가 100%면 충분하지 않나요?**

커버리지는 코드가 실행되었다는 사실만 알려 줍니다. 결과를 제대로 검사했는지는 뮤턴트 검출 수로 확인해야 합니다.

<sub>확인 테스트: `CsCheckBook.C01.Facts.C01Facts.Full_line_coverage_examples_leave_mutants_alive`</sub>
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C01-E1 | A 속성 작성 | ★☆☆ | 중간값 속성 쓰기 | `.\scripts\exercise.ps1 C01-E1` |
| C01-E2 | D 속성 강도 | ★★☆ | 예제 테스트보다 강한 속성 | `.\scripts\exercise.ps1 C01-E2` |

### C01-E1. 중간값 속성 쓰기

중간값이 두 값 사이에 있다는 속성으로 예제 테스트가 놓친 버그를 찾습니다.

- 목표: C01-O2
- 스텁: `CsCheckBook.C01.Exercises.C01E1_MidpointPropertyExercise.Midpoint_lies_between_its_inputs`

### C01-E2. 예제 테스트보다 강한 속성

문자열 자르기의 뮤턴트를 모두 잡는 속성을 작성합니다.

- 목표: C01-O3
- 스텁: `CsCheckBook.C01.Exercises.C01E2_StrongerThanExamplesExercise.Property_kills_all_truncate_mutants`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례·함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 직접 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처·더 읽을거리

- <a id="src-gettingstarted-why"></a>`src:gettingstarted-why` — `docs/GettingStarted.md:5-32` 예제 테스트와 함께 PBT를 쓰는 이유
- <a id="src-gettingstarted-when"></a>`src:gettingstarted-when` — `docs/GettingStarted.md:113-117` CsCheck를 쓸 상황
- <a id="src-why-md"></a>`src:why-md` — `docs/Why.md` CsCheck를 만든 이유
- <a id="src-comparison-md"></a>`src:comparison-md` — `docs/Comparison.md` 다른 PBT 라이브러리와 비교(축소 방식, 버전 간 시드 호환)
- <a id="src-readme-intro"></a>`src:readme-intro` — `README.md` README 머리말과 기능 개요
<!-- /GENERATED -->
