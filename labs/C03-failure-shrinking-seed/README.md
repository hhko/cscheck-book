<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C03 실습 프로젝트: 실패, 축소, 시드 재현

실패 메시지를 읽고, 같은 실패를 재현하고, 더 단순한 반례를 얻는 법을 익힙니다.

교재: [book/chapters/C03-failure-shrinking-seed.md](../../book/chapters/C03-failure-shrinking-seed.md)

## 학습목표

- **C03-O1** 실패 메시지(seed, shrinks, skipped, total, 마지막 줄의 반례)를 해석합니다.
- **C03-O2** seed: 인자와 CsCheck_Seed로 실패를 재현하고 축소를 이어 갑니다.
- **C03-O3** print:로 반례 출력을 읽기 쉽게 바꾸고, InnerException으로 원래 예외를 확인합니다.
- **C03-O4** 반례를 예제 테스트로 승격하고, Where로 반례를 제외해 다른 종류의 실패를 찾습니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C03
.\scripts\test.ps1 -Chapter C03
.\scripts\test.ps1 -Chapter C03 -Kind Examples
.\scripts\exercise.ps1 C03-E1
.\scripts\exercise.ps1 C03-E2
.\scripts\exercise.ps1 C03-E3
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
