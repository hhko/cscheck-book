<!-- GENERATED:head from ssot — 직접 수정 금지 -->
# C29. AI 에이전트와 테스트 갭

> Part 7. 실전 모범 사례와 생태계, 상태 `verified`, 실습 [`labs/C29-ai-and-test-gaps`](../../labs/C29-ai-and-test-gaps/README.md), 선수 장 [C28](C28-best-practices.md)

## 목적

AI 에이전트용 문서와 플러그인 스킬을 이해하고 테스트 갭을 측정합니다.

## 학습목표

| ID | 목표 |
|---|---|
| C29-O1 | llms.txt, AGENTS.md와 플러그인 스킬 3종의 역할을 설명합니다. |
| C29-O2 | uncovered, candidates, mutants 스크립트로 테스트 갭을 측정하고 결과를 기록합니다. |

## 배경

CsCheck는 llms.txt, AGENTS.md, 에이전트 스킬을 제공합니다. 갭 측정 스크립트는 커버리지와 뮤턴트로 테스트가 놓친 곳을 찾습니다.

## 새 용어

| 용어 | 영문 | 정의 |
|---|---|---|
| [테스트 갭](../appendix/E-glossary.md#t-test-gap) | test gap | 테스트가 검증하지 못하는 코드나 동작. |
| [AI 에이전트](../appendix/E-glossary.md#t-ai-agent) | AI agent | 도구를 써서 작업을 스스로 수행하는 언어 모델 기반 프로그램. |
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
| C29-E1 | A 속성 작성 | ★★☆ | 테스트 갭 기록 | `.\scripts\exercise.ps1 C29-E1` |

### C29-E1. 테스트 갭 기록

갭 측정 결과를 읽고 빠진 속성을 추가합니다.

- 목표: C29-O2
- 스텁: `CsCheckBook.C29.Exercises.C29Exercises.Close_the_recorded_gaps`
<!-- /GENERATED -->

## 정답 해설

<!-- TODO(작성): 정답 해설 -->

<!-- GENERATED:practices from ssot — 직접 수정 금지 -->
## 모범 사례, 함정

이 장에서 새로 도입하는 모범 사례는 없습니다. 전체 목록은 [부록 H](../appendix/H-practices.md)에 있습니다.
<!-- /GENERATED -->

<!-- GENERATED:releases from ssot — 직접 수정 금지 -->
## 관련 릴리스

이 장과 직접 관련된 릴리스 항목은 없습니다.
<!-- /GENERATED -->

<!-- GENERATED:sources from ssot — 직접 수정 금지 -->
## 출처, 더 읽을거리

- <a id="src-llms-txt"></a>`src:llms-txt` — `llms.txt` 언어 모델용 CsCheck 요약
- <a id="src-skill-finding-gaps"></a>`src:skill-finding-gaps` — `plugins/cscheck/skills/finding-test-gaps/SKILL.md` 테스트 갭 찾기 스킬
- <a id="src-skill-closing-gaps"></a>`src:skill-closing-gaps` — `plugins/cscheck/skills/closing-test-gaps/SKILL.md` 테스트 갭 메우기 스킬
<!-- /GENERATED -->
