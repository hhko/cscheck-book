<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C06. 컬렉션 생성기

> Part 2. 생성기 완전 정복, 상태 `verified`, 실습 [`labs/C06-collection-generators`](../../labs/C06-collection-generators/README.md), 선수 장 [C05](C05-primitive-generators.md)

## 목적

배열, 리스트, 집합, 사전 생성기와 길이 지정, 유일 컬렉션을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C06-O1 | Array, List, HashSet, Dictionary, SortedDictionary, Array2D 생성기를 사용합니다. |
| C06-O2 | 길이 지정과 Nonempty, 기본 길이(0~127)와 길이 우선 축소를 이해합니다. |
| C06-O3 | 유일 원소 컬렉션(ArrayUnique)과 그 한계를 다룹니다. |
| C06-O4 | 확장 프로퍼티에 using CsCheck가 필요한 이유(CS1061)를 설명합니다. |

## 배경

컬렉션 생성기는 길이를 먼저 정하고 원소를 만듭니다. 축소도 길이부터 줄입니다. 5.0부터 Array, List 등은 확장 프로퍼티라 using CsCheck가 필요합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [확장 프로퍼티](../appendix/E-glossary.md#t-extension-property) | extension property | C# 14 extension 블록으로 기존 타입에 붙인 프로퍼티. CsCheck 5.0의 Array, List 등이 해당합니다. |
| [비어 있지 않은 컬렉션](../appendix/E-glossary.md#t-nonempty) | nonempty | 길이가 1 이상인 컬렉션을 만드는 생성기. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C06-F1. Gen.Int.Array가 CS1061 오류를 냅니다.**

CsCheck 5.0부터 Array, List 등은 확장 프로퍼티라 파일에 using CsCheck;가 있어야 합니다.

<sub>확인 테스트: `CsCheckBook.C06.Facts.C06Facts.Array_is_an_extension_property_not_a_member_of_Gen`</sub>
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C06-E1 | A 속성 작성 | ★☆☆ | 중복 제거 속성 | `.\scripts\exercise.ps1 C06-E1` |
| C06-E2 | B 버그 사냥 | ★★☆ | 상위 k개 버그 | `.\scripts\exercise.ps1 C06-E2` |
| C06-E3 | C 생성기 설계 | ★★☆ | 유일 원소 생성기 | `.\scripts\exercise.ps1 C06-E3` |

### C06-E1. 중복 제거 속성

순서를 유지하는 중복 제거의 속성을 작성합니다.

- 목표: C06-O1
- 스텁: `CsCheckBook.C06.Exercises.C06Exercises.Dedupe_keeps_first_occurrences_in_order`

### C06-E2. 상위 k개 버그

동점이 있는 컬렉션으로 버그를 찾습니다.

- 목표: C06-O1, C06-O2
- 스텁: `CsCheckBook.C06.Exercises.C06Exercises.Ties_break_the_top_k_bug`

### C06-E3. 유일 원소 생성기

ArrayUnique의 한계를 확인하고 대안을 만듭니다.

- 목표: C06-O3
- 스텁: `CsCheckBook.C06.Exercises.C06Exercises.Unique_values_generator_without_ArrayUnique_limits`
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
| rel:5.0.0#49 | breaking | Array, Array2D, List, HashSet and ArrayUnique are extension properties for AOT. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-gentests-arrayunique-skips"></a>`src:gentests-arrayunique-skips` — `Tests/GenTests.cs:1080-1087` ArrayUnique가 축소 중에는 건너뛰고 루트에서는 예외를 던짐
- <a id="src-gentests-dictionary"></a>`src:gentests-dictionary` — `Tests/GenTests.cs:1098-1104` Dictionary 생성기
<!-- /GENERATED -->
