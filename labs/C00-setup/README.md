<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C00. 교재 안내와 실습 환경 — 실습 프로젝트

교재의 구성과 실습 프로젝트, 실행 스크립트를 익혀 장마다 코드를 빌드하고 실행할 수 있게 합니다.

교재: [book/chapters/C00-setup.md](../../book/chapters/C00-setup.md)

## 학습목표

- **C00-O1** 장마다 하나인 실습 프로젝트의 폴더 구성(Sut, Examples, Facts, Exercises, Solutions)과 scripts/*.ps1로 빌드, 실행, 과제 실행을 합니다.
- **C00-O2** CsCheck의 writeLine 출력을 TUnit 테스트 출력으로 연결하고 Release로 실행하는 이유를 설명합니다.
- **C00-O3** 스크립트가 출력하는 dotnet test --project와 --treenode-filter 명령, [Explicit] 과제 규칙과 종료 코드를 읽습니다.
- **C00-O4** 용어집과 SSOT(목차, 과제, 문답)를 학습 자료로 활용합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C00
.\scripts\test.ps1 -Chapter C00
.\scripts\test.ps1 -Chapter C00 -Kind Examples
.\scripts\exercise.ps1 C00-E1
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
