<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C13 실습 프로젝트: 실행 설정, CI, 로깅

반복 수, 시간, 시드, 스레드 설정과 환경변수, CI 전략, 로깅을 익힙니다.

교재: [book/chapters/C13-settings-ci-logging.md](../../book/chapters/C13-settings-ci-logging.md)

## 학습목표

- **C13-O1** iter, time, seed, threads의 우선순위와 Check 정적 프로퍼티를 사용합니다.
- **C13-O2** CsCheck_* 환경변수와 5.0의 설정 검증을 확인합니다.
- **C13-O3** iter: 0 같은 공허한 참과 threads: 1이 필요한 경우를 구분합니다.
- **C13-O4** Tyche 로거와 사용자 정의 ISampleLogger로 표본을 기록합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C13
.\scripts\test.ps1 -Chapter C13
.\scripts\test.ps1 -Chapter C13 -Kind Examples
.\scripts\exercise.ps1 C13-E1
.\scripts\exercise.ps1 C13-E2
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
