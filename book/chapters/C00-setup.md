<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C00. 교재 안내와 실습 환경

> Part 0. 시작하기, 상태 `verified`, 실습 [`labs/C00-setup`](../../labs/C00-setup/README.md)

## 목적

교재의 구성과 실습 프로젝트, 실행 스크립트를 익혀 장마다 코드를 빌드하고 실행할 수 있게 합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C00-O1 | 장마다 하나인 실습 프로젝트의 폴더 구성(Sut, Examples, Facts, Exercises, Solutions)과 scripts/*.ps1로 빌드, 실행, 과제 실행을 합니다. |
| C00-O2 | CsCheck의 writeLine 출력을 TUnit 테스트 출력으로 연결하고 Release로 실행하는 이유를 설명합니다. |
| C00-O3 | 스크립트가 출력하는 dotnet test --project와 --treenode-filter 명령, [Explicit] 과제 규칙과 종료 코드를 읽습니다. |
| C00-O4 | 용어집과 SSOT(목차, 과제, 문답)를 학습 자료로 활용합니다. |

## 배경

이 교재는 장마다 자기완결 실습 프로젝트를 둡니다. 스크립트가 실행하는 dotnet 명령을 이해하면 스크립트 없이도 같은 일을 할 수 있습니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [실습 프로젝트](../appendix/E-glossary.md#t-lab) | lab | 장마다 하나씩 두는 자기완결 TUnit 테스트 프로젝트. 다른 장과 파일을 공유하지 않습니다. |
| [단일 진실 원천](../appendix/E-glossary.md#t-ssot) | single source of truth | 하나의 사실을 한 파일만 소유하고 나머지는 그 파일에서 생성하는 원칙. |
| [테스트 필터](../appendix/E-glossary.md#t-test-filter) | tree node filter | Microsoft.Testing.Platform이 실행할 테스트를 경로와 속성으로 고르는 식. |
| [명시 실행 테스트](../appendix/E-glossary.md#t-explicit-test) | explicit test | 필터로 직접 고를 때만 실행되는 테스트. 이 교재에서는 과제 스텁과 Slow 테스트에만 씁니다. |
| [특성](../appendix/E-glossary.md#t-attribute-csharp) | attribute | C# 코드 요소에 메타데이터를 다는 문법. 예: [Test], [Property]. |
| [테스트 출력](../appendix/E-glossary.md#t-test-output) | test output | 테스트 실행 결과에 함께 남는 텍스트. CsCheck의 writeLine을 여기에 연결합니다. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C00-F1. 왜 Release로 실행하나요?**

성능 장(C20, C21)의 측정이 Debug 빌드에서는 의미가 없고, CsCheck 반복 실행도 Release에서 빠르기 때문입니다.

**C00-F2. 과제 테스트가 기본 실행에서 빠지는 이유는 무엇인가요?**

과제 스텁은 [Explicit]이라 필터로 직접 고를 때만 실행됩니다. 구현 전에는 실패하는 것이 정상이기 때문입니다.

<sub>확인 테스트: `CsCheckBook.C00.Facts.C00Facts.Exercise_stubs_are_explicit_and_share_names_with_solutions`</sub>
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C00-E1 | A 속성 작성 | ★☆☆ | 첫 속성 실행하기 | `.\scripts\exercise.ps1 C00-E1` |

### C00-E1. 첫 속성 실행하기

0을 더해도 값이 바뀌지 않는다는 속성을 작성하고 스크립트로 실행합니다.

- 목표: C00-O1
- 힌트: Gen.Int.Sample(i => …)에 bool을 돌려주는 람다를 넘깁니다.
- 스텁: `CsCheckBook.C00.Exercises.C00E1_FirstPropertyExercise.Adding_zero_is_identity`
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
| rel:5.0.0#1 | added | Added Native AOT support. |
| rel:5.0.0#37 | breaking | Now targets net10.0 and net11.0, version 4.9.1 was the last to target net8.0. |
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-tunitx-writeline"></a>`src:tunitx-writeline` — `Tests/TUnitX.cs:9-9` CsCheck 출력을 TUnit 테스트 출력으로 보내는 헬퍼
- <a id="src-agents-md"></a>`src:agents-md` — `AGENTS.md` upstream 에이전트, 기여 지침(테스트 작성 권고 포함)
<!-- /GENERATED -->
