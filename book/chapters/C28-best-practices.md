<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C28. PBT, CsCheck 모범 사례와 안티패턴

> Part 7. 실전 모범 사례와 생태계, 상태 `verified`, 실습 [`labs/C28-best-practices`](../../labs/C28-best-practices/README.md), 선수 장 [C27](C27-practical-strategies.md)

## 목적

분야별 모범 사례를 익히고, 안티패턴을 코드로 재현해 고친 버전과 비교합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C28-O1 | 속성, 생성기, 실패 처리, 실행 예산, 상태, 회귀, 성능, Spec, 코드 구성 분야의 모범 사례 체크리스트를 적용합니다. |
| C28-O2 | 안티패턴마다 문제를 재현하는 테스트와 고친 테스트를 비교합니다. |
| C28-O3 | upstream 권고를 체크리스트로 정리합니다. |
| C28-O4 | 리뷰 체크리스트로 약한 테스트 모음을 진단하고 고칩니다. |

## 배경

upstream AGENTS.md, llms.txt, 플러그인 스킬에는 실무 권고가 흩어져 있습니다. 이를 체크리스트로 모으고 시연 테스트로 검증합니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [모범 사례](../appendix/E-glossary.md#t-best-practice) | best practice | 검증된 좋은 방법. |
| [안티패턴](../appendix/E-glossary.md#t-anti-pattern) | anti-pattern | 흔히 쓰이지만 문제를 일으키는 방법. |
| [불안정한 테스트](../appendix/E-glossary.md#t-flaky-test) | flaky test | 코드가 같아도 실행마다 결과가 달라지는 테스트. |
<!-- /GENERATED -->

## 핵심 개념

<!-- TODO(작성): 핵심 개념 -->

## 예제 해설

<!-- TODO(작성): 예제 해설 -->

<!-- GENERATED:qa from ssot — 직접 수정 금지 -->
## Q&A, FAQ

### 자주 묻는 질문

**C28-F1. 실패한 속성을 고치려고 조건을 약하게 바꿔도 되나요?**

안 됩니다. 반례가 실제 버그인지 먼저 확인하고, 규칙이 틀렸을 때만 근거를 적고 바꿉니다.
<!-- /GENERATED -->

<!-- GENERATED:exercises from ssot — 직접 수정 금지 -->
## 코드 과제

| ID | 유형 | 난이도 | 제목 | 실행 |
|---|---|---|---|---|
| C28-E1 | A 속성 작성 | ★★☆ | 안티패턴 고치기 | `.\scripts\exercise.ps1 C28-E1` |
| C28-E2 | D 속성 강도 | ★★☆ | 약한 테스트 진단 | `.\scripts\exercise.ps1 C28-E2` |
| C28-E3 | D 속성 강도 | ★★★ | 동어반복 속성 고치기 | `.\scripts\exercise.ps1 C28-E3` |

### C28-E1. 안티패턴 고치기

시계에 의존하는 테스트를 결정적으로 고칩니다.

- 목표: C28-O2
- 스텁: `CsCheckBook.C28.Exercises.C28Exercises.Happy_hour_without_the_clock`

### C28-E2. 약한 테스트 진단

리뷰 체크리스트로 약한 테스트를 진단하고 고칩니다.

- 목표: C28-O4
- 스텁: `CsCheckBook.C28.Exercises.C28Exercises.Strengthen_weak_suite`

### C28-E3. 동어반복 속성 고치기

동어반복 속성을 독립적인 속성으로 바꿉니다.

- 목표: C28-O1, C28-O2
- 스텁: `CsCheckBook.C28.Exercises.C28Exercises.Replace_tautology`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

- **AP-001** 동어반복 속성: 구현과 같은 식으로 기대값을 계산합니다.
  - 이유: 구현의 버그가 기대값에도 그대로 들어갑니다.
- **AP-002** 과도한 Where: 대부분의 값을 버리는 필터를 씁니다.
  - 이유: 테스트가 느려지고 남은 값이 한쪽으로 치우칩니다.
- **AP-003** 분포를 확인하지 않은 생성기를 씁니다.
  - 이유: 중요한 경우가 거의 생성되지 않아도 알아차리지 못합니다.
- **AP-004** 시계, 전역 난수에 의존하는 SUT를 그대로 테스트합니다.
  - 이유: 같은 시드로도 실패를 재현할 수 없습니다.
- **AP-005** 반복 사이에 상태를 공유합니다.
  - 이유: 앞 반복의 상태가 다음 반복에 섞여 결과가 불안정해집니다.
- **AP-006** 실패한 속성을 통과시키려고 조건을 약하게 바꿉니다.
  - 이유: 버그가 숨고, 약해진 테스트는 그 버그를 더는 잡지 못합니다.
- **AP-007** Debug 빌드에서 성능을 측정합니다.
  - 이유: 최적화되지 않은 코드를 비교한 결과는 최적화된 빌드의 성능과 다릅니다.
- **AP-008** iter: 0이나 아주 작은 반복 수로 통과시킵니다.
  - 이유: 아무것도 검사하지 않고 통과하는 공허한 참입니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-agents-md"></a>`src:agents-md`: `AGENTS.md` upstream 에이전트, 기여 지침(테스트 작성 권고 포함)
- <a id="src-llms-txt"></a>`src:llms-txt`: `llms.txt` 언어 모델용 CsCheck 요약
- <a id="src-skill-writing-tests"></a>`src:skill-writing-tests`: `plugins/cscheck/skills/writing-cscheck-tests/SKILL.md` CsCheck 테스트 작성 스킬
<!-- /GENERATED -->
