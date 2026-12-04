<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C26. Spec 사례 연구 — 실습 프로젝트

upstream의 명세 사례를 읽고 축소판을 다시 구현합니다.

교재: [book/chapters/C26-spec-case-studies.md](../../book/chapters/C26-spec-case-studies.md)

## 학습목표

- **C26-O1** upstream 명세 사례의 상태 설계와 요구사항 패턴을 읽어 냅니다.
- **C26-O2** 사례 하나를 축소판으로 다시 구현하고 전수 탐색으로 증명합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C26
.\scripts\test.ps1 -Chapter C26
.\scripts\test.ps1 -Chapter C26 -Kind Examples
.\scripts\exercise.ps1 C26-E1
.\scripts\exercise.ps1 C26-E2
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
