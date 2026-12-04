<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C21. 복잡도, 인과 프로파일링

> Part 5. 회귀, 동등성, 성능, 상태 `verified`, 실습 [`labs/C21-bigo-and-causal`](../../labs/C21-bigo-and-causal/README.md), 선수 장 [C20](C20-performance.md)

## 목적

BigO로 복잡도를 추정하고 Causal.Profile로 개선 효과가 큰 영역을 찾습니다.

## 학습목표

| ID | 목표 |
|---|---|
| C21-O1 | Check.BigO로 알고리즘의 점근 복잡도를 추정합니다. |
| C21-O2 | Causal.Profile과 RegionStart, RegionEnd로 인과 프로파일링을 합니다. |
| C21-O3 | Causal.Result와 MedianEstimate를 해석합니다. |

## 배경

최적화는 효과가 큰 곳에 해야 합니다. 인과 프로파일링은 영역을 가상으로 빠르게 했을 때 전체가 얼마나 빨라지는지 측정합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [점근 복잡도](../appendix/E-glossary.md#t-big-o) | Big O | 입력 크기가 커질 때 실행 시간이 늘어나는 정도. |
| [인과 프로파일링](../appendix/E-glossary.md#t-causal-profiling) | causal profiling | 코드 영역을 가상으로 빠르게 했을 때 전체 시간이 얼마나 줄어드는지 측정하는 방법. |
| [중앙값 추정](../appendix/E-glossary.md#t-median-estimate) | median estimate | 측정값의 중앙값과 그 오차 범위. |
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
| C21-E1 | A 속성 작성 | ★★☆ | 복잡도 추정 | `.\scripts\exercise.ps1 C21-E1` |
| C21-E2 | A 속성 작성 | ★★★ | 인과 프로파일링 | `.\scripts\exercise.ps1 C21-E2` |

### C21-E1. 복잡도 추정

BigO로 두 중복 제거 구현의 복잡도를 추정합니다.

- 목표: C21-O1
- 스텁: `CsCheckBook.C21.Exercises.C21Exercises.Estimate_complexity`

### C21-E2. 인과 프로파일링

Causal.Profile로 개선 효과가 큰 영역을 찾습니다.

- 목표: C21-O2, C21-O3
- 스텁: `CsCheckBook.C21.Exercises.C21Exercises.Causal_profile`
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
| rel:5.0.0#30 | fixed | Fixed Causal.Profile errors being far too small, and overflow on long runs. |
| rel:5.0.0#51 | breaking | Now internal: Classifier, MedianEstimator, ThrowHelper, HashHelper, Timer types, Zigzag, Hash, MedianEstimate. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-utilstests-bigo"></a>`src:utilstests-bigo` — `Tests/UtilsTests.cs:308-318` BigO 예
- <a id="src-causal-cs"></a>`src:causal-cs` — `CsCheck/Causal.cs:102-183` Causal.Profile 구현
<!-- /GENERATED -->
