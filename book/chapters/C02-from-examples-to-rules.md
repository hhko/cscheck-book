<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C02. 예제에서 규칙으로: 첫 속성

> Part 1. 속성 기반 테스트 첫걸음, 상태 `verified`, 실습 [`labs/C02-from-examples-to-rules`](../../labs/C02-from-examples-to-rules/README.md), 선수 장 [C01](C01-why-pbt.md)

## 목적

예제 테스트를 규칙으로 바꾸어 첫 속성을 작성합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C02-O1 | 예제 테스트를 "규칙 + 생성기" 형태의 속성으로 바꿉니다. |
| C02-O2 | Sample의 bool 반환 형태와 예외(Action) 형태를 구분해 쓰고, 기본 반복 수(100회)를 확인합니다. |
| C02-O3 | 왕복 속성을 작성합니다. |
| C02-O4 | 찾은 반례를 이름 있는 예제 테스트로 남겨 두 방식을 함께 씁니다. |

## 배경

예제는 "이 입력이면 이 출력"을 적고, 속성은 "모든 입력에 대해 이 규칙이 성립한다"를 적습니다. 입력은 생성기에 맡깁니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [속성](../appendix/E-glossary.md#t-property-pbt) | property | 생성된 모든 입력에 대해 참이어야 하는 규칙. C#의 프로퍼티와 다른 말입니다. |
| [프로퍼티](../appendix/E-glossary.md#t-property-csharp) | property (C#) | C# 클래스의 get/set 멤버. 속성 기반 테스트의 속성과 구분하려고 음차합니다. |
| [생성기](../appendix/E-glossary.md#t-generator) | generator | 무작위 값을 만들고 그 값의 크기를 함께 알려 주는 객체. CsCheck에서는 Gen<T>입니다. |
| [표본](../appendix/E-glossary.md#t-sample) | sample | 생성기에서 뽑은 값. CsCheck의 Sample 메서드는 표본을 반복해서 뽑아 속성을 검사합니다. |
| [반복](../appendix/E-glossary.md#t-iteration) | iteration | 표본 하나를 뽑아 속성을 한 번 검사하는 단위. 기본 100회입니다. |
| [왕복](../appendix/E-glossary.md#t-round-trip) | round-trip | 변환한 뒤 되돌리면 원래 값이 나와야 한다는 속성 패턴. 직렬화와 인코딩 검사에 씁니다. |
| [반례](../appendix/E-glossary.md#t-counterexample) | counterexample | 속성을 거짓으로 만드는 입력. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C02-F1. Sample은 몇 번 반복하나요?**

기본 100회입니다. iter 인자나 CsCheck_Iter 환경변수로 바꿉니다.

<sub>확인 테스트: `CsCheckBook.C02.Facts.C02Facts.Sample_runs_one_hundred_iterations_by_default`</sub>
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C02-E1 | A 속성 작성 | ★☆☆ | 예제를 규칙으로 | `.\scripts\exercise.ps1 C02-E1` |
| C02-E2 | A 속성 작성 | ★☆☆ | 왕복 속성 | `.\scripts\exercise.ps1 C02-E2` |
| C02-E3 | B 버그 사냥 | ★★☆ | 코덱 버그 찾기 | `.\scripts\exercise.ps1 C02-E3` |

### C02-E1. 예제를 규칙으로

FizzBuzz 예제 테스트를 속성으로 바꿉니다.

- 목표: C02-O1
- 스텁: `CsCheckBook.C02.Exercises.C02E1_FizzBuzzRulesExercise.FizzBuzz_follows_its_rules_for_all_inputs`

### C02-E2. 왕복 속성

문자열 코덱의 왕복 속성을 작성합니다.

- 목표: C02-O3
- 스텁: `CsCheckBook.C02.Exercises.C02E2_CodecRoundTripExercise.Decode_after_encode_returns_the_original`

### C02-E3. 코덱 버그 찾기

왕복 속성으로 코덱 버그의 반례를 찾습니다.

- 목표: C02-O3, C02-O4
- 스텁: `CsCheckBook.C02.Exercises.C02E3_CodecBugHuntExercise.Round_trip_finds_the_codec_bug`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-002** 찾은 반례는 이름 있는 예제 테스트로 남깁니다.
  - 이유: 시드는 CsCheck 버전이 바뀌면 다른 값을 만들 수 있습니다.
- **BP-014** 테스트 이름은 규칙을 문장으로 적습니다.
  - 이유: 실패한 테스트 이름만 보고 어떤 규칙이 깨졌는지 압니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-fizzbuzz-induction"></a>`src:fizzbuzz-induction`: `Tests/FizzBuzzTests.cs:24-34` FizzBuzz 귀납 속성
- <a id="src-gettingstarted-first"></a>`src:gettingstarted-first`: `docs/GettingStarted.md` 입문 문서 전체
<!-- /GENERATED -->
