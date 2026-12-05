<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C08 실습 프로젝트: 조합 II: SelectMany, 쿼리 구문, 섞기

앞 값에 의존하는 생성과 LINQ 쿼리 구문, 섞기와 복제를 익힙니다.

교재: [book/chapters/C08-combinators-2.md](../../book/chapters/C08-combinators-2.md)

## 학습목표

- **C08-O1** SelectMany로 의존 생성을 하고, 5.0부터 IGen<R>을 돌려줄 수 있음을 활용합니다.
- **C08-O2** LINQ 쿼리 구문으로 생성기를 조합하고 축소 순서를 이해합니다.
- **C08-O3** Shuffle, ShuffleSelect, Clone을 사용합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C08
.\scripts\test.ps1 -Chapter C08
.\scripts\test.ps1 -Chapter C08 -Kind Examples
.\scripts\exercise.ps1 C08-E1
.\scripts\exercise.ps1 C08-E2
.\scripts\exercise.ps1 C08-E3
```

## 폴더

| 폴더 | 내용 |
|---|---|
| `Sut/` | 테스트 대상(정상 구현, 버그 변형, 뮤턴트). CsCheck, TUnit을 참조하지 않습니다 |
| `Common/` | 공통 헬퍼(scaffold가 만든 생성물, 수정 금지) |
| `Examples/` | 예제(모두 통과) |
| `Exercises/` | 과제 스텁(`[Explicit]`, 구현 전에는 실패) |
| `Solutions/` | 정답(스포일러 주의) |
