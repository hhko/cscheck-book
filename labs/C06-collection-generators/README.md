<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C06. 컬렉션 생성기 — 실습 프로젝트

배열, 리스트, 집합, 사전 생성기와 길이 지정, 유일 컬렉션을 익힙니다.

교재: [book/chapters/C06-collection-generators.md](../../book/chapters/C06-collection-generators.md)

## 학습목표

- **C06-O1** Array, List, HashSet, Dictionary, SortedDictionary, Array2D 생성기를 사용합니다.
- **C06-O2** 길이 지정과 Nonempty, 기본 길이(0~127)와 길이 우선 축소를 이해합니다.
- **C06-O3** 유일 원소 컬렉션(ArrayUnique)과 그 한계를 다룹니다.
- **C06-O4** 확장 프로퍼티에 using CsCheck가 필요한 이유(CS1061)를 설명합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C06
.\scripts\test.ps1 -Chapter C06
.\scripts\test.ps1 -Chapter C06 -Kind Examples
.\scripts\exercise.ps1 C06-E1
.\scripts\exercise.ps1 C06-E2
.\scripts\exercise.ps1 C06-E3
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
