<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C11. 사용자 정의 생성기

> Part II. 생성기 완전 정복 · 상태 `verified` · 실습 [`labs/C11-custom-generators`](../../labs/C11-custom-generators/README.md) · 선수 장 [C10](C10-distribution.md)

## 목적

Gen<T>를 직접 구현하는 규약과 PCG·Size를 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C11-O1 | Gen<T>를 상속해 Generate(PCG, Size?, out Size) 규약을 지키는 생성기를 구현합니다. |
| C11-O2 | PCG의 공개 멤버로 난수를 뽑고 시드를 다룹니다. |
| C11-O3 | Size의 순서와 min 인자를 이용한 조기 중단을 구현합니다. |
| C11-O4 | 결정론을 지키고 Gen.Seed로 시드 생성기를 씁니다. |

## 배경

대부분의 생성기는 조합으로 충분하지만, 성능이나 특수한 축소 순서가 필요하면 Generate(PCG, Size?, out Size)를 직접 구현합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [PCG](../appendix/E-glossary.md#t-pcg) | permuted congruential generator | CsCheck가 쓰는 의사 난수 생성기. 시드와 스트림으로 상태를 표현합니다. |
| [크기](../appendix/E-glossary.md#t-size) | size | 생성값의 복잡도를 나타내는 CsCheck 값. 축소는 크기가 더 작은 실패 입력을 고릅니다. |
| [결정론](../appendix/E-glossary.md#t-determinism) | determinism | 같은 시드에서 항상 같은 값이 나오는 성질. 재현의 전제입니다. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A·FAQ

이 장의 문답은 아직 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C11-E1 | C 생성기 설계 | ★★☆ | 단말 생성기 | `.\scripts\exercise.ps1 C11-E1` |
| C11-E2 | A 속성 작성 | ★★☆ | PCG 다루기 | `.\scripts\exercise.ps1 C11-E2` |
| C11-E3 | D 속성 강도 | ★★★ | 버전 비교 뮤턴트 | `.\scripts\exercise.ps1 C11-E3` |

### C11-E1. 단말 생성기

Gen<T>를 상속해 SemVer 생성기를 구현합니다.

- 목표: C11-O1, C11-O3
- 스텁: `CsCheckBook.C11.Exercises.C11Exercises.Custom_semver_generator`

### C11-E2. PCG 다루기

PCG로 결정적인 값을 뽑고 시드를 왕복합니다.

- 목표: C11-O2, C11-O4
- 스텁: `CsCheckBook.C11.Exercises.C11Exercises.Pcg_replays_from_its_seed`

### C11-E3. 버전 비교 뮤턴트

사용자 정의 생성기로 SemVer 뮤턴트를 잡습니다.

- 목표: C11-O1
- 스텁: `CsCheckBook.C11.Exercises.C11Exercises.Properties_kill_all_semver_mutants`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례·함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#7 | added | Added Gen.Int128, Gen.UInt128 and PCG.Next128. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처·더 읽을거리

- <a id="src-pcgtests-demo"></a>`src:pcgtests-demo` — `Tests/PCGTests.cs:12-36` PCG 사용 예
- <a id="src-pcgtests-tostring-roundtrip"></a>`src:pcgtests-tostring-roundtrip` — `Tests/PCGTests.cs:201-210` PCG 시드 문자열 왕복
<!-- /GENERATED -->
