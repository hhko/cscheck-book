<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C07. 조합 I: Select, Where, OneOf, Frequency — 실습 프로젝트

생성기를 변환하고 조합하고 거르고 섞는 기본 조합자를 익힙니다.

교재: [book/chapters/C07-combinators-1.md](../../book/chapters/C07-combinators-1.md)

## 학습목표

- **C07-O1** Select로 값을 변환하고 생성기 2~16개를 조합합니다.
- **C07-O2** Where와 WhereLimit을 쓰고, 필터 대신 생성으로 조건을 만족시킵니다.
- **C07-O3** OneOf, Frequency로 경계값과 특수 사례를 섞습니다.
- **C07-O4** Const, Null, Nullable 생성기를 사용합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C07
.\scripts\test.ps1 -Chapter C07
.\scripts\test.ps1 -Chapter C07 -Kind Examples
.\scripts\exercise.ps1 C07-E1
.\scripts\exercise.ps1 C07-E2
.\scripts\exercise.ps1 C07-E3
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
