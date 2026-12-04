<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C14. 모델 기반 테스트 — 실습 프로젝트

실제 구현과 단순한 모델에 같은 연산을 적용해 비교하는 테스트를 익힙니다.

교재: [book/chapters/C14-model-based.md](../../book/chapters/C14-model-based.md)

## 학습목표

- **C14-O1** SampleModelBased와 Gen.Operation으로 모델 기반 테스트를 작성합니다.
- **C14-O2** Check.Equal과 EqualUnordered의 비교 의미를 이해합니다.
- **C14-O3** 반환값은 연산 안에서 검사하고, print와 classify로 연산 커버리지를 확인합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C14
.\scripts\test.ps1 -Chapter C14
.\scripts\test.ps1 -Chapter C14 -Kind Examples
.\scripts\exercise.ps1 C14-E1
.\scripts\exercise.ps1 C14-E2
.\scripts\exercise.ps1 C14-E3
.\scripts\exercise.ps1 C14-E4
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
