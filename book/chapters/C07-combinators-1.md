<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C07. 조합 I: Select, Where, OneOf, Frequency

> Part 2. 생성기 완전 정복, 상태 `verified`, 실습 [`labs/C07-combinators-1`](../../labs/C07-combinators-1/README.md), 선수 장 [C06](C06-collection-generators.md)

## 목적

생성기를 변환하고 조합하고 거르고 섞는 기본 조합자를 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C07-O1 | Select로 값을 변환하고 생성기 2~16개를 조합합니다. |
| C07-O2 | Where와 WhereLimit을 쓰고, 필터 대신 생성으로 조건을 만족시킵니다. |
| C07-O3 | OneOf, Frequency로 경계값과 특수 사례를 섞습니다. |
| C07-O4 | Const, Null, Nullable 생성기를 사용합니다. |

## 배경

조합자는 기존 생성기로 새 생성기를 만듭니다. 생성 단계에서 조건을 만족시키는 편이 생성 후 거르는 것보다 빠르고 분포도 덜 왜곡됩니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [조합자](../appendix/E-glossary.md#t-combinator) | combinator | 생성기를 받아 새 생성기를 만드는 함수. Select, Where, SelectMany 등이 있습니다. |
| [필터링](../appendix/E-glossary.md#t-filtering) | filtering | 조건에 맞지 않는 생성값을 버리는 일. 너무 많이 버리면 느려지고 분포가 왜곡됩니다. |
| [가중 선택](../appendix/E-glossary.md#t-weighted-choice) | weighted choice | 가중치에 비례하는 확률로 여러 생성기 중 하나를 고르는 일. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C07-F1. Where를 많이 쓰면 어떻게 되나요?**

조건에 맞는 값을 찾을 때까지 다시 생성하므로 느려지고 분포가 왜곡됩니다. 가능하면 Select로 조건을 만족하는 값을 직접 만듭니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C07-E1 | A 속성 작성 | ★☆☆ | 배송비 속성 | `.\scripts\exercise.ps1 C07-E1` |
| C07-E2 | B 버그 사냥 | ★★☆ | 배송비 경계 버그 | `.\scripts\exercise.ps1 C07-E2` |
| C07-E3 | C 생성기 설계 | ★★☆ | Where 없이 만들기 | `.\scripts\exercise.ps1 C07-E3` |

### C07-E1. 배송비 속성

배송비의 단조성 속성을 작성합니다.

- 목표: C07-O1
- 스텁: `CsCheckBook.C07.Exercises.C07Exercises.Shipping_fee_is_monotone`

### C07-E2. 배송비 경계 버그

OneOf로 경계값을 섞어 버그를 찾습니다.

- 목표: C07-O3
- 스텁: `CsCheckBook.C07.Exercises.C07Exercises.Boundary_values_break_the_fee_bug`

### C07-E3. Where 없이 만들기

Where로 거르던 생성기를 Select로 다시 만듭니다.

- 목표: C07-O2
- 스텁: `CsCheckBook.C07.Exercises.C07Exercises.Multiples_of_seven_without_Where`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-003** 조건은 Where로 거르기보다 Select로 만족하는 값을 직접 만듭니다.
  - 이유: 필터는 느리고 분포를 왜곡합니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#6 | added | Added Gen.Select overloads for 9 to 16 generators. |
| rel:5.0.0#25 | fixed | Fixed Gen.Frequency with negative weights or totals over int.MaxValue. |
| rel:5.0.0#39 | breaking | OneOfConst and FrequencyConst are now OneOf and Frequency overloads. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-gentests-frequency"></a>`src:gentests-frequency`: `Tests/GenTests.cs:1144-1155` Frequency 생성기
- <a id="src-gentests-oneof-const"></a>`src:gentests-oneof-const`: `Tests/GenTests.cs:1132-1136` OneOf 상수 오버로드(5.0에서 OneOfConst 통합)
- <a id="src-gentests-select-9-16"></a>`src:gentests-select-9-16`: `Tests/GenTests.cs:1020-1033` Select 9~16 오버로드
<!-- /GENERATED -->
