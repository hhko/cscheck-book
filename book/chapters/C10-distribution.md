<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C10. 분포 확인

> Part 2. 생성기 완전 정복, 상태 `verified`, 실습 [`labs/C10-distribution`](../../labs/C10-distribution/README.md), 선수 장 [C09](C09-domain-and-recursive.md)

## 목적

생성기가 의도한 분포를 내는지 확인하는 법을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C10-O1 | classify로 분포 표를 출력하고 "/"로 중첩한 라벨을 읽습니다. |
| C10-O2 | Check.ChiSquared로 분포를 통계적으로 검정합니다. |
| C10-O3 | gen.Single()로 생성값을 미리 봅니다. |

## 배경

1%로만 나오는 입력 형태는 100회 반복에서 63%의 확률로 한 번 이상 나오고, 37%의 확률로 아예 나오지 않습니다. 분포를 확인하지 않은 생성기는 검사하지 못하는 영역을 숨깁니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [분류 표](../appendix/E-glossary.md#t-classify) | classify | 표본을 라벨로 분류해 각 경우가 얼마나 나왔는지 보여 주는 표. |
| [카이제곱 검정](../appendix/E-glossary.md#t-chi-squared-test) | chi-squared test | 관측 빈도가 기대 빈도와 맞는지 판단하는 통계 검정. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C10-F1. 1%로만 나오는 입력은 100회 반복에서 한 번이라도 나오나요?**

약 63% 확률로 한 번 이상 나오고, 약 37% 확률로 한 번도 나오지 않습니다.

<sub>확인 테스트: `CsCheckBook.C10.Facts.C10Facts.One_percent_input_is_missed_by_100_iterations_about_37_percent_of_the_time`</sub>
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C10-E1 | C 생성기 설계 | ★☆☆ | 분류 표 읽기 | `.\scripts\exercise.ps1 C10-E1` |
| C10-E2 | C 생성기 설계 | ★★☆ | 카이제곱 검정 | `.\scripts\exercise.ps1 C10-E2` |
| C10-E3 | B 버그 사냥 | ★★★ | 편향된 표본 추출 | `.\scripts\exercise.ps1 C10-E3` |

### C10-E1. 분류 표 읽기

classify로 생성기 분포를 확인합니다.

- 목표: C10-O1
- 스텁: `CsCheckBook.C10.Exercises.C10Exercises.Classify_a_string_generator`

### C10-E2. 카이제곱 검정

ChiSquared로 생성기 분포를 검정합니다.

- 목표: C10-O2
- 스텁: `CsCheckBook.C10.Exercises.C10Exercises.Bool_generator_is_fair`

### C10-E3. 편향된 표본 추출

분포 검정으로 저수지 표본 추출의 편향을 찾습니다.

- 목표: C10-O2
- 스텁: `CsCheckBook.C10.Exercises.C10Exercises.Chi_squared_finds_the_reservoir_bias`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-004** 새 생성기는 classify로 분포를 확인합니다.
  - 이유: 드물게 나오는 경우는 거의 검사되지 않습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#17 | improved | Improved Check.ChiSquared with Wilson-Hilferty correction. |
| rel:5.0.0#24 | fixed | Fixed classify tables: Op1 counting Op10, a throwing writeLine, and overflow on long runs. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-checktests-chisquared"></a>`src:checktests-chisquared`: `Tests/CheckTests.cs:933-938` 카이제곱 검정
- <a id="src-gentests-bool-distribution"></a>`src:gentests-bool-distribution`: `Tests/GenTests.cs:25-33` Bool 분포 검정
<!-- /GENERATED -->
