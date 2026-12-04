<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C16. 병렬, 동시성 테스트 — 실습 프로젝트

동시 실행 결과의 선형화 가능성을 검사하는 법을 익힙니다.

교재: [book/chapters/C16-parallel.md](../../book/chapters/C16-parallel.md)

## 학습목표

- **C16-O1** 선형화 가능성의 의미를 설명합니다.
- **C16-O2** SampleParallel 기본형과 모델 버전을 사용합니다.
- **C16-O3** replay와 스레드 접미사가 붙은 시드로 실패를 재생합니다.
- **C16-O4** 경쟁 조건 버그를 찾아 고칩니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C16
.\scripts\test.ps1 -Chapter C16
.\scripts\test.ps1 -Chapter C16 -Kind Examples
.\scripts\exercise.ps1 C16-E1
.\scripts\exercise.ps1 C16-E2
.\scripts\exercise.ps1 C16-E3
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
