<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C09. 도메인 모델, 재귀, 경계 생성

> Part 2. 생성기 완전 정복, 상태 `verified`, 실습 [`labs/C09-domain-and-recursive`](../../labs/C09-domain-and-recursive/README.md), 선수 장 [C08](C08-combinators-2.md)

## 목적

도메인 생성기 라이브러리와 재귀 구조 생성, 경계 사례 생성을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C09-O1 | record 도메인 생성기 라이브러리를 만들고, 필터 대신 구성으로 제약을 만족시킵니다. |
| C09-O2 | Recursive로 깊이를 제한한 재귀 구조를 만들고, GenMap으로 깊이별 생성기를 바꿉니다. |
| C09-O3 | 동점과 "같은 값 다른 표현"(예: 1m과 1.00m)을 생성해 경계를 검사합니다. |

## 배경

실무 테스트는 도메인 객체를 생성해야 합니다. 구성으로 만든 생성기는 필터로 만든 생성기보다 빠르고, 재귀 구조는 깊이를 제한해야 합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [도메인 생성기](../appendix/E-glossary.md#t-domain-generator) | domain generator | 도메인 모델 객체를 만드는 생성기. 기본 생성기를 조합해 만듭니다. |
| [재귀 생성기](../appendix/E-glossary.md#t-recursive-generator) | recursive generator | 트리처럼 자기 자신을 포함하는 구조를 깊이를 제한해 만드는 생성기. |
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
| C09-E1 | A 속성 작성 | ★★☆ | 도메인 생성기 라이브러리 | `.\scripts\exercise.ps1 C09-E1` |
| C09-E2 | B 버그 사냥 | ★★☆ | 수식 단순화 버그 | `.\scripts\exercise.ps1 C09-E2` |
| C09-E3 | C 생성기 설계 | ★★★ | 같은 값 다른 표현 | `.\scripts\exercise.ps1 C09-E3` |

### C09-E1. 도메인 생성기 라이브러리

포트폴리오 도메인 생성기를 구성으로 만듭니다.

- 목표: C09-O1
- 스텁: `CsCheckBook.C09.Exercises.C09Exercises.Portfolio_generator_meets_its_constraints`

### C09-E2. 수식 단순화 버그

재귀 생성기로 수식 트리 버그를 찾습니다.

- 목표: C09-O2
- 스텁: `CsCheckBook.C09.Exercises.C09Exercises.Recursive_generator_finds_the_simplify_bug`

### C09-E3. 같은 값 다른 표현

1m과 1.00m 같은 표현 차이를 생성합니다.

- 목표: C09-O3
- 스텁: `CsCheckBook.C09.Exercises.C09Exercises.Same_value_different_representation_generator`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-005** 도메인 생성기는 테스트 유틸리티로 모아 재사용합니다.
  - 이유: 테스트마다 생성기를 새로 쓰면 분포와 제약이 어긋납니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-modeltests-portfolio"></a>`src:modeltests-portfolio`: `Tests/ModelTests.cs:66-85` 도메인 모델 생성기
- <a id="src-gentests-recursive"></a>`src:gentests-recursive`: `Tests/GenTests.cs:1260-1272` Recursive 깊이 제한
- <a id="src-shrinking-binheap"></a>`src:shrinking-binheap`: `Tests/ShrinkingChallengeTests.cs:126-186` 재귀 구조(BinHeap) 축소
<!-- /GENERATED -->
