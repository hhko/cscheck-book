<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C12. 축소의 원리

> Part 3. 엔진 원리와 운영, 상태 `verified`, 실습 [`labs/C12-shrinking`](../../labs/C12-shrinking/README.md), 선수 장 [C11](C11-custom-generators.md)

## 목적

CsCheck의 축소가 어떻게 동작하는지 이해하고 축소 품질을 판단합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C12-O1 | 병렬 몬테카를로 축소와 공유 최소값, skipped의 의미를 설명합니다. |
| C12-O2 | Arb 방식, 트리 방식 축소와 비교해 장단점을 설명합니다. |
| C12-O3 | 축소를 시드로 이어 가고, Shrinking Challenge 문제로 축소 품질을 확인합니다. |

## 배경

CsCheck는 축소기를 따로 두지 않고, 여러 스레드가 무작위로 생성한 값 중 크기가 더 작은 실패를 계속 찾아 공유합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [통합 축소](../appendix/E-glossary.md#t-integrated-shrinking) | integrated shrinking | 생성과 축소를 한 메커니즘으로 처리해 축소기를 따로 쓰지 않는 방식. |
| [몬테카를로 탐색](../appendix/E-glossary.md#t-monte-carlo-search) | Monte Carlo search | 무작위 표본을 많이 뽑아 해를 찾는 방법. CsCheck의 축소는 이 방식입니다. |
| [Arb 방식](../appendix/E-glossary.md#t-arbitrary) | Arbitrary | QuickCheck, FsCheck처럼 타입마다 생성기와 축소기를 짝지어 등록하는 방식. |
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
| C12-E1 | A 속성 작성 | ★★☆ | 축소 품질 확인 | `.\scripts\exercise.ps1 C12-E1` |
| C12-E2 | A 속성 작성 | ★★☆ | 축소 이어가기 | `.\scripts\exercise.ps1 C12-E2` |
| C12-E3 | A 속성 작성 | ★★★ | 축소 방식 비교 | `.\scripts\exercise.ps1 C12-E3` |

### C12-E1. 축소 품질 확인

Shrinking Challenge 문제의 최소 반례를 단언합니다.

- 목표: C12-O3
- 스텁: `CsCheckBook.C12.Exercises.C12Exercises.Shrinking_challenge_minimums`

### C12-E2. 축소 이어가기

시드로 축소를 이어 가 더 작은 반례를 얻습니다.

- 목표: C12-O1, C12-O3
- 스텁: `CsCheckBook.C12.Exercises.C12Exercises.Continue_shrinking_with_the_seed`

### C12-E3. 축소 방식 비교

생성기 구성에 따라 축소 결과가 달라지는 것을 확인합니다.

- 목표: C12-O2
- 스텁: `CsCheckBook.C12.Exercises.C12Exercises.Generator_shape_changes_the_minimum`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 직접 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-shrinking-challenge"></a>`src:shrinking-challenge` — `Tests/ShrinkingChallengeTests.cs` Shrinking Challenge 문제 모음
- <a id="src-comparison-md"></a>`src:comparison-md` — `docs/Comparison.md` 다른 PBT 라이브러리와 비교(축소 방식, 버전 간 시드 호환)
<!-- /GENERATED -->
