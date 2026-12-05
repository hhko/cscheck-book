<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C02 실습 프로젝트: 예제에서 규칙으로: 첫 속성

예제 테스트를 규칙으로 바꾸어 첫 속성을 작성합니다.

교재: [book/chapters/C02-from-examples-to-rules.md](../../book/chapters/C02-from-examples-to-rules.md)

## 학습목표

- **C02-O1** 예제 테스트를 "규칙 + 생성기" 형태의 속성으로 바꿉니다.
- **C02-O2** Sample의 bool 반환 형태와 예외(Action) 형태를 구분해 쓰고, 기본 반복 수(100회)를 확인합니다.
- **C02-O3** 왕복 속성을 작성합니다.
- **C02-O4** 찾은 반례를 이름 있는 예제 테스트로 남겨 두 방식을 함께 씁니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C02
.\scripts\test.ps1 -Chapter C02
.\scripts\test.ps1 -Chapter C02 -Kind Examples
.\scripts\exercise.ps1 C02-E1
.\scripts\exercise.ps1 C02-E2
.\scripts\exercise.ps1 C02-E3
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
