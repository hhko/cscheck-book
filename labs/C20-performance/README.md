<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C20. 성능 테스트 — 실습 프로젝트

Faster로 두 구현의 속도를 통계적으로 비교하는 법을 익힙니다.

교재: [book/chapters/C20-performance.md](../../book/chapters/C20-performance.md)

## 학습목표

- **C20-O1** Faster를 실행하고 출력(배율, sigma)을 해석합니다.
- **C20-O2** repeat, timeout, raiseexception과 EqualSkip, IInvoke를 사용합니다.
- **C20-O3** FasterAsync로 비동기 코드를 비교합니다.
- **C20-O4** 계층형 컴파일과 warmUp, allocAll로 측정을 정확하게 합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C20
.\scripts\test.ps1 -Chapter C20
.\scripts\test.ps1 -Chapter C20 -Kind Examples
.\scripts\exercise.ps1 C20-E1
.\scripts\exercise.ps1 C20-E2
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
