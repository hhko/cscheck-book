<!-- GENERATED from ssot/curriculum.yaml — 직접 수정 금지 -->
# C01 실습 프로젝트: 기존 테스트의 한계와 PBT가 필요한 이유

예제 기반 테스트가 무엇을 보장하고 무엇을 놓치는지 코드로 확인하고, 속성 기반 테스트가 그 틈을 어떻게 메우는지 이해합니다.

교재: [book/chapters/C01-why-pbt.md](../../book/chapters/C01-why-pbt.md)

## 학습목표

- **C01-O1** 예제 기반 테스트의 한계(선택 편향, 경계값 누락, 조합 폭발, 공유된 오해)를 코드로 확인합니다.
- **C01-O2** 통과하는 예제 테스트와 100% 라인 커버리지에도 남는 버그(중간값 계산의 정수 오버플로, 서로게이트 쌍을 자르는 문자열 절단)를 속성 하나로 찾습니다.
- **C01-O3** 뮤턴트 검출 수로 예제 테스트와 속성의 강도를 비교합니다.
- **C01-O4** PBT가 더하는 것(규칙 서술, 입력 자동 탐색, 축소, 시드 재현)과 비용, 예제 테스트가 더 나은 경우를 설명합니다.
- **C01-O5** CsCheck가 지원하는 테스트 스타일(random, model-based, metamorphic, parallel, regression, performance, spec)과 교재의 학습 경로를 파악합니다.

## 실행

```powershell
.\scripts\build.ps1 -Chapter C01
.\scripts\test.ps1 -Chapter C01
.\scripts\test.ps1 -Chapter C01 -Kind Examples
.\scripts\exercise.ps1 C01-E1
.\scripts\exercise.ps1 C01-E2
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
