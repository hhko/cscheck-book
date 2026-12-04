<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C28. PBT, CsCheck 모범 사례와 안티패턴 — 실습 프로젝트

분야별 모범 사례를 익히고, 안티패턴을 코드로 재현해 고친 버전과 비교합니다.

교재: [book/chapters/C28-best-practices.md](../../book/chapters/C28-best-practices.md)

## 학습목표

- **C28-O1** 속성, 생성기, 실패 처리, 실행 예산, 상태, 회귀, 성능, Spec, 코드 구성 분야의 모범 사례 체크리스트를 적용합니다.
- **C28-O2** 안티패턴마다 문제를 재현하는 테스트와 고친 테스트를 비교합니다.
- **C28-O3** upstream 권고를 체크리스트로 정리합니다.
- **C28-O4** 리뷰 체크리스트로 약한 테스트 모음을 진단하고 고칩니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C28
.\scripts\test.ps1 -Chapter C28
.\scripts\test.ps1 -Chapter C28 -Kind Examples
.\scripts\exercise.ps1 C28-E1
.\scripts\exercise.ps1 C28-E2
.\scripts\exercise.ps1 C28-E3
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
