<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C29. AI 에이전트와 테스트 갭 — 실습 프로젝트

AI 에이전트용 문서와 플러그인 스킬을 이해하고 테스트 갭을 측정합니다.

교재: [book/chapters/C29-ai-and-test-gaps.md](../../book/chapters/C29-ai-and-test-gaps.md)

## 학습목표

- **C29-O1** llms.txt, AGENTS.md와 플러그인 스킬 3종의 역할을 설명합니다.
- **C29-O2** uncovered, candidates, mutants 스크립트로 테스트 갭을 측정하고 결과를 기록합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C29
.\scripts\test.ps1 -Chapter C29
.\scripts\test.ps1 -Chapter C29 -Kind Examples
.\scripts\exercise.ps1 C29-E1
```

## 폴더

| 폴더 | 내용 |
|---|---|
| `Sut/` | 테스트 대상(정상, 버그, 뮤턴트). CsCheck, TUnit을 참조하지 않는다 |
| `Common/` | 공통 헬퍼(생성물, 수정 금지) |
| `Examples/` | 예제(항상 통과) |
| `Facts/` | Q&A, FAQ 사실 확인 테스트 |
| `Exercises/` | 과제 스텁([Explicit]) |
| `Solutions/` | 정답(스포일러 주의) |
| `Specs/` | 명세(Part 6) |
