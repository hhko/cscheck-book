<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C18. 회귀 테스트

> Part 5. 회귀, 동등성, 성능, 상태 `verified`, 실습 [`labs/C18-regression`](../../labs/C18-regression/README.md), 선수 장 [C17](C17-async.md)

## 목적

Single과 Check.Hash로 결과를 고정해 회귀를 잡는 법을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C18-O1 | Single(predicate)로 조건을 만족하는 예를 찾아 시드로 고정하고, SingleLimit을 이해합니다. |
| C18-O2 | Check.Hash로 결과를 고정하고 반올림, 캐시, 첫 차이 보고를 이해합니다. |
| C18-O3 | HashStream으로 직렬화 결과를 해시합니다. |

## 배경

리팩터링이나 최적화 후에도 결과가 같아야 할 때, 많은 출력을 해시 하나로 고정하면 작은 변화도 잡습니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [회귀 테스트](../appendix/E-glossary.md#t-regression-test) | regression test | 이전에 맞았던 결과가 바뀌지 않았는지 확인하는 테스트. |
| [해시 회귀 검사](../appendix/E-glossary.md#t-hash-check) | hash check | 많은 출력을 해시 하나로 요약해 이전 실행과 비교하는 CsCheck의 회귀 검사. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C18-F1. Check.Hash의 기대값은 어디에 저장되나요?**

기대 해시는 테스트 코드의 expected 인자에 적습니다. expected 없이 실행하면 'Hash is …'로 값을 알려 줍니다. expected를 준 올바른 실행은 더한 값들을 로컬 캐시(%LOCALAPPDATA%/CsCheck)에 저장하고, 나중에 해시가 달라지면 이 캐시와 비교해 처음 달라진 값을 보고합니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C18-E1 | A 속성 작성 | ★★☆ | 가격 엔진 고정 | `.\scripts\exercise.ps1 C18-E1` |
| C18-E2 | B 버그 사냥 | ★★☆ | 리팩터링 회귀 | `.\scripts\exercise.ps1 C18-E2` |

### C18-E1. 가격 엔진 고정

Check.Hash로 가격 엔진 결과를 고정합니다.

- 목표: C18-O1, C18-O2
- 스텁: `CsCheckBook.C18.Exercises.C18Exercises.Pin_pricing_engine`

### C18-E2. 리팩터링 회귀

해시 회귀 검사로 리팩터링 버그를 찾습니다.

- 목표: C18-O2, C18-O3
- 스텁: `CsCheckBook.C18.Exercises.C18Exercises.Refactoring_regression`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-010** 리팩터링 전에 Check.Hash로 결과를 고정합니다.
  - 이유: 작은 결과 변화도 잡을 수 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#9 | added | Added Check.SingleLimit: Single stops after 1,000,000 tries instead of hanging. |
| rel:5.0.0#26 | fixed | Fixed Check.Hash with null strings, repeated HashStream.GetHashCode, and parallel test hosts. |
| rel:5.0.0#41 | removed | Removed Dbg, IRegression and RegressionExtensions; Hash.Add takes collections. |
| rel:5.0.0#53 | breaking | Seeds and Check.Hash expected values change for Gen.Decimal, Gen.Double, Gen.Float. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-hashtests-example"></a>`src:hashtests-example`: `Tests/HashTests.cs:130-158` Check.Hash 예
- <a id="src-hashtests-hashstream-parts"></a>`src:hashtests-hashstream-parts`: `Tests/HashTests.cs:160-174` HashStream 사용
<!-- /GENERATED -->
