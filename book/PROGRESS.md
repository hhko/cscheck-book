# PROGRESS

진행 SSOT입니다. 장 상태는 `ssot/curriculum.yaml`(게이트만 변경)에 있고 여기에는 작업 체크리스트만 둡니다.
완료 표시 `[x]`에는 PASS인 게이트 ID(`G-####`)가 있어야 합니다(D-011).

<!-- GENERATED:status from ssot/curriculum.yaml + book/gate-log.jsonl — 직접 수정 금지 -->
- 현재 단계: **2단계**
- 장 상태: planned 13 · coded 0 · verified 22 · written 0 (전체 35)
- 마지막 게이트: G-0070 turn  **PASS** (2026-12-05 00:22:01)
<!-- /GENERATED -->

## 현재 초점

- 2단계 진행 중. Part 0(C00) 완료(G-0011 장, G-0012 Part). Part I(C01~C04) 완료(G-0016·G-0020·G-0022·G-0024 장, G-0025 Part). Part II(C05~C11) 완료(G-0027·G-0029·G-0031·G-0033·G-0035·G-0037·G-0040 장, G-0042 Part). Part III(C12~C13) 완료(G-0044·G-0047 장, G-0049 Part). Part IV(C14~C17) 완료(G-0052·G-0054·G-0056·G-0058 장, G-0060 Part). Part V: C18 verified(G-0063, G-0062는 B 유형 정답의 ShouldFail 누락으로 FAIL), C19 verified(G-0065), C20 verified(G-0067), C21 verified(G-0069), 다음은 Part V 게이트.
- 장을 시작할 때 curriculum 상태를 planned → coded로 손으로 바꿉니다(D-009). 게이트는 planned에서 verified로 건너뛰지 못합니다(G-0015).
- verified 장에만 걸리는 validate 규칙(D 유형 mutants 목록 등)은 장 게이트가 승격 전에 검사하지 못합니다. 장 게이트 전에 exercises·qa 항목을 모두 채웁니다(G-0017).
- Bash heredoc은 C# 문자열의 백슬래시 시퀀스를 바꿀 수 있습니다. 백슬래시가 있는 C# 파일은 Write 도구로 씁니다.
- 반례 단언은 정확한 축소 결과(값)보다 반례가 가진 성질(패치가 9, 거리 > int.MaxValue)을 검사합니다. 축소 결과는 반복 수와 시드에 따라 달라질 수 있습니다.
- 드문 입력(경계값, 극값)에 기대는 ShouldFail 시연은 놓칠 확률을 계산해 iter를 정합니다(목표: 1e-6 미만).
- D 유형 과제가 있는 장은 curriculum helpers에 MutantAssert가 있어야 합니다(D-020). C08·C11·C14에 추가했습니다.
- 사용자 정의 생성기의 Generate는 파생 타입으로 부르면 usage가 Gen<T>.Generate로 잡히지 않습니다. 기반 타입·인터페이스 변수로 부릅니다(G-0039, G-0046). 새 장은 게이트 전에 이 점을 확인합니다.
- Check 정적 프로퍼티는 프로세스 전역입니다. 테스트에서 유효한 값으로 바꾸지 않고, 실행 횟수를 세어 기본값을 확인합니다. 환경변수 검증은 CsCheck를 격리된 AssemblyLoadContext에 올려 정적 생성자를 다시 돌립니다(C13-F2).
- SampleModelBased의 classify 표는 연산을 넘긴 순서대로 Op0, Op1…로 부릅니다(연산 이름이 아님). 연산 반환값은 실제 쪽에 기록하고 모델 연산에서 비교합니다(C14 RingProbe).
- 장 게이트 전에 `tool.ps1 csharp`와 `scaffold --verify`를 먼저 돌립니다(G-0051).
- SampleParallel 실패 메시지의 시드에는 스레드 배치가 없습니다. "On Threads: [0, 1]"을 "[0,1]"로 바꿔 시드 뒤에 붙이고 replay로 되풀이합니다. 경쟁 SUT는 Thread.Yield로 경쟁 창을 넓혀 검출을 안정시킵니다(C16).
- Check.Hash 기대값은 expected 없이 한 번 돌려 'Hash is N'으로 얻고 상수로 적습니다. 첫 차이 보고는 같은 memberName의 캐시 파일이 있을 때만 나옵니다(C18).
- Check.Equality의 필드·경우 검사 실패는 Sample 실패로 감싸지므로 상세 메시지는 InnerException에 있습니다(C19).
- Faster 테스트는 차이가 큰 구현(O(n) 대 O(n²))끼리 비교하고 threads: 1과 NotInParallel("Faster")로 잡음을 줄입니다. 비슷한 구현은 raiseexception: false와 writeLine으로 결과 줄만 확인합니다(C20).
- Causal 영역 표시는 Sut가 CsCheck를 참조하지 않도록 호출 쪽 고리(Action<string, Action>)로 넣습니다. 동시 작업의 인과 효과는 Thread 둘로 만들어 스레드 풀 혼잡을 피합니다(C21).
- 축소는 더 작은 크기의 값을 무작위로 찾습니다. 반례가 최솟값까지 줄어든다고 단언하려면 그 값이 나올 확률로 iter를 정합니다(C11).
- 난수 시드를 Gen.Int 배열로 여러 개 만들면 특수값(0, -1 등)이 겹쳐 분포 검정이 깨집니다. 시드 하나로 Random을 만들어 이어 씁니다(C10).
- `gen.Single(조건)`은 값을 돌려주지 않고 찾은 시드를 예외로 알립니다. `Single(조건, 시드)`로 재생합니다.
- C01 교훈: Gen.Int의 극값은 약 64번에 1번이라 극값에서만 드러나는 버그는 기본 100회로 놓칠 수 있습니다. iter를 늘려 결정적으로 만듭니다.
- 도구 인자 해석 수정(D-019): contract --trx, status --min 값이 버려지던 문제. 장·2단계 게이트가 이제 실제로 돕니다.

## 단계별 체크리스트

### 1단계 (사용자 승인)

- [x] S1-01 작업 공간: git, PLAN.md, PROGRESS.md, decisions.md, CLAUDE.md, gates.yaml (cd139f5, G-0003)
- [x] S1-02 빌드 기반: global.json, Directory.*.props/targets, .editorconfig, labs 공통 설정, lab 템플릿 (cd139f5, G-0003)
- [x] S1-03 도구 v1: snapshot·release-notes·usage·coverage·ssot·scaffold·render·terms·sources·gate·ledger·reference·check·selftest (cd139f5, G-0003)
- [x] S1-04 SSOT 초기 작성: curriculum·glossary·sources·release-map·api-scope·exercises·qa·sut-catalog·practices·STYLE-GUIDE·README·business-rules (cd139f5, G-0003)
- [x] S1-05 scaffold와 render: labs C00~C29, capstone 뼈대, 장 md, 부록, slnx, chapters.json (cd139f5, G-0003)
- [x] S1-06 실행 스크립트 9종과 _common.ps1, 인코딩 정책(D-018) (cd139f5, G-0003)
- [x] S1-07 스크립트 시나리오(PS 5.1·7)와 실수 주입 검증 (cd139f5, G-0003)
- [x] S1-08 계획 커버리지 100% (cd139f5, G-0003)
- [x] S1-09 1단계 게이트(기준선 기록) (G-0003)
- [x] S1-10 2~4단계 시작 안내: book/GOAL-PROMPTS.md(/goal 문장과 실행 방법) (G-0003)

### 2단계 (코드 우선 구현)

- [x] S2-P1 Part I(C01~C04) 장 게이트 verified와 Part 게이트 (G-0024, G-0025)
- [x] S2-P2 Part II(C05~C11) (G-0027~G-0040, Part G-0042)
- [x] S2-P3 Part III(C12~C13) (G-0044·G-0047, Part G-0049)
- [x] S2-P4 Part IV(C14~C17) (G-0052·G-0054·G-0056·G-0058, Part G-0060)
- [ ] S2-P5 Part V(C18~C21)
- [ ] S2-P6 Part VI(C22~C26)
- [ ] S2-P7 Part VII(C27~C29)
- [ ] S2-P8 Part VIII(C30~C34, OrderFlow)
- [x] S2-P0 Part 0(C00) verified (G-0011, G-0012)
- [ ] S2-99 2단계 게이트

### 3단계 (MD 본문)

- [ ] S3-01 장 본문 C00~C34 written과 Part 게이트
- [ ] S3-02 부록 C·D 작성
- [ ] S3-99 3단계 게이트

### 4단계 (최종 검증)

- [ ] S4-01 README 완성과 지표 요약
- [ ] S4-99 4단계 게이트

## 막힌 점 / 결정 대기

- (없음)

## 다음 할 일

1. S2-P5 Part V 게이트(gate.ps1 -Part P5)
2. S2-P6 C22부터

<!-- GENERATED:gates from book/gate-log.jsonl — 직접 수정 금지 -->
| 게이트 | 수준 | 대상 | 결과 | 시각 | 커밋 | 상태 변경 |
|---|---|---|---|---|---|---|
| G-0070 | turn |  | PASS | 2026-12-05 00:22:01 | 8cc8dd462d+ |  |
| G-0069 | chapter | C21 | PASS | 2026-12-05 00:21:42 | 8cc8dd462d+ | C21 coded→verified |
| G-0068 | turn |  | PASS | 2026-12-05 00:16:48 | 24e4bfe3fb+ |  |
| G-0067 | chapter | C20 | PASS | 2026-12-05 00:16:29 | 24e4bfe3fb+ | C20 coded→verified |
| G-0066 | turn |  | PASS | 2026-12-05 00:12:47 | 0baf382391+ |  |
| G-0065 | chapter | C19 | PASS | 2026-12-05 00:12:28 | 0baf382391+ | C19 coded→verified |
| G-0064 | turn |  | PASS | 2026-12-05 00:06:20 | a0601ed130+ |  |
| G-0063 | chapter | C18 | PASS | 2026-12-05 00:05:59 | a0601ed130+ | C18 coded→verified |
| G-0062 | chapter | C18 | FAIL | 2026-12-05 00:05:17 | a0601ed130+ |  |
| G-0061 | turn |  | PASS | 2026-12-05 00:00:23 | dd7c673bd7+ |  |
<!-- /GENERATED -->

<!-- GENERATED:last-check from tool gate record — 직접 수정 금지 -->
G-0070 turn  **PASS** (2026-12-05 00:22:01)

| 단계 | 결과 | 시간(초) |
|---|---|---|
| validate | PASS | 0.6 |
| render | PASS | 1.6 |
| scaffold | PASS | 1.5 |
| csharp | PASS | 1.4 |
| encoding | PASS | 0.4 |
| terms | PASS | 0.7 |
| sources | PASS | 0.4 |
| ledger | PASS | 1.3 |
| reference | PASS | 0.2 |
| gates | PASS | 0.4 |
| progress | PASS | 0.1 |
<!-- /GENERATED -->
