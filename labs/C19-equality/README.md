<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C19 실습 프로젝트: 동등성 계약 테스트

Equals, GetHashCode, == 계약과 필드 완전성을 Check.Equality로 검증합니다.

교재: [book/chapters/C19-equality.md](../../book/chapters/C19-equality.md)

## 학습목표

- **C19-O1** Check.Equality로 동등성 계약을 검사합니다.
- **C19-O2** Compared, Ignored로 필드를 선언하고, 세터 오버로드 함정을 피합니다.
- **C19-O3** IEqualityComparer와 Case, Union으로 공용체 타입을 검사하고, C# 15 union 타입은 UnionFields로 검사합니다.
- **C19-O4** CompareTo처럼 Equality가 다루지 않는 계약은 Sample로 검사합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C19
.\scripts\test.ps1 -Chapter C19
.\scripts\test.ps1 -Chapter C19 -Kind Examples
.\scripts\exercise.ps1 C19-E1
.\scripts\exercise.ps1 C19-E2
.\scripts\exercise.ps1 C19-E3
```

## 폴더

| 폴더 | 내용 |
|---|---|
| `Sut/` | 테스트 대상(정상 구현, 버그 변형, 뮤턴트). CsCheck, TUnit을 참조하지 않습니다 |
| `Common/` | 공통 헬퍼(scaffold가 만든 생성물, 수정 금지) |
| `Examples/` | 예제(모두 통과) |
| `Exercises/` | 과제 스텁(`[Explicit]`, 구현 전에는 실패) |
| `Solutions/` | 정답(스포일러 주의) |
