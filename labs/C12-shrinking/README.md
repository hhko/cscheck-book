<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C12. 축소의 원리 — 실습 프로젝트

CsCheck의 축소가 어떻게 동작하는지 이해하고 축소 품질을 판단합니다.

교재: [book/chapters/C12-shrinking.md](../../book/chapters/C12-shrinking.md)

## 학습목표

- **C12-O1** 병렬 몬테카를로 축소와 공유 최소값, skipped의 의미를 설명합니다.
- **C12-O2** Arb 방식, 트리 방식 축소와 비교해 장단점을 설명합니다.
- **C12-O3** 축소를 시드로 이어 가고, Shrinking Challenge 문제로 축소 품질을 확인합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C12
.\scripts\test.ps1 -Chapter C12
.\scripts\test.ps1 -Chapter C12 -Kind Examples
.\scripts\exercise.ps1 C12-E1
.\scripts\exercise.ps1 C12-E2
.\scripts\exercise.ps1 C12-E3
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
