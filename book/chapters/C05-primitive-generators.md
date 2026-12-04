<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C05. 기본 생성기와 값 분포

> Part 2. 생성기 완전 정복, 상태 `verified`, 실습 [`labs/C05-primitive-generators`](../../labs/C05-primitive-generators/README.md), 선수 장 [C04](C04-property-patterns.md)

## 목적

정수, 실수, 문자, 문자열, 날짜, 기타 기본 생성기와 그 분포를 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C05-O1 | 정수 생성기의 범위 인덱서와 Uniform, Positive, NonNegative, 5.0의 극값 분포를 사용합니다. |
| C05-O2 | 실수 생성기의 기본 분포와 Unit, OneTwo, Special, Decimal 생성기를 사용합니다. |
| C05-O3 | 문자, 문자열 생성기의 범위와 문자 집합, AlphaNumeric을 사용합니다. |
| C05-O4 | 날짜, 시간 생성기를 사용하고 범위 지정이 없는 타입을 다룹니다. |
| C05-O5 | Bool, Guid, Enum 생성기를 쓰고, Gen.Single(float)과 gen.Single()의 이름 혼동을 피합니다. |

## 배경

CsCheck 5.0의 정수 생성기는 약 64번에 1번 극값을 내고, 실수 생성기는 네 가지 분포를 섞습니다. 생성기가 무엇을 내는지 알아야 속성이 무엇을 검사하는지 압니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [범위 인덱서](../appendix/E-glossary.md#t-range-indexer) | range indexer | Gen.Int[0, 9]처럼 생성 범위를 인덱서로 지정하는 CsCheck 문법. |
| [분포](../appendix/E-glossary.md#t-distribution) | distribution | 생성기가 만드는 값들이 어떤 범위에 얼마나 자주 나오는지의 모양. |
| [균등 분포](../appendix/E-glossary.md#t-uniform-distribution) | uniform distribution | 범위 안의 모든 값이 같은 확률로 나오는 분포. |
| [극값](../appendix/E-glossary.md#t-extreme-value) | extreme value | 타입의 최솟값과 최댓값. CsCheck 5.0의 정수 생성기는 약 64번에 1번 극값을 냅니다. |
| [특수값](../appendix/E-glossary.md#t-special-value) | special value | NaN, 무한대, -0.0, 최소 정규수처럼 부동소수점 버그를 잘 일으키는 값. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C05-F1. Gen.Int는 극값을 얼마나 자주 내나요?**

CsCheck 5.0부터 약 64번에 1번 최솟값이나 최댓값을 냅니다.

<sub>확인 테스트: `CsCheckBook.C05.Facts.C05Facts.Int_returns_an_extreme_about_once_in_64_draws`</sub>

**C05-F2. Gen.Single과 gen.Single()은 같은 것인가요?**

다릅니다. Gen.Single은 float 생성기이고, gen.Single()은 생성기에서 값 하나를 뽑는 확장 메서드입니다.

<sub>확인 테스트: `CsCheckBook.C05.Facts.C05Facts.Gen_Single_and_the_Single_extension_are_different_things`</sub>
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C05-E1 | C 생성기 설계 | ★☆☆ | 경계값이 섞인 생성기 | `.\scripts\exercise.ps1 C05-E1` |
| C05-E2 | B 버그 사냥 | ★★☆ | 특수값 버그 | `.\scripts\exercise.ps1 C05-E2` |
| C05-E3 | B 버그 사냥 | ★★☆ | 윤년 버그 | `.\scripts\exercise.ps1 C05-E3` |

### C05-E1. 경계값이 섞인 생성기

백분율 입력 생성기에 특수값을 섞고 분포를 확인합니다.

- 목표: C05-O2
- 스텁: `CsCheckBook.C05.Exercises.C05Exercises.Percent_inputs_mix_normal_and_special_values`

### C05-E2. 특수값 버그

Special 생성기로 백분율 버그를 찾습니다.

- 목표: C05-O2
- 스텁: `CsCheckBook.C05.Exercises.C05Exercises.Special_values_break_the_percent_bug`

### C05-E3. 윤년 버그

날짜 생성기로 윤년 버그를 찾습니다.

- 목표: C05-O4
- 스텁: `CsCheckBook.C05.Exercises.C05Exercises.Date_generator_finds_the_leap_year_bug`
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
| rel:5.0.0#7 | added | Added Gen.Int128, Gen.UInt128 and PCG.Next128. |
| rel:5.0.0#8 | added | Added range indexers to Gen.DateTime.Utc and Gen.DateTime.Local. |
| rel:5.0.0#19 | fixed | Fixed Gen.Decimal, Gen.Double and Gen.Float returning NaN or infinity, and varying by OS or .NET. |
| rel:5.0.0#38 | removed | Removed Gen.UInt4 to Gen.UInt2048, Gen.UInt[0, N-1] gives the same values. Gen.UInt128 now generates UInt128. |
| rel:5.0.0#47 | breaking | Generator fields such as Gen.Int.Uniform are readonly. |
| rel:5.0.0#48 | breaking | Gen.Short, .Int, .UInt, .Long, .ULong, .Int128, .UInt128, .Int.Positive and .Int.NonNegative range. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-gentests-int-extremes"></a>`src:gentests-int-extremes` — `Tests/GenTests.cs:460-487` 5.0 정수 생성기의 극값 빈도
- <a id="src-gentests-double-distribution"></a>`src:gentests-double-distribution` — `Tests/GenTests.cs:700-712` 실수 생성기 분포
- <a id="src-gentests-datetime-utc-local"></a>`src:gentests-datetime-utc-local` — `Tests/GenTests.cs:872-884` DateTime Utc, Local 범위 인덱서
<!-- /GENERATED -->
