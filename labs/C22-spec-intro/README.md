<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C22. Spec 입문 — 실습 프로젝트

요구사항을 상태 기계로 옮기고 전수 탐색으로 증명합니다.

교재: [book/chapters/C22-spec-intro.md](../../book/chapters/C22-spec-intro.md)

## 학습목표

- **C22-O1** Spec.From, Action, Terminal로 요구사항을 상태 기계로 옮깁니다.
- **C22-O2** Invariant, Reachable, Never, Rule 요구사항과 Print를 사용합니다.
- **C22-O3** Check.Exhaustive 결과(SpecReport)를 읽고 상태, 전이 수를 테스트에 고정합니다.
- **C22-O4** Check.Mermaid로 상태도를 문서에 넣습니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C22
.\scripts\test.ps1 -Chapter C22
.\scripts\test.ps1 -Chapter C22 -Kind Examples
.\scripts\exercise.ps1 C22-E1
.\scripts\exercise.ps1 C22-E2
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
