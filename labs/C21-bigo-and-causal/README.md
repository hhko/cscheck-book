<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C21. 복잡도, 인과 프로파일링 — 실습 프로젝트

BigO로 복잡도를 추정하고 Causal.Profile로 개선 효과가 큰 영역을 찾습니다.

교재: [book/chapters/C21-bigo-and-causal.md](../../book/chapters/C21-bigo-and-causal.md)

## 학습목표

- **C21-O1** Check.BigO로 알고리즘의 점근 복잡도를 추정합니다.
- **C21-O2** Causal.Profile과 RegionStart, RegionEnd로 인과 프로파일링을 합니다.
- **C21-O3** Causal.Result와 MedianEstimate를 해석합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C21
.\scripts\test.ps1 -Chapter C21
.\scripts\test.ps1 -Chapter C21 -Kind Examples
.\scripts\exercise.ps1 C21-E1
.\scripts\exercise.ps1 C21-E2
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
