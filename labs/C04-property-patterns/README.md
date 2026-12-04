<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C04. 좋은 속성 찾기: 패턴 카탈로그 — 실습 프로젝트

속성을 떠올리는 대표 패턴을 익히고, 의미 없는 속성을 피하는 법을 배웁니다.

교재: [book/chapters/C04-property-patterns.md](../../book/chapters/C04-property-patterns.md)

## 학습목표

- **C04-O1** 왕복, 불변식, 멱등 패턴으로 속성을 작성합니다.
- **C04-O2** 오라클, 귀납, 대수 법칙 패턴을 쓰고, 부동소수점은 AreClose, Ulps로 근사 비교합니다.
- **C04-O3** 답을 먼저 생성하는 속성과 "예외 없음" 속성을 작성합니다.
- **C04-O4** 동어반복 속성과 공유된 버그 맹점을 피하고, 오라클 자체를 검증합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C04
.\scripts\test.ps1 -Chapter C04
.\scripts\test.ps1 -Chapter C04 -Kind Examples
.\scripts\exercise.ps1 C04-E1
.\scripts\exercise.ps1 C04-E2
.\scripts\exercise.ps1 C04-E3
.\scripts\exercise.ps1 C04-E4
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
