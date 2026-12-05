<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C11 실습 프로젝트: 사용자 정의 생성기

Gen<T>를 직접 구현하는 규약과 PCG, Size를 익힙니다.

교재: [book/chapters/C11-custom-generators.md](../../book/chapters/C11-custom-generators.md)

## 학습목표

- **C11-O1** Gen<T>를 상속해 Generate(PCG, Size?, out Size) 규약을 지키는 생성기를 구현합니다.
- **C11-O2** PCG의 공개 멤버로 난수를 뽑고 시드를 다룹니다.
- **C11-O3** Size의 순서와 min 인자를 이용한 조기 중단을 구현합니다.
- **C11-O4** 결정론을 지키고 Gen.Seed로 시드 생성기를 씁니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C11
.\scripts\test.ps1 -Chapter C11
.\scripts\test.ps1 -Chapter C11 -Kind Examples
.\scripts\exercise.ps1 C11-E1
.\scripts\exercise.ps1 C11-E2
.\scripts\exercise.ps1 C11-E3
```

## 폴더

| 폴더 | 내용 |
|---|---|
| `Sut/` | 테스트 대상(정상 구현, 버그 변형, 뮤턴트). CsCheck, TUnit을 참조하지 않습니다 |
| `Common/` | 공통 헬퍼(scaffold가 만든 생성물, 수정 금지) |
| `Examples/` | 예제(모두 통과) |
| `Exercises/` | 과제 스텁(`[Explicit]`, 구현 전에는 실패) |
| `Solutions/` | 정답(스포일러 주의) |
