<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C08. 조합 II: SelectMany, 쿼리 구문, 섞기

> Part 2. 생성기 완전 정복, 상태 `verified`, 실습 [`labs/C08-combinators-2`](../../labs/C08-combinators-2/README.md), 선수 장 [C07](C07-combinators-1.md)

## 목적

앞 값에 의존하는 생성과 LINQ 쿼리 구문, 섞기와 복제를 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C08-O1 | SelectMany로 의존 생성을 하고, 5.0부터 IGen<R>을 돌려줄 수 있음을 활용합니다. |
| C08-O2 | LINQ 쿼리 구문으로 생성기를 조합하고 축소 순서를 이해합니다. |
| C08-O3 | Shuffle, ShuffleSelect, Clone을 사용합니다. |

## 배경

SelectMany는 앞서 만든 값으로 다음 생성기를 고릅니다. 쿼리 구문은 이를 읽기 쉽게 하지만 축소 순서에 영향을 줍니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [의존 생성](../appendix/E-glossary.md#t-dependent-generation) | dependent generation | 앞서 생성한 값에 따라 다음 생성기를 고르는 생성 방식. |
| [쿼리 구문](../appendix/E-glossary.md#t-query-syntax) | query syntax | from … select 형태의 LINQ 문법. 생성기를 조합하는 코드를 읽기 쉽게 만듭니다. |
| [섞기](../appendix/E-glossary.md#t-shuffle) | shuffle | 컬렉션의 순서를 무작위로 바꾸는 생성기. |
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
| C08-E1 | A 속성 작성 | ★★☆ | 구간 생성기 | `.\scripts\exercise.ps1 C08-E1` |
| C08-E2 | B 버그 사냥 | ★★☆ | 구간 병합 버그 | `.\scripts\exercise.ps1 C08-E2` |
| C08-E3 | D 속성 강도 | ★★★ | 구간 병합 뮤턴트 | `.\scripts\exercise.ps1 C08-E3` |

### C08-E1. 구간 생성기

SelectMany로 유효한 구간 목록을 만듭니다.

- 목표: C08-O1, C08-O2
- 스텁: `CsCheckBook.C08.Exercises.C08Exercises.Merged_intervals_cover_the_same_points`

### C08-E2. 구간 병합 버그

구간 병합의 버그를 찾습니다.

- 목표: C08-O1
- 스텁: `CsCheckBook.C08.Exercises.C08Exercises.Separation_rule_finds_the_merge_bug`

### C08-E3. 구간 병합 뮤턴트

구간 병합의 뮤턴트를 모두 잡습니다.

- 목표: C08-O2, C08-O3
- 스텁: `CsCheckBook.C08.Exercises.C08Exercises.Properties_kill_all_merge_mutants`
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
| rel:5.0.0#15 | improved | Improved SelectMany: selectors can return IGen<R>. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-gentests-shuffle"></a>`src:gentests-shuffle` — `Tests/GenTests.cs:1209-1219` Shuffle 생성기
- <a id="src-gentests-selectmany-skips"></a>`src:gentests-selectmany-skips` — `Tests/GenTests.cs:1060-1069` SelectMany 축소
<!-- /GENERATED -->
