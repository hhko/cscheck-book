<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C25. 구현 적합성 — 실습 프로젝트

실제 구현이 명세를 따르는지 Conform, ConformExhaustive로 검증합니다.

교재: [book/chapters/C25-spec-conformance.md](../../book/chapters/C25-spec-conformance.md)

## 학습목표

- **C25-O1** Conform으로 구현을 명세의 무작위 트레이스에 따라 실행하고 Transition을 해석합니다.
- **C25-O2** ConformExhaustive와 clone:으로 모든 전이에서 구현을 검사합니다.
- **C25-O3** 구현의 비결정성을 다룹니다.
- **C25-O4** GenTrace와 Trace로 트레이스를 직접 생성하고 출력합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C25
.\scripts\test.ps1 -Chapter C25
.\scripts\test.ps1 -Chapter C25 -Kind Examples
.\scripts\exercise.ps1 C25-E1
.\scripts\exercise.ps1 C25-E2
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
