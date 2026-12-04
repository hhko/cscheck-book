<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C23. 요구사항 심화 — 실습 프로젝트

시간 순서와 횟수에 관한 요구사항, 위반 분석, 표본 탐색과 경계를 익힙니다.

교재: [book/chapters/C23-spec-requirements.md](../../book/chapters/C23-spec-requirements.md)

## 학습목표

- **C23-O1** Response, Precedes, NeverAfter, AtMost 요구사항을 쓰고 until, over의 함정을 피합니다.
- **C23-O2** Exhaustive(out violation)로 위반을 받아 SpecViolation을 분석합니다.
- **C23-O3** 큰 상태 공간은 Check.Sample로 표본 탐색하고 Boundary로 경계를 정합니다.
- **C23-O4** 사용자 정의 Equals와 대칭 축소가 탐색을 망치는 경우를 구분합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C23
.\scripts\test.ps1 -Chapter C23
.\scripts\test.ps1 -Chapter C23 -Kind Examples
.\scripts\exercise.ps1 C23-E1
.\scripts\exercise.ps1 C23-E2
.\scripts\exercise.ps1 C23-E3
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
