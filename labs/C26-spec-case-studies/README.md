<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C26 실습 프로젝트: Spec 사례 연구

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
| `Sut/` | 테스트 대상(정상 구현, 버그 변형, 뮤턴트). CsCheck, TUnit을 참조하지 않습니다 |
| `Common/` | 공통 헬퍼(scaffold가 만든 생성물, 수정 금지) |
| `Exercises/` | 과제 스텁(`[Explicit]`, 구현 전에는 실패) |
| `Solutions/` | 정답(스포일러 주의) |
| `Specs/` | 명세(Spec)와 그 테스트 |
