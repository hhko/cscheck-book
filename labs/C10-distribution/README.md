<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C10 실습 프로젝트: 분포 확인

생성기가 의도한 분포를 내는지 확인하는 법을 익힙니다.

교재: [book/chapters/C10-distribution.md](../../book/chapters/C10-distribution.md)

## 학습목표

- **C10-O1** classify로 분포 표를 출력하고 "/"로 중첩한 라벨을 읽습니다.
- **C10-O2** Check.ChiSquared로 분포를 통계적으로 검정합니다.
- **C10-O3** gen.Single()로 생성값을 미리 봅니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C10
.\scripts\test.ps1 -Chapter C10
.\scripts\test.ps1 -Chapter C10 -Kind Examples
.\scripts\exercise.ps1 C10-E1
.\scripts\exercise.ps1 C10-E2
.\scripts\exercise.ps1 C10-E3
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
