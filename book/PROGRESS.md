# PROGRESS

진행 SSOT입니다. 장 상태는 `ssot/curriculum.yaml`(게이트만 변경)에 있고 여기에는 작업 체크리스트만 둡니다.
완료 표시 `[x]`에는 PASS인 게이트 ID(`G-####`)가 있어야 합니다(D-011).

<!-- GENERATED:status from ssot/curriculum.yaml + book/gate-log.jsonl — 직접 수정 금지 -->
- 현재 단계: **3단계**
- 장 상태: planned 0, coded 0, verified 35, written 0 (전체 35)
- 마지막 게이트: G-0158 turn  **PASS** (2026-12-07 00:56:56)
<!-- /GENERATED -->

## 현재 초점

- 진행 중: 저장소 작업을 C# 한 언어로 옮깁니다(D-042). 3단계 본문보다 먼저 끝냅니다(C00이 실행 명령을 설명하므로).
  - 단계는 체크리스트 S2-91(C1)~S2-96(C6)입니다. C1(G-0144), C2(G-0147), C3(G-0155), C4는 끝났고 다음은 S2-95(C5)입니다.
  - 검증: C2, C3 동안 ps1과 C#을 나란히 돌려 명령 줄(`--dry-run`), 종료 코드, TRX 합계, 게이트 기록을 비교합니다. 마지막에 pwsh를 뺀 WSL에서 CI 전 단계를 돌립니다.
- 2단계 완료(G-0114, D-028 뒤 재실행 G-0122). 다음은 3단계(MD 본문)입니다.
  - Part 0~7: C00(G-0011, Part G-0012), C01~C04(G-0016, G-0020, G-0022, G-0024, Part G-0025), C05~C11(G-0027, G-0029, G-0031, G-0033, G-0035, G-0037, G-0040, Part G-0042), C12~C13(G-0044, G-0047, Part G-0049), C14~C17(G-0052, G-0054, G-0056, G-0058, Part G-0060), C18~C21(G-0063, G-0065, G-0067, G-0069, Part G-0071), C22~C26(G-0076, G-0078, G-0080, G-0082, G-0084, Part G-0086), C27~C29(G-0088, G-0093, G-0097, Part G-0099).
  - Part 8(C30~C34): C30(G-0101), C31(G-0103), C32(G-0105), C33(G-0109), C34(G-0111), Part G-0113. C29 갭 측정을 upstream 스크립트로 다시 검증(G-0107, D-026).
  - BR-053: 완화(D-025)를 되돌리고 선형 선택으로(D-028; C31 G-0116, C34 G-0117, Part 8 G-0118), 최악에도 선형으로(D-030: 퀵셀렉트 + BFPRT 예비 경로, 적대적 순서, 피벗 품질 속성; C31 G-0124, C34 G-0126, Part 8 G-0127).
  - 도구와 스크립트: 리뷰 대응(D-024), 판정 로직 단위 테스트(D-029 57개 → 106개, D-031 coverage, render, scaffold까지 142개), CI progress 검사 수정(얕은 클론, 고쳐 쓴 해시), test.ps1 -Capstone(D-032).
- 장을 시작할 때 curriculum 상태를 planned → coded로 손으로 바꿉니다(D-009). 게이트는 planned에서 verified로 건너뛰지 못합니다(G-0015).
- verified 장에만 걸리는 validate 규칙(D 유형 mutants 목록 등)은 장 게이트가 승격 전에 검사하지 못합니다. 장 게이트 전에 exercises, qa 항목을 모두 채웁니다(G-0017).
- Bash heredoc은 C# 문자열의 백슬래시 시퀀스를 바꿀 수 있습니다. 백슬래시가 있는 C# 파일은 Write 도구로 씁니다.
- 반례 단언은 정확한 축소 결과(값)보다 반례가 가진 성질(패치가 9, 거리 > int.MaxValue)을 검사합니다. 축소 결과는 반복 수와 시드에 따라 달라질 수 있습니다.
- 드문 입력(경계값, 극값)에 기대는 ShouldFail 시연은 놓칠 확률을 계산해 iter를 정합니다(목표: 1e-6 미만).
- D 유형 과제가 있는 장은 curriculum helpers에 MutantAssert가 있어야 합니다(D-020). C08, C11, C14에 추가했습니다.
- 사용자 정의 생성기의 Generate는 파생 타입으로 부르면 usage가 Gen<T>.Generate로 잡히지 않습니다. 기반 타입, 인터페이스 변수로 부릅니다(G-0039, G-0046). 새 장은 게이트 전에 이 점을 확인합니다.
- Check 정적 프로퍼티는 프로세스 전역입니다. 테스트에서 유효한 값으로 바꾸지 않고, 실행 횟수를 세어 기본값을 확인합니다. 환경변수 검증은 CsCheck를 격리된 AssemblyLoadContext에 올려 정적 생성자를 다시 돌립니다(C13-F2).
- SampleModelBased의 classify 표는 연산을 넘긴 순서대로 Op0, Op1…로 부릅니다(연산 이름이 아님). 연산 반환값은 실제 쪽에 기록하고 모델 연산에서 비교합니다(C14 RingProbe).
- 장 게이트 전에 `tool.ps1 csharp`와 `scaffold --verify`를 먼저 돌립니다(G-0051).
- SampleParallel 실패 메시지의 시드에는 스레드 배치가 없습니다. "On Threads: [0, 1]"을 "[0,1]"로 바꿔 시드 뒤에 붙이고 replay로 되풀이합니다. 경쟁 SUT는 Thread.Yield로 경쟁 창을 넓혀 검출을 안정시킵니다(C16).
- Check.Hash 기대값은 expected 없이 한 번 돌려 'Hash is N'으로 얻고 상수로 적습니다. 첫 차이 보고는 같은 memberName의 캐시 파일이 있을 때만 나옵니다(C18).
- Check.Equality의 필드, 경우 검사 실패는 Sample 실패로 감싸지므로 상세 메시지는 InnerException에 있습니다(C19).
- Faster 테스트는 차이가 큰 구현(O(n) 대 O(n²))끼리 비교하고 threads: 1과 NotInParallel("Faster")로 잡음을 줄입니다. 비슷한 구현은 raiseexception: false와 writeLine으로 결과 줄만 확인합니다(C20).
- Causal 영역 표시는 Sut가 CsCheck를 참조하지 않도록 호출 쪽 고리(Action<string, Action>)로 넣습니다. 동시 작업의 인과 효과는 Thread 둘로 만들어 스레드 풀 혼잡을 피합니다(C21).
- 축소는 더 작은 크기의 값을 무작위로 찾습니다. 반례가 최솟값까지 줄어든다고 단언하려면 그 값이 나올 확률로 iter를 정합니다(C11).
- 난수 시드를 Gen.Int 배열로 여러 개 만들면 특수값(0, -1 등)이 겹쳐 분포 검정이 깨집니다. 시드 하나로 Random을 만들어 이어 씁니다(C10).
- `gen.Single(조건)`은 값을 돌려주지 않고 찾은 시드를 예외로 알립니다. `Single(조건, 시드)`로 재생합니다.
- C01 교훈: Gen.Int의 극값은 약 64번에 1번이라 극값에서만 드러나는 버그는 기본 100회로 놓칠 수 있습니다. iter를 늘려 결정적으로 만듭니다.
- Spec 요구사항이 같은 단계에서 둘 이상 깨지면 CsCheck는 먼저 선언한 것을 보고합니다. Response는 계기의 다음 단계부터 세므로, 버그 경로에서 다른 요구사항보다 먼저 잡히기 쉽습니다(C23).
- 구현이 스스로 무작위로 고르면 Conform이 어긋납니다. 모델이 고른 결과(Transition.Arg)를 구현의 선택 함수에 넘겨 결정적으로 만듭니다(C25).
- Where 필터는 값 하나에 Check.WhereLimit(기본 100)번까지 시도하고 못 찾으면 "Failing Where max count"로 실패합니다. 한도 안에서 실패할 확률도 계산해 둡니다(C28).
- 안티패턴(AP-) 시연은 verified 장에서 문제 재현과 고친 버전을 각각 테스트로 둡니다(demos 2개 이상). 승격 뒤 테스트 이름을 바꾸면 ledger가 삭제로 봅니다. 기존 이름을 살립니다(G-0091, G-0092).
- 턴 게이트 결과를 확인한 뒤에만 커밋합니다. 명령을 한 줄로 이으면 FAIL이어도 커밋이 진행됩니다(G-0091).
- 파일을 백업에서 Copy-Item으로 되돌리면 옛 수정 시각이 따라와 MSBuild가 다시 빌드하지 않습니다. 되돌린 뒤 시각을 갱신하고 빌드합니다(G-0095).
- MutantAssert를 쓰는 장은 curriculum helpers에 등록하고 scaffold로 Common에 생성합니다(C29).
- capstone 장은 과제가 없고, 목표 태그 테스트와 규칙 태그([Property("Rule", "BR-###")]) 통과 테스트, 목표가 주장한 API 사용이 장 계약입니다. 테스트 클래스마다 [Property("Chapter", "C3x")]를 답니다(C30).
- 문자열을 정규화한 뒤 검사하면 'ı', 'ſ'처럼 ToUpperInvariant로 ASCII가 되는 문자가 통과합니다. 검사를 먼저 하고 정규화합니다(C31 Sku). Check.Hash에 decimal을 넣으면 1.0과 1.00의 비트가 달라 해시가 달라지므로 센트(long)로 바꿔 넣습니다.
- double은 유효 숫자 15자리까지만 되돌려 주므로, 금액을 double로 저장하는 실수는 16자리 이상 금액을 생성해야 드러납니다(C32 OrderGen.WideAmount).
- upstream 스크립트를 흉내 내지 말고 먼저 실제로 실행합니다. C29는 처음에 실행하지 않고 흉내 내 갭 셋을 놓쳤습니다(D-026). reference/ 안의 .cs 앱은 저장소 빌드 설정을 물려받으므로 밖으로 복사해 실행합니다.
- 명세 적합성 검사의 apply에서 후 상태에 허용되지 않는 동작을 모두 시도해 거절되는지 보면, 모델 안의 결함으로는 깰 수 없는 요구사항(가드가 구조로 지키는 것)도 구현 쪽에서 검증할 수 있습니다(C33).
- 뮤턴트 스윕에서 그 코드를 부르지 않는 테스트가 "잡았다"고 나오면 그 테스트가 드물게 실패한다는 신호입니다. 반복을 크게 늘려 반례를 찾습니다(C34, D-027). 스윕에서는 시간 측정 테스트를 exclude로 빼고, 메모리가 빠듯하면 --parallel을 낮춰 포그라운드로 돌립니다.
- 업무 규칙(BR)이 테스트와 어긋나면 규칙을 고치지 않습니다. 먼저 구현을 규칙에 맞출 수 있는지, 측정이 규칙을 가를 수 있는지 확인합니다. BR-053은 정렬을 선택으로 바꾸고 시간 대신 비교 횟수를 세어 "선형 이하"를 지켰습니다(D-028이 D-025 대체). 실행 시간 BigO는 n과 n log n을 가르지 못합니다.
- "선형"은 평균이 아니라 최악까지입니다(D-030). 무작위 입력은 평균만 봅니다. 최악은 적대적 비교자로 알고리즘이 가장 많이 비교하는 순서를 만들어 실제 입력으로 재현합니다. 공격은 특정 구현에 맞춘 것이라 보장 장치(BFPRT 피벗)를 빼도 못 알아채므로, 보장의 근거(피벗이 양쪽에 남기는 원소 수)를 속성으로 따로 확인하고 뮤턴트로 확인합니다.
- 테스트가 실패하면 상한을 올리거나 단언을 지워 통과시키지 않습니다(D-025에 이어 D-030에서 다시 지적받음). 주문 하나의 비용이 튀면 표본을 늘려 평균으로 판정하고, 고친 단언이 나쁜 구현을 여전히 떨어뜨리는지 뮤턴트로 확인합니다.
- PROGRESS에 적는 커밋은 원격에 올라간 해시여야 합니다. 히스토리를 고쳐 쓰면 옛 해시가 로컬에만 남아 CI에서 실패합니다(progress 검사는 이제 HEAD 히스토리 기준).
- 시간을 재는 테스트는 `Category("Timing")`을 붙입니다. test.ps1 전체 실행이 따로 하나씩 돌립니다(D-023).
- 도구 인자 해석 수정(D-019): contract --trx, status --min 값이 버려지던 문제. 장, 2단계 게이트가 이제 실제로 돕니다.

## 단계별 체크리스트

### 1단계 (사용자 승인)

- [x] S1-01 작업 공간: git, PLAN.md, PROGRESS.md, decisions.md, CLAUDE.md, gates.yaml (d351d84, G-0003)
- [x] S1-02 빌드 기반: global.json, Directory.*.props/targets, .editorconfig, labs 공통 설정, lab 템플릿 (d351d84, G-0003)
- [x] S1-03 도구 v1: snapshot, release-notes, usage, coverage, ssot, scaffold, render, terms, sources, gate, ledger, reference, check, selftest (d351d84, G-0003)
- [x] S1-04 SSOT 초기 작성: curriculum, glossary, sources, release-map, api-scope, exercises, qa, sut-catalog, practices, STYLE-GUIDE, README, business-rules (d351d84, G-0003)
- [x] S1-05 scaffold와 render: labs C00~C29, capstone 뼈대, 장 md, 부록, slnx, chapters.json (d351d84, G-0003)
- [x] S1-06 실행 스크립트 9종과 _common.ps1, 인코딩 정책(D-018) (d351d84, G-0003)
- [x] S1-07 스크립트 시나리오(PS 5.1, 7)와 실수 주입 검증 (d351d84, G-0003)
- [x] S1-08 계획 커버리지 100% (d351d84, G-0003)
- [x] S1-09 1단계 게이트(기준선 기록) (G-0003)
- [x] S1-10 2~4단계 시작 안내: book/GOAL-PROMPTS.md(/goal 문장과 실행 방법) (G-0003)

### 2단계 (코드 우선 구현)

- [x] S2-P1 Part 1(C01~C04) 장 게이트 verified와 Part 게이트 (G-0024, G-0025)
- [x] S2-P2 Part 2(C05~C11) (G-0027~G-0040, Part G-0042)
- [x] S2-P3 Part 3(C12~C13) (G-0044, G-0047, Part G-0049)
- [x] S2-P4 Part 4(C14~C17) (G-0052, G-0054, G-0056, G-0058, Part G-0060)
- [x] S2-P5 Part 5(C18~C21) (G-0063, G-0065, G-0067, G-0069, Part G-0071)
- [x] S2-P6 Part 6(C22~C26) (G-0076, G-0078, G-0080, G-0082, G-0084, Part G-0086)
- [x] S2-P7 Part 7(C27~C29) (G-0088, G-0093, G-0097, Part G-0099)
- [x] S2-P8 Part 8(C30~C34, OrderFlow) (G-0101, G-0103, G-0105, G-0109, G-0111, Part G-0113; D-028 뒤 G-0116, G-0117, Part G-0118; D-030 뒤 G-0124, G-0126, Part G-0127)
- [x] S2-P0 Part 0(C00) verified (G-0011, G-0012)
- [x] S2-99 2단계 게이트 (G-0114; D-028 뒤 재실행 G-0122)

### 2단계 후속 정비

작업 하나에 ID 하나를 둡니다. 주제마다 번호 대역을 나눕니다: 소개 문서 S2-4x, 진행 관리 S2-5x, 문체 S2-6x, upstream과 reference S2-7x, 게이트와 CI S2-8x, 저장소 작업 C# 이전 S2-9x.
G-0129~G-0144의 커밋 제목에는 이 작업들을 묶어 `S2-90`, `S2-99`로 적었습니다. 이후 커밋은 아래 ID를 `Task:` 트레일러에 적습니다.

#### 소개 문서
- [x] S2-41 README에 "AI가 테스트까지 쓰는데 왜 배워야 하나" 섹션(저장소의 목적을 AI 시대 관점에서) (G-0150)
- [x] S2-42 README AI 섹션을 전/후 비교로 다시 씀(에이전트에게 맡긴 속성과 개발자가 요구사항에서 정한 속성, 외부 자료 2건) (G-0152)
- [x] S2-43 README 본문 stop-slop(거리 두는 화자, 수동 표현, 근거 없는 "매번", 설정-반전 문장) (G-0153)
- [x] S2-44 README AI 섹션 용어: "사람"을 개발자로, 전/후를 "PBT를 맡김"과 "PBT 방향을 제시함"으로 (G-0156)

#### 진행 관리
- [x] S2-51 후속 정비를 작업별 ID로 나눔 (G-0146)

#### 문체
- [x] S2-61 SSOT 원천과 계획, 진행 문서 문체 정리(stop-slop) (G-0129)
- [x] S2-62 README 속성 테스트 예제 코드를 메서드 체인마다 줄바꿈 (G-0130)
- [x] S2-63 lab README 템플릿 문체, 폴더 표는 코드가 있는 폴더만 (G-0131)
- [x] S2-64 capstone 운영 절차와 회고 문서 문체 (G-0132)
- [x] S2-65 capstone 규칙서 문장 문체, 뜻을 담은 말은 지키고 검증 테스트와 대조 (G-0133)
- [x] S2-66 ssot 문서 문체와 STYLE-GUIDE 문체 규칙 (G-0134)
- [x] S2-67 PLAN 폴더 트리의 강조용 기호 제거, STYLE-GUIDE 장식 기호 규칙 (G-0139)
- [x] S2-68 render 템플릿 문체, 생성된 md의 줄표를 테스트로 막음 (D-039, G-0140)
- [x] S2-69 scripts 출력, 도움말 문구 (G-0141)

#### upstream과 reference
- [x] S2-71 upstream 기준 커밋을 SSOT에 기록하고 검사 (D-036, G-0135)
- [x] S2-72 upstream 갱신 자동화: 버전으로 nuspec 빌드 커밋을 찾아 reference/ 재구성 (D-037, G-0136)
- [x] S2-73 README upstream 줄 정리 (G-0137)
- [x] S2-74 upstream 폴더를 reference/CsCheck로, 기준선 해시는 소스 트리만 (D-038, G-0138)

#### 게이트와 CI
- [x] S2-81 턴 게이트에 ps1 구문 검사 추가 (D-040, G-0142)
- [x] S2-82 CI Windows와 Linux 매트릭스, 러너와 액션 버전 고정, Linux에서 드러난 시간 의존 테스트 수정 (D-041, G-0143)
- [x] S2-83 낡은 usage.json 갱신, 턴 게이트에 usage, coverage 신선도 검사와 `usage --refresh` (D-044, G-0151)
- [x] S2-84 CI Linux 잡의 pwsh 치우기가 /bin 심볼릭 링크 중복으로 실패하던 문제 (G-0158)

#### 저장소 작업 C# 이전 (D-042)
- [x] S2-91 C1 진입점 `tasks.cs`, 리뷰 결함 4개 수정, csharp와 encoding 범위 확장, 옵션 충돌 테스트 (G-0144)
- [x] S2-92 C2 build, test, exercise, list, clean, api, upstream update, check --full을 C#으로 이전, ps1과 dry-run 35건, 실제 실행 8건 비교 (G-0147)
- [x] S2-93 C3 gate를 C#으로 이전, ps1 구문 검사 단계를 "scripts 정책" 단계로 교체(D-045, G-0155)
- [x] S2-94 C4 pwsh 없는 CI(Linux에서 pwsh 부재를 확인), upstream restore, 실행 비트 테스트 (D-046, G-0157)
- [ ] S2-95 C5 lab 안 sweep.ps1 두 개를 파일 기반 앱으로
- [ ] S2-96 C6 ps1과 scripts/*.json 삭제, 문서와 C00-O1 갱신, 장 문서의 실행 명령 생성
- [x] S2-98 도구 소스를 주제 폴더 9개로 나누고 네임스페이스는 폴더, 파일 이름은 타입 이름에 맞춤(폴더 이름은 타입과 겹치지 않게) (G-0148)
- [x] S2-97 저장소 배치(솔루션, lab, 실무 예제, 도구 경로)를 ssot/layout.yaml로 옮기고 validate가 경로 형식과 존재를 검사(D-043, G-0149)

### 3단계 (MD 본문)

- [ ] S3-01 장 본문 C00~C34 written과 Part 게이트
- [ ] S3-02 부록 C, D 작성
- [ ] S3-99 3단계 게이트

### 4단계 (최종 검증)

- [ ] S4-01 README 완성과 지표 요약
- [ ] S4-99 4단계 게이트

## 막힌 점 / 결정 대기

- (없음)

## 다음 할 일

1. S2-92~S2-96 저장소 작업 C# 이전(D-042). C00 본문이 실행 명령을 설명하므로 3단계 전에 끝냅니다.
2. S3-01 장 본문 C00~C34 written과 Part 게이트(3단계 시작은 book/GOAL-PROMPTS.md)

<!-- GENERATED:gates from book/gate-log.jsonl — 직접 수정 금지 -->
| 게이트 | 수준 | 대상 | 결과 | 시각 | 커밋 | 상태 변경 |
|---|---|---|---|---|---|---|
| G-0158 | turn |  | PASS | 2026-12-07 00:56:56 | 1d6825eb32+ |  |
| G-0157 | turn |  | PASS | 2026-12-07 00:47:53 | 7d7d9e9232+ |  |
| G-0156 | turn |  | PASS | 2026-12-07 00:44:40 | b3da733b35+ |  |
| G-0155 | turn |  | PASS | 2026-12-07 00:43:37 | 9759331e50+ |  |
| G-0154 | chapter | C00 | FAIL | 2026-12-07 00:40:44 | 9759331e50+ |  |
| G-0153 | turn |  | PASS | 2026-12-07 00:33:19 | bc81c12e47+ |  |
| G-0152 | turn |  | PASS | 2026-12-07 00:30:38 | 0673f47c78+ |  |
| G-0151 | turn |  | PASS | 2026-12-07 00:26:52 | c981abe7f8+ |  |
| G-0150 | turn |  | PASS | 2026-12-07 00:14:05 | bff39fd4fc+ |  |
| G-0149 | turn |  | PASS | 2026-12-06 23:57:55 | d509b77a89+ |  |
<!-- /GENERATED -->

<!-- GENERATED:last-check from tool gate record — 직접 수정 금지 -->
G-0158 turn  **PASS** (2026-12-07 00:56:56)

| 단계 | 결과 | 시간(초) |
|---|---|---|
| validate | PASS | 0.6 |
| render | PASS | 4.0 |
| scaffold | PASS | 2.4 |
| csharp | PASS | 3.2 |
| encoding | PASS | 1.1 |
| scripts | PASS | 0.2 |
| terms | PASS | 0.8 |
| sources | PASS | 0.1 |
| ledger | PASS | 1.8 |
| usage-fresh | PASS | 0.7 |
| coverage-fresh | PASS | 0.1 |
| reference | PASS | 0.1 |
| gates | PASS | 0.1 |
| progress | PASS | 0.9 |
<!-- /GENERATED -->
