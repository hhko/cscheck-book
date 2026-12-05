<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C13. 실행 설정, CI, 로깅

> Part 3. 엔진 원리와 운영, 상태 `verified`, 실습 [`labs/C13-settings-ci-logging`](../../labs/C13-settings-ci-logging/README.md), 선수 장 [C12](C12-shrinking.md)

## 목적

반복 수, 시간, 시드, 스레드 설정과 환경변수, CI 전략, 로깅을 익힙니다.

## 학습목표

| ID | 목표 |
|---|---|
| C13-O1 | iter, time, seed, threads의 우선순위와 Check 정적 프로퍼티를 사용합니다. |
| C13-O2 | CsCheck_* 환경변수와 5.0의 설정 검증을 확인합니다. |
| C13-O3 | iter: 0 같은 공허한 참과 threads: 1이 필요한 경우를 구분합니다. |
| C13-O4 | Tyche 로거와 사용자 정의 ISampleLogger로 표본을 기록합니다. |

## 배경

설정은 메서드 인자, Check 정적 프로퍼티, CsCheck_* 환경변수 순으로 적용됩니다. 5.0부터 잘못된 설정은 예외를 던집니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [환경변수](../appendix/E-glossary.md#t-environment-variable) | environment variable | 프로세스에 전달되는 이름-값 설정. CsCheck_Seed처럼 테스트 설정을 코드 밖에서 바꿀 때 씁니다. |
| [공허한 참](../appendix/E-glossary.md#t-vacuous-truth) | vacuous truth | 검사한 표본이 하나도 없어서 통과한 상태. iter: 0이 이런 결과를 냅니다. |
| [표본 로거](../appendix/E-glossary.md#t-sample-logger) | sample logger | 표본과 결과를 기록하는 CsCheck 확장 지점. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C13-F1. iter: 0이면 어떻게 되나요?**

아무 반복도 실행하지 않고 통과합니다. 속성을 한 번도 검사하지 않은 공허한 참입니다.

<sub>확인 테스트: `CsCheckBook.C13.Facts.C13Facts.Iter_zero_runs_nothing_and_passes`</sub>

**C13-F2. 잘못된 CsCheck_ 환경변수는 무시되나요?**

CsCheck 5.0부터 잘못된 설정은 예외를 던집니다.

<sub>확인 테스트: `CsCheckBook.C13.Facts.C13Facts.Invalid_environment_variable_fails_loudly`</sub>
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C13-E1 | A 속성 작성 | ★★☆ | 설정 우선순위 | `.\scripts\exercise.ps1 C13-E1` |
| C13-E2 | B 버그 사냥 | ★★☆ | 문화권 의존 버그 | `.\scripts\exercise.ps1 C13-E2` |

### C13-E1. 설정 우선순위

인자, 정적 프로퍼티, 환경변수 우선순위를 확인합니다.

- 목표: C13-O1, C13-O2
- 스텁: `CsCheckBook.C13.Exercises.C13Exercises.Settings_priority`

### C13-E2. 문화권 의존 버그

문화권을 생성해 파서 버그를 찾습니다.

- 목표: C13-O3
- 스텁: `CsCheckBook.C13.Exercises.C13Exercises.Culture_bug_counterexample`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **BP-007** 평소에는 기본 반복 수로 빠르게 돌리고, 야간 CI에서 CsCheck_Time으로 오래 돌립니다.
  - 이유: 빠른 피드백과 깊은 탐색을 함께 얻습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

| 항목 | 종류 | 내용 |
|---|---|---|
| rel:5.0.0#18 | improved | Improved settings validation. |
| rel:5.0.0#29 | fixed | Fixed Sample, Faster and Single threads losing AsyncLocal values and culture. |
| rel:5.0.0#31 | fixed | Fixed threads: 0 hanging; below 1 now means the default. |
| rel:5.0.0#43 | removed | Removed Logging.LogProcessor and Logging.CreateLogger. |
| rel:5.0.0#44 | breaking | Renamed ILogger to ISampleLogger. |
| rel:5.0.0#50 | breaking | Invalid Check settings and CsCheck_ environment variables throw, where they used to be clamped or ignored. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-utilstests-settings-reject"></a>`src:utilstests-settings-reject`: `Tests/UtilsTests.cs:106-122` 5.0 설정 검증
- <a id="src-utilstests-env-invariant"></a>`src:utilstests-env-invariant`: `Tests/UtilsTests.cs:124-161` 환경변수 해석
- <a id="src-loggingtests-tyche"></a>`src:loggingtests-tyche`: `Tests/LoggingTests.cs:15-63` Tyche 로거
<!-- /GENERATED -->
