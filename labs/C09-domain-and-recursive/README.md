<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C09. 도메인 모델, 재귀, 경계 생성 — 실습 프로젝트

도메인 생성기 라이브러리와 재귀 구조 생성, 경계 사례 생성을 익힙니다.

교재: [book/chapters/C09-domain-and-recursive.md](../../book/chapters/C09-domain-and-recursive.md)

## 학습목표

- **C09-O1** record 도메인 생성기 라이브러리를 만들고, 필터 대신 구성으로 제약을 만족시킵니다.
- **C09-O2** Recursive로 깊이를 제한한 재귀 구조를 만들고, GenMap으로 깊이별 생성기를 바꿉니다.
- **C09-O3** 동점과 "같은 값 다른 표현"(예: 1m과 1.00m)을 생성해 경계를 검사합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C09
.\scripts\test.ps1 -Chapter C09
.\scripts\test.ps1 -Chapter C09 -Kind Examples
.\scripts\exercise.ps1 C09-E1
.\scripts\exercise.ps1 C09-E2
.\scripts\exercise.ps1 C09-E3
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
