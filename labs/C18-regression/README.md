<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C18 실습 프로젝트: 회귀 테스트

Single과 Check.Hash로 결과를 고정해 회귀를 잡는 법을 익힙니다.

교재: [book/chapters/C18-regression.md](../../book/chapters/C18-regression.md)

## 학습목표

- **C18-O1** Single(predicate)로 조건을 만족하는 예를 찾아 시드로 고정하고, SingleLimit을 이해합니다.
- **C18-O2** Check.Hash로 결과를 고정하고 반올림, 캐시, 첫 차이 보고를 이해합니다.
- **C18-O3** HashStream으로 직렬화 결과를 해시합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C18
.\scripts\test.ps1 -Chapter C18
.\scripts\test.ps1 -Chapter C18 -Kind Examples
.\scripts\exercise.ps1 C18-E1
.\scripts\exercise.ps1 C18-E2
```

## 폴더

| 폴더 | 내용 |
|---|---|
| `Sut/` | 테스트 대상(정상 구현, 버그 변형, 뮤턴트). CsCheck, TUnit을 참조하지 않습니다 |
| `Common/` | 공통 헬퍼(scaffold가 만든 생성물, 수정 금지) |
| `Examples/` | 예제(모두 통과) |
| `Exercises/` | 과제 스텁(`[Explicit]`, 구현 전에는 실패) |
| `Solutions/` | 정답(스포일러 주의) |
