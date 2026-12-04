<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C15. 메타모픽 테스트 — 실습 프로젝트

정답을 모를 때 두 실행 사이의 관계로 검사하는 법을 익힙니다.

교재: [book/chapters/C15-metamorphic.md](../../book/chapters/C15-metamorphic.md)

## 학습목표

- **C15-O1** SampleMetamorphic과 Gen.Metamorphic으로 메타모픽 테스트를 작성합니다.
- **C15-O2** 메타모픽 관계 카탈로그(순서 무관, 부호 대칭, 분할, 병합, 단조성)를 적용합니다.
- **C15-O3** Sample로 메타모픽 관계를 직접 검사하고, Alabama paradox 같은 사례를 다룹니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C15
.\scripts\test.ps1 -Chapter C15
.\scripts\test.ps1 -Chapter C15 -Kind Examples
.\scripts\exercise.ps1 C15-E1
.\scripts\exercise.ps1 C15-E2
.\scripts\exercise.ps1 C15-E3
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
