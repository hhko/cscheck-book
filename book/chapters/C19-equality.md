<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C19. 동등성 계약 테스트

> Part 5. 회귀, 동등성, 성능, 상태 `verified`, 실습 [`labs/C19-equality`](../../labs/C19-equality/README.md), 선수 장 [C18](C18-regression.md)

## 목적

Equals, GetHashCode, == 계약과 필드 완전성을 Check.Equality로 검증합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C19-O1 | Check.Equality로 동등성 계약을 검사합니다. |
| C19-O2 | Compared, Ignored로 필드를 선언하고, 세터 오버로드 함정을 피합니다. |
| C19-O3 | IEqualityComparer와 Case, Union으로 공용체 타입을 검사하고, C# 15 union 타입은 UnionFields로 검사합니다. |
| C19-O4 | CompareTo처럼 Equality가 다루지 않는 계약은 Sample로 검사합니다. |

## 배경

동등성 버그는 컬렉션과 캐시에서 예외 없이 잘못된 결과를 냅니다. Check.Equality는 계약, 필드 선언, 완전성을 단계적으로 검사하고, C# 15 union 타입의 경우별 동등성도 검사합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [동등성 계약](../appendix/E-glossary.md#t-equality-contract) | equality contract | Equals, GetHashCode, ==가 서로 일관되게 동작해야 한다는 규약. |
| [판별 공용체](../appendix/E-glossary.md#t-discriminated-union) | discriminated union | 여러 경우 중 정확히 하나의 값을 가지는 타입. C# 15부터 union 키워드로 선언합니다. |
| [closed 계층](../appendix/E-glossary.md#t-closed-hierarchy) | closed hierarchy | C# 15 closed 한정자로 직접 파생 타입을 선언 어셈블리 안으로 제한한 클래스 계층. switch의 완전성을 컴파일러가 확인합니다. |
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
| C19-E1 | B 버그 사냥 | ★★☆ | 빠진 필드 | `.\scripts\exercise.ps1 C19-E1` |
| C19-E2 | B 버그 사냥 | ★★☆ | 세터 오버로드 함정 | `.\scripts\exercise.ps1 C19-E2` |
| C19-E3 | A 속성 작성 | ★★☆ | 공용체 동등성 | `.\scripts\exercise.ps1 C19-E3` |

### C19-E1. 빠진 필드

Check.Equality로 Equals에서 빠진 필드를 찾습니다.

- 목표: C19-O1, C19-O2
- 스텁: `CsCheckBook.C19.Exercises.C19Exercises.Missing_field`

### C19-E2. 세터 오버로드 함정

잘못 선언한 Compared를 찾아 고칩니다.

- 목표: C19-O2
- 스텁: `CsCheckBook.C19.Exercises.C19Exercises.Setter_overload_trap`

### C19-E3. 공용체 동등성

Case로 공용체 타입의 동등성을 검사합니다.

- 목표: C19-O3, C19-O4
- 스텁: `CsCheckBook.C19.Exercises.C19Exercises.Union_equality`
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
| rel:5.0.0#5 | added | Added net11 FrameworkTarget and Check.Equality support for C# union types. |
| rel:5.0.0#27 | fixed | Fixed Check.Equality accepting an assignment setter that binds as a functional one. |
| rel:5.0.2#2 | fixed | Fixed Check.Equality to still run when time is set below three. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-checktests-equality-fields"></a>`src:checktests-equality-fields` — `Tests/CheckTests.cs:997-1003` Check.Equality 필드 선언
- <a id="src-checktests-equality-either"></a>`src:checktests-equality-either` — `Tests/CheckTests.cs:1135-1139` Check.Equality 공용체(Either)
<!-- /GENERATED -->
