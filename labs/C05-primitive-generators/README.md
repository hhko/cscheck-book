<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C05 실습 프로젝트: 기본 생성기와 값 분포

정수, 실수, 문자, 문자열, 날짜, 기타 기본 생성기와 그 분포를 익힙니다.

교재: [book/chapters/C05-primitive-generators.md](../../book/chapters/C05-primitive-generators.md)

## 학습목표

- **C05-O1** 정수 생성기의 범위 인덱서와 Uniform, Positive, NonNegative, 5.0의 극값 분포를 사용합니다.
- **C05-O2** 실수 생성기의 기본 분포와 Unit, OneTwo, Special, Decimal 생성기를 사용합니다.
- **C05-O3** 문자, 문자열 생성기의 범위와 문자 집합, AlphaNumeric을 사용합니다.
- **C05-O4** 날짜, 시간 생성기를 사용하고 범위 지정이 없는 타입을 다룹니다.
- **C05-O5** Bool, Guid, Enum 생성기를 쓰고, Gen.Single(float)과 gen.Single()의 이름 혼동을 피합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C05
.\scripts\test.ps1 -Chapter C05
.\scripts\test.ps1 -Chapter C05 -Kind Examples
.\scripts\exercise.ps1 C05-E1
.\scripts\exercise.ps1 C05-E2
.\scripts\exercise.ps1 C05-E3
```

## 폴더

| 폴더 | 내용 |
|---|---|
| `Sut/` | 테스트 대상(정상 구현, 버그 변형, 뮤턴트). CsCheck, TUnit을 참조하지 않습니다 |
| `Common/` | 공통 헬퍼(scaffold가 만든 생성물, 수정 금지) |
| `Examples/` | 예제(모두 통과) |
| `Facts/` | Q&A, FAQ의 사실 주장을 확인하는 테스트 |
| `Exercises/` | 과제 스텁(`[Explicit]`, 구현 전에는 실패) |
| `Solutions/` | 정답(스포일러 주의) |
