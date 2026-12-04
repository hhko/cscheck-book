<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C24. 결함 주입 — 실습 프로젝트

명세에 결함을 넣어 요구사항이 충분한지 확인합니다.

교재: [book/chapters/C24-spec-faults.md](../../book/chapters/C24-spec-faults.md)

## 학습목표

- **C24-O1** Fault를 선언하고 Faults, SampleFaults로 검사합니다.
- **C24-O2** FaultOutcome, CaughtBy, Unexercised로 결과를 해석합니다.
- **C24-O3** 퇴화 방지 쌍으로 요구사항이 항상 참이 되는 것을 막습니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C24
.\scripts\test.ps1 -Chapter C24
.\scripts\test.ps1 -Chapter C24 -Kind Examples
.\scripts\exercise.ps1 C24-E1
.\scripts\exercise.ps1 C24-E2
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
