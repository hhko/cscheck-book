<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C27. 실전 도입 전략 — 실습 프로젝트

기존 프로젝트에 PBT를 들이는 순서와 기법 선택 기준을 익힙니다.

교재: [book/chapters/C27-practical-strategies.md](../../book/chapters/C27-practical-strategies.md)

## 학습목표

- **C27-O1** 문제 유형별로 Sample, ModelBased, Metamorphic, Parallel, Hash, Faster, Spec 중 알맞은 기법을 고릅니다.
- **C27-O2** 기존 테스트 스위트에 PBT를 들이는 순서와 예제 테스트와의 공존 방식을 정합니다.
- **C27-O3** 장시간 실행과 뮤턴트로 통과한 테스트를 믿을 근거를 만듭니다.
- **C27-O4** 구버전을 오라클로 삼고 Faster로 성능까지 확인하는 리팩터링 안전망을 만듭니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C27
.\scripts\test.ps1 -Chapter C27
.\scripts\test.ps1 -Chapter C27 -Kind Examples
.\scripts\exercise.ps1 C27-E1
.\scripts\exercise.ps1 C27-E2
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
