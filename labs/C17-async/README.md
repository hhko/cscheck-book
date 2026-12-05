<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C17 실습 프로젝트: 비동기 코드 테스트

비동기 코드를 표본 검사와 모델 기반으로 검사하는 법을 익힙니다.

교재: [book/chapters/C17-async.md](../../book/chapters/C17-async.md)

## 학습목표

- **C17-O1** SampleAsync의 여러 형태를 사용합니다.
- **C17-O2** SampleModelBasedAsync와 비동기 연산을 사용합니다.
- **C17-O3** 중복 호출 병합 캐시를 검증하고, Gen.Operation에 async 람다를 쓰면 안 되는 이유를 설명합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C17
.\scripts\test.ps1 -Chapter C17
.\scripts\test.ps1 -Chapter C17 -Kind Examples
.\scripts\exercise.ps1 C17-E1
.\scripts\exercise.ps1 C17-E2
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
