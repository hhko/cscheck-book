# 결정 로그 (ADR-lite)

형식: `## D-### 제목` 다음에 맥락, 결정, 결과를 적습니다. 기계가 읽는 줄은 `- removes: …`, `- skips: …`, `- gates-sha256: …`입니다.

## D-001 테스트 프레임워크는 TUnit(Microsoft.Testing.Platform)

- 날짜: 2026-12-04
- 맥락: upstream CsCheck 테스트가 TUnit을 씁니다.
- 결정: TUnit과 MTP를 씁니다. 목표, 과제, 문답 태그는 `[Property(key, value)]`로 답니다.
- 결과: C00 스파이크에서 `[Property]` 필터, `[Explicit]` 선택 규칙, 종료 코드 8, TRX의 Properties 기록을 확인했습니다.

## D-002 대상 프레임워크는 .NET 11(net11.0), 언어는 C# 15

- 날짜: 2026-12-04
- 맥락: CsCheck 5.0.2는 net10.0과 net11.0을 대상으로 합니다. .NET 11은 2026-11-10에 정식 출시되었고(SDK 11.0.100, STS), 사용자가 .NET 11, C# 15 기준을 요청했습니다(2026-12-04).
- 결정: 모든 lab, capstone, tools는 net11.0과 `LangVersion=15`입니다(Directory.Build.props, 다른 값이면 빌드 오류). global.json은 SDK 11.0.100(latestFeature)입니다. C# union 기반 Equality도 C19 lab에서 바로 다루며, 별도 net11 선택 프로젝트는 두지 않습니다. 계획 초안의 net10.0 기준과 `C19-equality.Net11`은 폐기합니다.
- 결과: api.txt 기준선과 usage는 net11.0 자산을 씁니다. EF Core Sqlite와 Mvc.Testing은 11.0.x입니다. .NET 11은 STS(지원 18개월)이므로 .NET 12 LTS 출시 후 재검토합니다.

## D-003 작성형 SSOT는 YAML, 스키마의 원천은 도구의 C# 모델

- 날짜: 2026-12-04
- 맥락: 사람과 에이전트가 함께 편집하므로 편집기가 그 자리에서 검증해야 합니다.
- 결정: YamlDotNet(엄격 역직렬화, snake_case)으로 읽고 `ssot schema`가 JsonSchemaExporter로 `ssot/schemas/*.schema.json`을 만듭니다.
- 결과: 모델 필드를 바꾸면 schema를 다시 만들고 커밋합니다.

## D-004 API 인벤토리는 PublicApiGenerator + Roslyn, 사용 분석은 컴파일 입력 파일

- 날짜: 2026-12-04
- 맥락: MSBuildWorkspace는 SDK, MSBuildLocator 버전에 민감합니다.
- 결정: `snapshot`은 PublicApiGenerator의 api.txt와 Roslyn manifest.json을 만듭니다. `usage`는 `Directory.Build.targets`가 빌드 때 쓰는 `obj/**/cscheckbook.compile.txt`(소스, 참조, 정의)로 CSharpCompilation을 직접 구성합니다.
- 결과: 빌드한 뒤에만 usage를 돌릴 수 있습니다. scripts/api.ps1이 순서를 지킵니다.

## D-005 용어 정책: property의 세 갈래와 참조 문법

- 날짜: 2026-12-04
- 맥락: "속성" 하나로 PBT의 property와 C#의 property, attribute를 함께 부르면 독자가 셋을 구별하지 못합니다.
- 결정: PBT의 property는 `t:property-pbt` 속성, C#의 property는 `t:property-csharp` 프로퍼티, attribute는 `t:attribute-csharp` 특성입니다. 본문은 용어를 `[[t:id]]`, 출처를 `[[src:id]]`로 참조합니다. 계획 5.4절의 굵은 글씨 미등록 검출은 쓰지 않습니다(오탐이 많음).
- 결과: `terms`가 금지 이형, 알 수 없는 `[[t:id]]`, `[[src:id]]`를 오류로 냅니다.

## D-006 장마다 자기완결 lab, 공통 헬퍼는 템플릿 복사본

- 날짜: 2026-12-04
- 맥락: 독자가 장 하나만 열어도 빌드하고 실행할 수 있어야 합니다.
- 결정: lab 사이 ProjectReference와 폴더 밖 Compile 항목을 금지합니다. 헬퍼 원본은 `ssot/templates/lab/Common/`이고 scaffold가 생성 표식을 달아 복사합니다. 앞 장의 코드가 필요하면 복사하고 머리 주석에 원본 장을 적습니다(예: C24의 명세 복사본).
- 결과: `scaffold --verify`가 강제합니다.

## D-007 실행 CLI는 PowerShell 스크립트

- 날짜: 2026-12-04
- 맥락: 사용자 PC는 Windows PowerShell 5.1과 PowerShell 7을 함께 씁니다.
- 결정: `scripts/*.ps1`은 두 버전 공통 문법, UTF-8 BOM, 주석 기반 도움말, `-DryRun`, 명령 출력을 지킵니다. 장 정보는 생성물 `scripts/chapters.json`에서만 읽습니다.

## D-008 최종 실무 예제는 레이어드 솔루션 OrderFlow

- 날짜: 2026-12-04
- 맥락: 실무 저장소의 프로젝트 분리와 테스트 유틸리티 프로젝트를 보여 주는 것이 학습 목표입니다.
- 결정: C30~C34는 `capstone/OrderFlow` 하나를 함께 쓰고, 테스트 클래스의 `[Property("Chapter", …)]`로 장을 나눕니다. 요구사항의 원천은 `capstone/OrderFlow/docs/business-rules.md`입니다.

## D-009 장 상태 변경 권한

- 날짜: 2026-12-04
- 맥락: 에이전트가 상태를 손으로 올리면 게이트를 통과하지 않은 장도 verified로 보입니다.
- 결정: planned, coded는 손으로 둘 수 있습니다. verified, written은 장 게이트 기록(gate-log)으로만 오르며, `ssot validate`가 상태와 게이트 기록을 대조합니다.

## D-010 테스트 원장 규칙

- 날짜: 2026-12-04
- 맥락: 테스트 삭제와 Skip은 실패를 숨기는 가장 쉬운 방법입니다.
- 결정: Skip은 상태와 상관없이 D-###의 `skips:`가 있어야 합니다. 삭제와 `[Explicit]` 추가 규칙은 verified 이상인 장에만 적용하고, 삭제는 `removes:`가 있어야 합니다.
- 결과: 아직 코드가 바뀌는 planned, coded 장은 자유롭게 정리할 수 있습니다.

## D-011 PROGRESS 완료 표시의 증거

- 날짜: 2026-12-04
- 맥락: 완료 표시만 하고 검증하지 않는 실수를 막아야 합니다.
- 결정: `[x]` 줄에는 PASS인 `G-####`가 있어야 합니다. 커밋 해시(`commit abc1234`)는 선택이며, 적으면 존재해야 합니다.

## D-012 용어 첫 등장 규칙은 작성된 장에만

- 날짜: 2026-12-04
- 맥락: 본문이 없는 장에 첫 등장 규칙을 적용하면 모든 장이 실패합니다.
- 결정: `terms --strict`(first_use 형식, `[[t:id]]` 링크, 순서)는 장 게이트의 written 승격과 3단계 이후에만 돌립니다.

## D-013 release-map 매핑 범위

- 날짜: 2026-12-04
- 맥락: 89개 버전, 419개 항목을 모두 큐레이션하는 것은 교재 목적에 비해 과합니다.
- 결정: 5.0.0, 5.0.1, 5.0.2 최종 릴리스 항목은 모두 매핑합니다(rc 항목 제외). 그 이전 항목은 부록 A의 연표에서 원문으로만 보여 줍니다. breaking, removed는 장이 있어야 합니다.

## D-014 API 커버리지 범위

- 날짜: 2026-12-04
- 맥락: 458개 패밀리 중 일부는 학습 대상이 아닙니다.
- 결정: `ssot/api-scope.yaml`로 제외합니다. 타입 패밀리(kinds: [type])는 멤버 사용으로 다루므로 제외하고(CsCheckException 예외), Gen* 생성기 타입의 생성자, Generate, 대리자, record, object 멤버, Stream 재정의, 내부 보조를 사유와 함께 뺍니다. net11 기준이므로 UnionFields<T>는 범위 안(C19)입니다.
- 결과: 1단계 계획 커버리지: 범위 내 패밀리 모두 장 목표에 매핑.

## D-015 출처 해시

- 날짜: 2026-12-04
- 맥락: upstream 파일이 버전업으로 바뀌면 인용이 어긋납니다.
- 결정: `sources.yaml`의 sha256은 정규화(CRLF→LF, 줄 끝 공백 제거)한 줄 범위 텍스트의 sha256 앞 16자입니다. lines가 없으면 파일 전체입니다. 메서드 출처는 symbol을 적어 `sources drift`가 새 줄 번호를 제안합니다.

## D-016 CsCheck 동작 확인 테스트 기준

- 날짜: 2026-12-04
- 맥락: README 예제 일부가 테스트와 어긋납니다.
- 결정: upstream 인용은 Tests/의 테스트 파일을 우선합니다. 문서 수치가 어긋나면 각주로 바로잡습니다.

## D-017 C# 15 문법 강제

- 날짜: 2026-12-04
- 맥락: 사용자가 모든 코드를 C# 15 최신 문법으로 쓰고, 옛 문법이 섞이지 않도록 명시적으로 강제할 것을 요청했습니다. C# 15 정식 기능(Learn "What's new in C# 15", 2026-11-19): 컬렉션 식 인자 `with(...)`, union 타입, closed 계층, 확장 인덱서, 레이블 break/continue, 구 런타임의 비가상 정적 인터페이스 멤버. 메모리 안전성만 preview입니다.
- 결정: 세 겹으로 강제합니다. (1) `LangVersion=15` 고정, preview 금지. (2) `.editorconfig`의 최신 문법 IDE 규칙을 `EnforceCodeStyleInBuild`와 TreatWarningsAsErrors로 빌드 오류로 만듭니다. (3) 분석기가 없는 C# 14, 15 규칙은 `tool csharp`(CB###)가 검사하고 턴 게이트에 포함합니다: CB000 C# 15 파싱 실패, CB001 goto, CB002 this 확장 메서드, CB003 컬렉션 생성자, CB004 타입 switch의 `_ => throw`, CB005 null 검사 뒤 대입, CB006 단일 프로퍼티 백킹 필드, CB100~104 프로젝트, pragma로 규칙 끄기.
- 결과: IDE0250, IDE0251(readonly struct)은 union 선언에 오탐을 내므로 suggestion으로 둡니다. 규칙 목록은 `ssot/STYLE-GUIDE.md`에 둡니다.

## D-018 인코딩과 줄 끝 정책

- 날짜: 2026-12-04
- 맥락: Windows PowerShell 5.1은 BOM 없는 UTF-8 스크립트를 ANSI(CP949)로 읽어 한글이 깨집니다. Git(.gitattributes)은 줄 끝만 바꾸고 BOM은 바이트 그대로 저장하므로, BOM이 지워지거나 다른 파일에 붙는 실수를 Git 설정만으로는 막을 수 없습니다.
- 결정: `*.ps1`은 UTF-8 BOM + CRLF, 그 밖의 텍스트는 UTF-8(BOM 없음) + LF입니다. 세 겹으로 강제합니다. (1) `.gitattributes`: `* text=auto eol=lf`, `*.ps1 text eol=crlf`로 줄 끝을 저장소에서 고정합니다. (2) `.editorconfig`: `charset = utf-8-bom`(ps1), `utf-8`과 `end_of_line`으로 편집기 저장 형식을 맞춥니다. (3) `tool encoding`: BOM 유무를 검사하고 턴 게이트와 `check`에 포함합니다.
- 결과: selftest에 "ps1 BOM 제거" 시나리오를 둡니다.

## D-019 도구 인자 해석 수정(--trx, --min)

- 날짜: 2026-12-04
- 맥락: `Args`가 값을 받는 옵션 목록에 `trx`와 `min`이 없어 `contract Cnn --trx <폴더>`와 `status --min verified`의 값이 버려졌습니다. `ssot/gates.yaml`의 장 게이트(contract)와 2단계 게이트(status)가 이 형식을 쓰므로, 두 게이트는 검사 내용과 무관하게 실패할 상태였습니다. 1단계 selftest는 이 두 단계를 거치지 않아 드러나지 않았습니다.
- 결정: `tools/CsCheckBook.Tools/Infrastructure.cs`의 값 옵션 목록에 `trx`, `min`을 더합니다. 검사 기준은 바꾸지 않습니다(게이트 정의 해시 불변). `tools/CsCheckBook.Tools.Tests/ArgsTests.cs`에 회귀 테스트를 둡니다.
- 결과: 도구가 `a.Get("…")`으로 읽는 옵션은 모두 값 옵션 목록에 있습니다.

## D-020 C08에 MutantAssert 헬퍼 추가

- 날짜: 2026-12-04
- 맥락: C08-E3은 D 유형(속성 강도) 과제라 정답이 `MutantAssert`로 검증해야 하는데(장 계약), `curriculum.yaml`의 C08 `helpers`가 비어 있어 lab에 헬퍼가 생성되지 않았습니다.
- 결정: C08의 `helpers`에 `MutantAssert`를 넣고 `tool scaffold`로 `Common/MutantAssert.cs`를 생성합니다. 헬퍼 원본(`ssot/templates/lab/Common/`)과 계약 규칙은 바꾸지 않습니다.
- 결과: D 유형 과제가 있는 장은 `helpers`에 `MutantAssert`가 있어야 합니다. 이후 장도 시작할 때 확인합니다.

## D-021 Part 번호를 숫자로, README 버전을 생성 블록으로

- 날짜: 2026-12-05
- 맥락: Part 번호에 로마 숫자(Part II 등)를 써 읽기 불편했습니다. 루트 README는 SDK와 패키지 버전을 "global.json에 적힌 버전", "Directory.Packages.props 한 곳에서 정합니다"처럼 간접적으로만 말했습니다(사용자 요청).
- 결정: `ssot/curriculum.yaml`의 Part 제목을 `Part 1.`~`Part 8.`로 바꾸고 생성물을 다시 만듭니다. 손으로 쓴 문서(PLAN, PROGRESS, GOAL-PROMPTS, README)의 Part 표기도 숫자로 바꿉니다. 루트 README에 생성 블록 `parts`(curriculum에서 Part 표)와 `versions`(global.json의 SDK 버전과 rollForward, Directory.Packages.props에서 실제로 참조하는 패키지와 버전)를 두고 `tool render`가 채웁니다.
- 결과: README의 버전은 원본 파일이 바뀌면 render로 따라가고, `render --verify`(턴 게이트)가 어긋남을 잡습니다. 버전 사실의 주인은 여전히 global.json과 Directory.Packages.props입니다.

## D-022 가운뎃점 "·"을 쉼표로 일괄 교체

- 날짜: 2026-12-05
- 맥락: 사용자가 "·"로 항목을 잇는 표기를 AI 글투(slop)로 보고, `ssot/gates.yaml`까지 포함해 모두 바꾸라고 요청했습니다.
- 결정: `reference/`와 `book/gate-log.jsonl`을 뺀 저장소 전체(SSOT, 본문, 생성물, lab 코드와 주석, 도구 문자열, 스크립트, CLAUDE.md)에서 "·"과 앞뒤 공백을 ", "로 바꿉니다. YAML 흐름 표기(`{ … }`) 안에 따옴표 없이 쓴 값은 쉼표가 키 구분자가 되므로 따옴표로 감쌉니다(gates.yaml의 description). 바꾸기 전후 YAML 구조가 같은지 확인했습니다. gate-log.jsonl은 지난 게이트의 기록이라 고치지 않습니다. `ssot/gates.yaml`은 설명 문자열과 주석만 바뀌고 단계, 명령, 인자는 그대로입니다.
- gates-sha256: 3ce90c35d501ed98
- 결과: 새로 쓰는 글도 "·" 대신 쉼표로 나열합니다.

## D-023 시간을 재는 테스트는 전체 실행에서 따로, 하나씩 돌린다

- 날짜: 2026-12-05
- 맥락: `test.ps1`(전체)은 `dotnet test --solution`으로 lab 모듈을 동시에 돌립니다. CPU가 넘치는 동안 C20 Faster, C21 BigO와 Causal 측정에 스케줄링 지연이 섞여 실행마다 다른 테스트가 실패했습니다(같은 함수끼리 sigma 6 도달, Quadratic이 Quartic으로 판정, Causal Time%가 0.1). 장 단위 실행에서는 통과합니다.
- 결정: 시간을 재는 테스트 클래스와 메서드에 `[Category("Timing")]`을 붙입니다. `test.ps1`은 필터 없이 전체를 돌릴 때 `[Category!=Timing]`을 먼저 병렬로 돌리고, `[Category=Timing]`을 `--max-parallel-test-modules 1 --maximum-parallel-tests 1`로 따로 돌립니다. 테스트의 단언과 속성은 바꾸지 않습니다. 합계는 두 실행의 TRX를 더합니다.
- C21 Causal 예제는 측정할 작업을 스케줄링 지연(약 15ms)보다 길게(긴 작업 20ms, 짧은 작업 2ms) 두고, 한 번 잰 프로파일을 클래스 안 테스트가 함께 씁니다.
- 결과: 새로 시간을 재는 테스트를 쓰면 `Category("Timing")`을 붙입니다.

## D-024 도구 테스트와 selftest를 Part, 단계 게이트에서도 돌린다

- 날짜: 2026-12-05
- 맥락: 도구 테스트 프로젝트를 독립 에이전트가 리뷰했습니다(사용자 요청). `tools-tests`와 `selftest`가 stage-1 게이트에만 있어 1단계 뒤 도구가 세 번 바뀌는 동안 아무 게이트도 이를 돌리지 않았습니다. 그동안 selftest는 FAIL 상태였습니다(준비 단계가 "C00만 verified"를 가정했고, 생성 블록이 생긴 루트 README.md를 복사하지 않음). progress 검사의 작업 ID 정규식은 `S2-P0`~`S2-P8` 줄을 보지 못했고, 커밋 표기 `(cd139f5, G-0003)`도 확인하지 않았습니다. 해시, 인코딩 전체 검사, 인자 해석, 일부 lint 분기는 테스트가 없어 리뷰어가 도구 코드에 넣은 변이 6개가 모두 살아남았습니다.
- 결정:
  - `ssot/gates.yaml`의 part, stage-2, stage-3, stage-4 단계에 `tools-tests`(test.ps1 -Tools)와 `selftest`를 더합니다. 검사를 더하기만 하고 빼거나 약하게 하지 않습니다.
  - selftest 준비 단계는 C00 밖의 장을 planned로 되돌리고 README.md도 복사해, 실제 저장소가 어느 단계에 있든 같은 출발점에서 시작합니다.
  - progress 검사는 `S\d-(\d{2}|P\d)` 작업 ID와 괄호 첫머리의 커밋 해시도 봅니다. 줄 검사(`ProgressLines`)를 파일, git에서 떼어 테스트합니다.
  - CB103은 `<TargetFrameworks>`(복수형)도 잡습니다.
  - 알려진 SHA-256 값, 인코딩 전체 검사(임시 루트), gates.json의 모든 `--키 값` 쌍, 정상 코드 오탐 방지, CB003, CB005, CB104 분기, 오류 내용 단언 테스트를 더합니다(26개 → 57개). 변이 4개(해시 상수, chapter 옵션 제거, BOM 금지 끄기, SuppressMessage 검사 끄기)를 넣어 모두 잡히는 것을 확인했습니다.
- gates-sha256: 9b8d3495365cbf86
- 남은 일: 게이트 기록(Record), 승격과 강등, Validate 규칙 대부분, ledger, contract는 여전히 단위 테스트가 없고 selftest가 일부만 덮습니다. `Repo.Root`가 전역이라 임시 루트 테스트는 `NotInParallel("Repo.Root")`로 묶습니다.
- 결과: 도구를 바꾼 턴은 Part 게이트 전에 `test.ps1 -Tools`와 `tool selftest`를 먼저 돌려 봅니다.

## D-025 BR-053을 "선형 로그(n log n) 이하"로 고친다 (D-028이 대체)

- 날짜: 2026-12-05
- 맥락: 규칙서 BR-053은 "가격 계산 시간은 선형 이하로 늘어난다"였습니다. 할인 배분(BR-012, BR-013)은 남은 센트를 나머지가 큰 라인부터 주려고 라인을 정렬하므로 n log n입니다. CsCheck의 `Check.BigO`는 Linear와 Linearithmic을 구분하므로, 원래 문장대로 단언하면 측정 잡음에 따라 실패하거나 사실과 다른 규칙을 검증하게 됩니다.
- 결정: BR-053 문장을 "주문 라인 수에 대한 가격 계산 시간은 선형 로그(n log n) 이하로 늘어난다."로 고칩니다. 테스트는 BigO 결과가 Quadratic, Cubic이 아님을 단언하고, 이전 O(n²) 배분과 Faster로 비교합니다.
- 결과: 규칙서와 테스트가 같은 보장을 말합니다. 실무에서도 규칙이 구현할 수 없는 약속이면 구현을 억지로 맞추지 않고 규칙을 고치고 근거를 남깁니다.

## D-026 C29 갭 측정은 upstream 스크립트를 실제로 실행해 기록한다

- 날짜: 2026-12-05
- 맥락: C29-O2는 "uncovered, candidates, mutants 스크립트로 테스트 갭을 측정하고 결과를 기록합니다"인데, 처음 구현(G-0097)은 스크립트를 실행하지 않고 하위 클래스 뮤턴트로 흉내만 냈습니다. 실제로 돌려 보니 장애가 셋 있었습니다. (1) `reference/` 안의 스크립트는 저장소의 Directory.Build.props(C# 15 고정 검사)를 물려받아 빌드되지 않습니다. (2) lab은 SUT와 테스트가 한 어셈블리인데 커버리지 엔진은 기본값으로 테스트 어셈블리를 빼서 0줄로 잽니다. (3) mutants.cs는 "mutant is in the test project"로 거부하고, 테스트가 참조하는 라이브러리만 바꿉니다. lab에 프로젝트 참조를 두는 것은 scaffold --verify가 금지합니다(CLAUDE.md 6.2).
- 결정: 검사 도구를 완화하지 않고, `labs/C29-ai-and-test-gaps/Gaps/sweep.ps1`이 저장소 밖 작업 폴더에 SUT 라이브러리(GapLib)와 테스트 프로젝트(GapLib.Tests)를 만들어 Sut/GapTarget.cs, Examples/GapSuites.cs를 복사하고 upstream 스크립트 세 개를 실제로 실행합니다. 스펙(`Gaps/mutants.json`)은 candidates.cs 후보 27개와 손으로 쓴 find/replace 뮤턴트 4개이고, 기존 예제 묶음과 속성 묶음을 따로 스윕해 `Gaps/results.json`에 기록합니다. 스윕은 NuGet 접근과 몇 분이 필요해 게이트에서 돌리지 않고, `RecordedSweepExamples`가 기록과 하위 클래스 뮤턴트의 판정이 같은지 확인합니다.
- 결과: 실제 스윕은 흉내 낸 표보다 갭을 셋 더 찾았습니다(주말까지 세기, 거꾸로 된 구간과 같은 날의 무한 재귀). 속성 묶음에서는 31개 모두 잡힙니다. 하위 클래스 뮤턴트는 실제 스윕의 일부를 빠르게 재현하는 용도로 남깁니다.

## D-027 C31 배분 단조성 단언을 "금액이 더 크면 몫이 작지 않다"로 바로잡는다

- 날짜: 2026-12-05
- 맥락: C34 뮤턴트 스윕(capstone/OrderFlow/mutation/sweep.ps1)에서 `Quote`를 부르지 않는 `AllocationTests.Allocation_sums_to_the_discount_and_follows_line_amounts`가 `Quote.boundary4` 뮤턴트를 "잡았다"고 나왔습니다. 이 테스트가 가끔 실패한다는 신호였고, `CsCheck_Iter=200000`으로 반례를 찾았습니다(금액 0.08원 라인 둘, 남은 1센트). 테스트의 단조성 조건은 금액이 같은 라인의 몫도 같기를 요구했는데, 남은 센트는 한 라인만 받으므로 합계 보존과 함께 만족할 수 없습니다. 구현은 BR-012와 문서화한 동점 정책대로 동작했습니다.
- 결정: 단조성 단언을 "p의 금액이 q보다 크면 p의 몫은 q보다 작지 않다"로 고칩니다. 금액이 같은 라인 사이의 순서는 C34 `PricingGapTests.Tie_break_policy_is_pinned`가 예제로 고정합니다. 실패를 숨기려는 약화가 아니라 불가능한 요구를 바로잡는 것이며, 이 기록으로 남깁니다.
- 결과: 같은 테스트가 20만 번 반복에서 통과합니다. 드물게만 실패하는 속성은 뮤턴트 스윕의 "엉뚱한 테스트가 잡음"으로 드러날 수 있으므로, 그런 판정은 반복을 늘려 확인합니다.

## D-028 BR-053을 "선형 이하"로 되돌리고 구현을 선형으로 고친다 (D-025 대체, 최악 보장은 D-030)

- 날짜: 2026-12-05
- 맥락: D-025는 테스트를 통과시키려고 업무 규칙 BR-053("가격 계산 시간은 선형 이하")을 "n log n 이하"로 완화했고, 테스트는 그보다 약한 "이차가 아니다"만 단언했습니다. 규칙을 구현에 맞춘 것이며, 실패한 속성을 약화하지 않는다는 원칙에 어긋납니다. 원인은 두 가지입니다. (1) 선형을 넘는 단계는 남은 센트를 받을 라인을 고르는 정렬뿐인데, 필요한 것은 상위 몇 개의 집합이라 정렬이 필요 없습니다. (2) 실행 시간으로는 n과 n log n을 가를 수 없습니다. 실측(BigO 10회): 1k~8k에서 선택 구현 Linear 5, Linearithmic 5, 정렬 구현 Linear 8, Linearithmic 2. 1k~64k에서 선택 Linear 8, Linearithmic 2, 정렬 Linear 10. decimal 나눗셈 같은 선형 작업이 시간을 차지해 log 인자가 잡음에 묻힙니다. 정확한 비교 횟수에 BigO를 써도 점 네 개로는 15번 중 1번 정렬을 Linear로 판정했습니다.
- 결정: 규칙서 BR-053을 원래 문장으로 되돌립니다. `Pricing.Allocate`는 정렬 대신 퀵셀렉트(세 점 중앙값 피벗, 평균 선형)로 남은 센트 대상 라인을 고르고, 동점 정책은 라인 위치까지 넣은 전순서로 그대로 지킵니다. BR-053 테스트(`Domain.AllocationWorkTests`)는 시간이 아니라 선형을 넘을 수 있는 유일한 단계의 비용(라인끼리 비교한 횟수)을 세어 "라인당 8번 이하"를 단언합니다. 선택은 평균 약 2번(2만 표본 최대 4.5), 정렬은 4,000라인에서 12번을 넘고 라인 수와 함께 늘어나며, 이 대조군과 정렬 오라클과의 결과 일치도 테스트로 둡니다. 시간을 재는 BigO 테스트는 이전 O(n²) 회귀를 막는 용도로 이름을 사실대로 바꿉니다.
- 결과: 규칙은 원래 약속을 지키고, 테스트는 부하에 흔들리지 않는 셈으로 n log n을 걸러 냅니다. 규칙이 구현과 어긋나면 먼저 구현을 고칠 수 있는지, 측정이 규칙을 가를 수 있는지를 확인하고, 규칙을 바꾸는 것은 사용자의 결정으로 남깁니다.
- removes: OrderFlow.Tests.Performance.PricingPerformanceTests.Pricing_grows_no_faster_than_n_log_n

## D-029 게이트 판정 로직을 떼어 단위 테스트한다 (D-024 남은 일)

- 날짜: 2026-12-05
- 맥락: D-024는 게이트 기록(Record), 승격과 강등, Validate 규칙 대부분, ledger, contract에 단위 테스트가 없다고 남겼습니다. 이 판정은 파일, git, 전역 `Repo.Root`와 엉켜 있어 selftest(실수 주입 21건)만 그 일부를 덮었습니다.
- 결정:
  - 판정을 입출력 없는 함수로 뗍니다(동작과 메시지는 그대로): `GateCommands.Decide`(결과, 한 단계 승격, 회귀 강등, 테스트 합계, 기준선), `WithStatus`(curriculum status 줄), `LedgerDiff`(원장 비교), `PassedResults`, `RequireTagged`, `RequireBacked`(TRX 계약 판정).
  - 테스트를 더합니다(57개 → 106개): 게이트 판정, 상태 줄, 원장, TRX 읽기와 계약, Validate 규칙 28개. Validate는 실제 SSOT가 통과하는지 본 뒤 필드 하나를 메모리에서 망가뜨려 그 오류가 나는지 보는 변이 방식이며 `NotInParallel("Repo.Root")`로 묶습니다.
  - 테스트가 찾은 결함을 고칩니다: 장 ID가 중복되면 validate가 "ID 중복"을 보고하기 전에 사전 생성에서 예외로 멈췄습니다.
- 결과: 도구 코드에 변이 8개(승격 건너뛰기 허용, coded 강등, removes 무시, 원장 키에서 프로젝트 제외, 실패 결과 무시, 뒷받침 태그 확인 끔, 다음 장 status 수정, 결정 순서 검사 끔)를 넣어 모두 잡히는 것을 확인했습니다. 남은 일: 커버리지(coverage), 렌더(render), scaffold의 판정은 여전히 selftest와 verify 검사만 덮습니다(D-031이 마무리).

## D-030 BR-053의 "선형 이하"를 최악에도 보장한다 (D-028 보강)

- 날짜: 2026-12-05
- 맥락: D-028의 퀵셀렉트(구간 가운데 피벗)는 평균만 선형이고 최악은 이차입니다. 사용자가 "평균만 지키는 것은 회피"라고 지적했습니다. 최악은 실제로 만들 수 있습니다: 금액이 모두 같은 주문은 나머지와 금액이 같아 순서가 SKU로만 정해지고, SKU는 자유로운 8자리라 어떤 순서든 만들 수 있습니다. McIlroy의 적대적 비교자로 찾은 순서에서 이전 선택은 라인당 비교가 500라인 187.7, 2,000라인 750.2로 라인 수에 비례해 늘었습니다(이차). 무작위 입력만 보던 테스트는 이를 볼 수 없었습니다.
- 결정:
  - 선택을 `OrderFlow.Domain.Selection`으로 떼고 최악 선형으로 바꿉니다. 퀵셀렉트로 시작하되 나누는 비교가 4n을 넘으면 나머지를 중앙값의 중앙값(BFPRT) 피벗으로 고릅니다. BFPRT는 구간을 매번 7/10 이하로 줄여 T(n) ≤ 3n + T(n/5) + T(7n/10) = 30n이고, 퀵셀렉트 단계는 예산을 넘기 직전에 한 번 더 나눌 수 있어 5n 미만이므로 전체는 35n 남짓입니다(처음 34n으로 적었다가 이 한 번을 빠뜨린 것을 고침).
  - BR-053 테스트는 평균과 최악을 둘 다 봅니다. 무작위 주문은 라인당 35번 이하(평균 약 2, 4만 표본 최대 9.3)이고, 적대적 비교자가 선택 자체를 공격해 찾은 최악 순서를 SKU로 만든 실제 주문에서 `Allocate`의 비교 수가 공격 때와 정확히 같고(최악을 재현) 라인당 35번 이하(실측 12 안팎)이며 결과도 맞습니다. 같은 공격에서 이전 선택은 이차가 되는 대조군을 둡니다.
  - 무작위 주문 한 건에 거는 상한은 D-028의 "라인당 8번"(가운데 피벗 시절 실측값) 대신 알고리즘이 증명하는 35n으로 둡니다. 예비 경로를 넣은 뒤 무작위 주문도 가끔 BFPRT로 넘어가 8을 넘었습니다(4만 표본 중 6개, 최대 9.3; 크기 16,000에서 10.1).
  - 단언 약화와 복원(사용자 지적): 처음에는 상한을 35로 올리면서, 20번 중 1번 실패한 정렬 대조 단언("정렬이 선택보다 3배 넘게 비교")을 지웠습니다. 실패 원인은 주문 하나라 생긴 잡음(선택이 BFPRT로 넘어간 주문)이었으므로 지울 일이 아니었고, 상한 35로는 정렬(4,000라인 13번)도 통과해 무작위 주문 테스트가 정렬을 가르지 못하게 되었습니다. 두 가지를 평균으로 복원합니다: 크기(4k, 16k, 64k)마다 주문 5개 평균으로 지금 구현이 라인당 6번 미만, 정렬이 선택의 3배 초과, 정렬이 4k→64k에서 2 넘게 늘어남. 근거: 40번 실측에서 선택 평균 1.5~3.9, 정렬 12.7~18.1, 비 최소 3.95. 20번 반복해 모두 통과했고, `Allocate`를 정렬로 되돌린 뮤턴트를 이 테스트가 잡습니다. 같은 실수(D-025)를 되풀이한 것이라 기록해 둡니다.
  - 첫 스윕에서 예비 경로의 핵심 단계(묶음 정렬, 중앙값들의 중앙값 선택)를 빼도 테스트가 통과했습니다(사용자도 같은 점을 지적). 결과 테스트는 피벗이 나빠도 결과가 맞아 통과하고, 적대적 순서는 원래 알고리즘에 맞춘 공격이라 바뀐 피벗 규칙에서는 최악이 아니기 때문입니다. 그래서 보장의 부품을 직접 확인합니다.
    - `Median_of_medians_leaves_enough_on_each_side`(BR-053): 5g개 임의 값에서 `Selection.MedianOfMedians`(공개)가 고른 피벗 앞에 3⌈g/2⌉ - 1개, 뒤에 3(⌊g/2⌋ + 1) - 1개 이상이 남습니다. 이 하한이 구간을 7/10 남짓으로 줄이는 근거이고, 그 위에서 30n이 성립합니다.
    - `Random_orders_finish_on_the_quick_path`: 무작위 순서 100개(2,000라인)의 평균 비교가 라인당 5번 미만입니다(실측 3.1; 처음부터 BFPRT면 7.2~7.8).
    - `Nothing_to_choose_costs_no_comparisons`: 0개, 전부, 범위 밖 개수는 비교하지 않고 순서도 그대로입니다. `Allocate`의 `left > 0` 검사는 이것과 겹쳐 지웠습니다.
  - 확인: 묶음 정렬 생략, 정렬 인자 뒤바꿈, 중앙값 선택 생략, 중앙값 구간 뒤집힘, 묶음 최솟값을 중앙값으로, 예비 경로 전체 제거, 항상 BFPRT, 처음부터 보장 모드, 0개 검사 빠짐, 전부 검사 빠짐 10개를 직접 넣어 모두 실패하는 것을 확인했습니다.
- 결과: 평균만이 아니라 어떤 주문에서도 선형입니다. 성능 규칙은 무작위 입력만으로 검증하지 않고, 알고리즘을 공격하는 입력(적대적 비교자)으로 최악을 재현하고, 최악 보장의 근거(피벗 품질)를 속성으로 따로 확인합니다. 공격 입력은 특정 구현에 맞춘 것이라, 그것만으로는 보장 장치를 빼도 알아채지 못합니다.

## D-031 coverage, render, scaffold 판정을 떼어 단위 테스트한다 (D-029 남은 일)

- 날짜: 2026-12-05
- 맥락: D-029 뒤에도 커버리지 판정, 생성 블록 치환과 PROGRESS 표, scaffold의 재생성 판단과 lab 규칙은 실제 저장소에 돌리는 selftest, verify로만 확인했습니다. 실제 저장소가 통과하면 규칙이 꺼져 있어도 알 수 없습니다.
- 결정:
  - 판정을 파일에서 뗍니다(동작과 메시지는 그대로): `CoverageCommand.Evaluate`(매니페스트, 사용 기록을 인자로), `RenderCommand.ParseBusinessRules`, `ProgressStatus`, `ProgressGates`, `TestStrategy`, `ScaffoldCommand.Changed`(지금 파일 내용을 함수로), `ProjectRules`, `FileRules`, `TestRules`.
  - 메모리에서 만든 SSOT(`SsotFixture`)로 테스트를 더합니다(106개 → 142개): 제외 규칙(패밀리 우선, 종류, 예외, 먼저 맞은 규칙), 멤버에서 타입으로 번지는 계획과 사용, check 모드별 오류(verified 이상 장만 주장 확인), 블록 치환(모르는 블록, CRLF, 멱등), 현재 단계, 게이트 표, 규칙서 파싱, 테스트 전략 표, 재생성 판단(뼈대는 한 번만, 줄바꿈 차이 무시), lab 프로젝트와 파일 규칙, 태그와 과제 짝 규칙. 실제 저장소의 scaffold verify와 계획도 봅니다.
  - 테스트가 찾은 결함을 고칩니다: Sut에서 `using TUnit.Core;` 하나가 using 오류와 한정 이름 오류로 두 번 보고되었습니다. using 안과 중첩된 안쪽 한정 이름은 세지 않습니다.
- 결과: 도구 코드에 변이 20개(제외 예외와 종류 무시, 뒤 규칙의 사유 덮어쓰기, 타입으로 번지지 않음, coded 장 주장 오류, 모드 뒤바뀜, 모르는 블록 미보고, 3단계 무시, 게이트 표 순서, dirty 표시, 규칙 ID 자리수, 이스케이프, 뼈대 덮어쓰기, 줄바꿈 재작성, ProjectReference 허용, 네임스페이스 접두어, Sut 규칙 끔, Slow Explicit, 과제 짝 메서드 이름, solution FQN)를 넣어 모두 잡히는 것을 확인했습니다.

## D-032 test.ps1에 -Capstone을 더하고 capstone 시간 측정 테스트에 Timing 분류를 붙인다

- 날짜: 2026-12-05
- 맥락: `build.ps1`에는 `-Capstone`이 있는데 `test.ps1`에는 없어, capstone 전체 테스트를 돌리려면 장 게이트나 `dotnet test`를 직접 써야 했습니다(사용자 지적). 새 스위치로 처음 돌리자 `PricingPerformanceTests`의 BigO 단언이 OrderFlow.Learning 모듈과 동시에 돌며 한 번 실패했습니다. 이 클래스는 `NotInParallel("Timing")`만 있고 D-023의 `[Category("Timing")]`이 빠져 있어, 전체 실행이 측정 테스트를 따로 돌리지 못했습니다.
- 결정:
  - `test.ps1 -Capstone`: capstone 솔루션을 한 번에 돌립니다. 전체 실행처럼 `[Category!=Timing]`을 먼저 병렬로, `[Category=Timing]`을 뒤에 하나씩 돌립니다. `-Slow`와 함께 쓰면 Slow만 돌리고, `-Kind`(lab 폴더 종류)는 거부합니다. 장별 실행은 그대로 `-Chapter C30~C34`입니다.
  - `PricingPerformanceTests`에 `[Category("Timing")]`을 붙입니다(D-023 누락 보완). 측정 단언과 반복 수는 바꾸지 않습니다.
  - 명령표(CLAUDE.md, README)에 `-Part`, `-Capstone`, `-Tools`를 적습니다.
- 결과: `test.ps1 -Capstone`이 154개(측정 4개는 따로)를 통과합니다. PowerShell 5.1과 7에서 `-DryRun`으로 명령을 확인했습니다.

## D-033 lab README의 폴더 표는 그 lab에 코드가 있는 폴더만 적는다

- 날짜: 2026-12-05
- 맥락: lab README(생성물)는 모든 lab에 Sut, Common, Examples, Facts, Exercises, Solutions, Specs 7개 폴더를 똑같이 나열했습니다. 실제로는 C00에 Sut가 없고, Facts는 일부 장에만 있으며, Part 6(C22~C26)에는 Examples 대신 Specs가 있습니다. stop-slop 정리에서 막연한 나열로 걸렸습니다.
- 결정:
  - `RenderCommand.LabReadme`가 폴더마다 `.cs` 파일이 있을 때만 표에 적습니다. 빈 폴더는 git에 올라가지 않아 로컬과 CI의 `render --verify`가 어긋날 수 있으므로 폴더 존재가 아니라 `.cs` 파일로 판단합니다.
  - 제목의 줄표를 빼고(`# Cnn 실습 프로젝트: 제목`), 표 설명을 합니다체로 맞추고 구체화합니다(예: 과제 스텁은 구현 전에는 실패). 첫 줄의 생성 표식(`— 직접 수정 금지`)은 모든 생성물이 공유하는 기계 표식이라 그대로 둡니다.
- 결과: 30개 README의 폴더 목록이 git에 올라간 코드와 일치하는 것을 대조했습니다.

## D-034 규칙서 문장 다듬기(stop-slop): 행위자를 세우고 모호한 곳을 바로잡는다

- 날짜: 2026-12-05
- 맥락: capstone 문서에 stop-slop을 적용하면서, 처음에는 규칙서(`docs/business-rules.md`)를 Spec 인용과 맞아야 한다는 이유로 건너뛰었습니다. 규칙서가 원천이므로 원천을 고치고 인용 쪽을 맞추는 것이 순서입니다(사용자 지적).
- 결정(규칙의 뜻은 유지하고 표현만 고침, 해라체 규칙 형식 유지):
  - BR-014 "소수 둘째 자리에서 반올림"은 첫째 자리로 반올림한다는 뜻으로도 읽혀 "둘째 자리까지"로 고쳤습니다. 코드(`decimal.Round(x, 2, ToEven)`)와 같은 뜻입니다. `Pricing.Tax` 주석도 같이 고쳤습니다.
  - BR-022 "하나씩 처리한 결과와 같아야 한다"를 "같은 요청을 어떤 순서로 하나씩 처리한 결과와 같다"로 고쳤습니다. `SampleParallel`이 확인하는 선형화 가능성을 그대로 적은 것입니다.
  - BR-050, BR-051의 "요청이 돌려준다"(무생물 행위자)와 BR-052의 수동형을 API가 주어인 문장으로 고쳤습니다.
  - BR-031은 처음에 "동시에 들어온 조회는 저장소를 한 번만 호출한다"로 고쳤다가, 조회마다 한 번이라는 뜻으로도 읽혀(그러면 늘 참인 규칙) "조회가 여러 개여도 저장소 호출은 모두 합쳐 한 번이다"로 다시 고쳤습니다. 테스트가 확인하는 것은 n개 조회 전체에서 `store.Finds == 1`입니다.
  - BR-053에 "최악의 경우에도"를 넣었습니다. D-030 이후 구현과 테스트(`Allocation_stays_linear_on_the_worst_order`)가 이미 지키는 보장을 문장에 적은 것이라 규칙을 강화한 쪽이며 약화가 아닙니다.
- 뜻 보존 확인(사용자 지적: 규칙의 뜻을 담은 단어까지 군더더기로 지울 수 있음):
  - 규칙 문장에서는 stop-slop의 부사, 강조어 제거를 적용하지 않았습니다. "만"(BR-041, BR-042, BR-044), "한 번"(BR-031, BR-044), "결국"(BR-045, Spec의 Response), "모든"(BR-010), "정확히"(BR-012), "더 이상"(BR-046), "이상, 이하, 넘을 수 없다"는 범위, 횟수, 시간 양상을 정하는 말이라 남깁니다.
  - 고친 문장마다 전후의 의미어 목록을 기계로 대조했고(빠진 것은 BR-022의 "도"와 BR-014의 "에서"뿐), 그 규칙을 검증하는 테스트의 단언과 문장을 하나씩 맞춰 보았습니다. 단어 대조만으로는 BR-031의 해석 변화를 잡지 못했으므로 테스트 대조가 필요합니다.
  - BR-040~BR-046은 고칠 곳이 없어 그대로 두었고, 그래서 `LifecycleSpec`의 인용문도 바뀌지 않습니다. `test-strategy.md`는 render가 규칙서에서 다시 만듭니다.

## D-035 ssot 문서 stop-slop과 문체 규칙 구체화

- 날짜: 2026-12-05
- 맥락: STYLE-GUIDE의 문체 규칙은 "과장과 군더더기를 피한다"뿐이라 3단계 본문을 쓸 때 무엇을 피할지 정하지 못했습니다. 또 stop-slop을 그대로 적용하면 규칙의 뜻을 담은 말(만, 한 번, 결국)까지 지울 수 있다는 점을 D-034에서 확인했습니다.
- 결정:
  - STYLE-GUIDE 1절에 피할 군더더기(강조어, 메타 문장, 행위자를 숨긴 수동형, 대비 공식, 줄표, 가운뎃점)와 지켜야 할 의미어(범위, 횟수, 시간 조건)를 적습니다. 대비 공식은 대비 자체가 가르치는 내용이면 씁니다.
  - decisions.md는 수동형과 막연한 맥락 문장만 고칩니다. 기계가 읽는 줄(`removes`, `skips`, `gates-sha256`), 사용자 인용, 수치, 대체된 결정의 당시 판단(D-025 결과 줄)은 기록이라 그대로 둡니다. "실제로 실행해"(흉내와 구별)처럼 뜻을 담은 말도 남깁니다.
  - ssot/README의 빈 칸 표시 줄표를 "(없음)"으로 바꿉니다(PLAN과 같은 표기).
- 결과: 기계 줄과 결정 번호는 바뀌지 않아 `ssot validate`의 번호 연속, 게이트 해시 대조가 그대로 통과합니다.

## D-036 upstream 기준 커밋을 SSOT에 기록하고 검사한다

- 날짜: 2026-12-05
- 맥락: 인용 출처(`ssot/sources.yaml`)의 경로, 줄, sha256은 `reference/CsCheck-master` 기준인데, 그 폴더는 git에 올리지 않고 어느 커밋인지는 CI 설정(`ci.yml`의 `CSCHECK_COMMIT`)에만 있었습니다. 저장소를 새로 받은 사람은 본문, 부록 G, README 어디에서도 기준 커밋을 알 수 없었습니다(사용자 지적). 받아 둔 `reference/CsCheck-master.zip`의 주석(GitHub가 적는 커밋)은 `d32f57134bf24ad86cee1bdc13262def8de62764`이고, GitHub API로 보면 2026-11-29T12:51:19Z의 "release 5.0.2" 커밋입니다. NuGet 5.0.2 공개일과 같습니다.
- 결정:
  - `ssot/sources.yaml`에 `upstream`(repo, commit, date, release)을 두고 이 사실의 주인으로 삼습니다. CI는 환경 변수 대신 이 값을 읽어 원본을 받습니다.
  - `ssot validate`가 확인합니다: commit은 40자리 소문자 16진수, date는 UTC ISO 8601, repo는 GitHub 주소, release는 `Directory.Packages.props`의 `CsCheckVersion`과 같음, 로컬 `reference/CsCheck-master.zip`이 있으면 그 주석이 commit과 같음. 패키지만 올리거나 다른 커밋의 zip을 받아 두면 실패합니다.
  - 부록 G 머리말과 루트 README 준비물(새 생성 블록 `upstream`)에 커밋 트리 링크, 날짜, 릴리스, zip 주소를 render가 적습니다.
- 결과: 도구 테스트 13개를 더했습니다(142개 → 155개). 실제 저장소에서 commit과 release를 하나씩 틀리게 바꾸면 `ssot validate`가 실패하는 것을 확인했습니다. upstream을 올릴 때는 `upstream`, 패키지 버전, `sources rehash`를 한 턴에 함께 바꿉니다.

## D-037 upstream 갱신은 버전만 받아 커밋을 nuspec에서 찾고, 출처 해시는 사람이 확인한 뒤 고친다

- 날짜: 2026-12-05
- 맥락: D-036으로 기준 커밋을 기록했지만, 새 릴리스로 올리려면 커밋을 찾아 옮겨 적고, zip을 받아 풀고, 폴더 이름을 바꾸고, SSOT와 패키지 버전을 손으로 맞춰야 했습니다. 커밋을 잘못 옮겨 적어도 release와 패키지 버전만 맞으면 검사를 통과했습니다. NuGet 패키지 nuspec의 `<repository commit>`에 빌드한 커밋이 들어 있어(5.0.2는 `d32f571`, 5.0.1은 `4f1e921`) 버전에서 커밋을 정확히 찾을 수 있습니다. upstream 저장소에는 태그가 없습니다.
- 결정:
  - `tool upstream fetch --version x`(`scripts/upstream.ps1 -Version x`): nuspec에서 커밋과 저장소를 읽고, GitHub API에서 커밋 날짜를 받고, 그 커밋의 zip을 받아 주석이 커밋과 같은지 확인한 뒤 `reference/CsCheck-master`와 `CsCheck-master.zip`을 다시 만듭니다. `ssot/sources.yaml`의 `upstream`과 `Directory.Packages.props`의 `CsCheckVersion`을 바꿉니다. 받은 zip에 커밋 폴더가 없으면 이전 원본을 그대로 둡니다.
  - 스크립트는 `ssot validate`와 `sources drift`를 돌려 보고하고 멈춥니다. `sources rehash`는 돌리지 않습니다. 바뀐 인용을 확인하지 않고 해시만 새로 채우면 내용이 바뀐 인용도 통과하므로(검사 약화), 사람이 줄 범위와 본문을 고친 뒤 rehash합니다.
  - 자동으로 최신 버전을 따라가지 않습니다. 커밋은 저장소에 기록하고 CI는 기록된 커밋만 받아, 같은 커밋의 저장소는 언제 받아도 같은 출처를 씁니다.
  - `reference` 검사(1단계 기준선 대조)는 원본이 바뀌면 실패합니다. upstream 갱신을 설명하는 결정에 `- reference-sha256: <해시>` 줄이 있을 때만 받아들입니다(`gates-sha256`과 같은 방식). fetch가 받기 전후 해시를 비교해, 바뀌었을 때 그 줄을 출력합니다.
  - `ssot validate`는 NuGet 캐시에 패키지가 있으면 nuspec의 빌드 커밋과 `upstream.commit`도 대조합니다. 버전은 맞고 커밋만 틀린 경우를 잡습니다.
- 결과: 도구 테스트 9개를 더했습니다(155개 → 164개). 임시 복사본에서 실제로 돌려 5.0.2는 지금 원본과 같은 트리를 받고(SSOT와 패키지 버전 그대로), 5.0.1은 다른 커밋을 받아 `sources drift`가 바뀐 출처 21개를 보고하고 해시는 고치지 않는 것을 확인했습니다. upstream 갱신은 사용자가 요청할 때만 합니다.

## D-038 upstream 폴더를 reference/CsCheck로 바꾸고, 기준선 해시는 소스 트리만 본다

- 날짜: 2026-12-05
- 맥락:
  - `reference/CsCheck-master`는 처음 master 브랜치 zip을 받을 때 붙은 이름입니다. 지금 내용은 master의 최신 상태가 아니라 고정한 릴리스 커밋(D-036)이라, 이름이 언제 받았느냐에 따라 내용이 달라지는 폴더처럼 읽혔습니다(사용자 지적).
  - `reference` 기준선 해시는 `reference/` 아래 모든 파일(받은 zip 포함)의 경로와 바이트였습니다. 같은 커밋을 다시 받아도 zip 바이트가 달라(master zip과 커밋 zip) 새로 클론한 사람은 파일 트리가 같아도 이 검사에서 실패했고, CI는 같은 이유로 이 검사를 뺐습니다.
- 결정:
  - 폴더는 `reference/CsCheck`, zip은 `reference/CsCheck.zip`으로 고정합니다(`Repo.UpstreamFolder`, `Repo.UpstreamZip`). 버전이나 커밋을 이름에 넣지 않습니다. 그 사실은 `ssot/sources.yaml`의 `upstream`이 정하고, 이름에 넣으면 같은 사실을 두 곳에 두고 업그레이드마다 경로가 바뀝니다. 지난 결정 기록의 `CsCheck-master`는 당시 사실이라 그대로 둡니다.
  - 기준선 해시는 `reference/CsCheck` 트리 안의 상대 경로와 파일 내용만 씁니다. 폴더 이름, 위치, 트리 밖 파일은 들어가지 않습니다.
  - CI에서 `reference` 검사를 켭니다. 기록된 커밋을 받은 원본이 기준선과 같은 해시를 내기 때문입니다.
- 덮는 범위가 줄어든 것: 받은 zip 파일의 바이트는 더 이상 해시에 들어가지 않습니다. zip은 도구가 주석(커밋)만 읽고, 그 주석은 `ssot validate`가 `upstream.commit`과 대조합니다. 출처로 인용하는 소스 트리는 그대로 덮습니다. 대신 CI가 이 검사를 새로 돌려, 검사가 도는 곳은 늘어납니다.
- 확인: 로컬 폴더 이름을 바꾼 뒤 해시는 `514836abd578a6f7`입니다. `reference/`가 없는 임시 루트에서 `upstream fetch --version 5.0.2`로 받은 원본도 같은 해시이고 파일 트리도 같습니다. 도구 테스트에 트리 해시 테스트를 더했습니다(이름과 위치, 트리 밖 zip은 무시, 내용과 경로 변경은 잡음).
- reference-sha256: 514836abd578a6f7

## D-039 render 템플릿 문체를 정리하고, 생성된 md에 줄표가 다시 나오지 않게 테스트로 막는다

- 날짜: 2026-12-06
- 맥락: 장과 부록의 생성 블록은 `Render.cs` 템플릿이 만듭니다. STYLE-GUIDE는 줄표를 쓰지 않는다고 정했지만, `tool terms`는 생성 블록을 건너뛰어 템플릿이 넣은 줄표를 잡지 못했습니다. 모범 사례(규칙 — 이유), 출처(`src:id` — 경로), 학습 경로(설명 — 장 순서), 부록 A의 릴리스 노트(항목 — 장), 부록 B의 제외 칸(— 표시)에 줄표가 있었습니다.
- 결정:
  - 모범 사례의 이유와 학습 경로의 장 순서는 하위 항목으로, 출처는 콜론으로, 릴리스 노트의 장은 `(다루는 장: C14)`로 씁니다.
  - 부록 B의 제외 칸은 `제외: mechanical: …`처럼 콜론이 겹치던 것을 `제외(mechanical): …`로 쓰고, 제외 항목의 코드 사용 칸은 비웁니다(제외 사유가 이미 다루는 장 칸에 있습니다).
  - 문장을 고칩니다: 관련 릴리스 없음 문장의 "직접", 부록 E 머리말(검사 도구를 `tool terms`로), 부록 G 머리말("기준" 중복), README의 SDK rollForward 설명(무엇을 쓰는지 주어를 밝힘).
  - 원천도 고칩니다: `ssot/api-scope.yaml` 타입 규칙의 중복된 설명, `ssot/curriculum.yaml` 학습 경로 설명("…경로입니다" 되풀이 대신 무엇을 하는지). 실무 빠른 경로 설명은 실제 장 목록과 맞게 적었습니다.
  - `Rendered_markdown_shows_no_em_dash_outside_comments` 테스트가 render가 만드는 모든 md에서 HTML 주석 밖의 줄표를 찾습니다. 처음 돌렸을 때 부록 A의 릴리스 노트 줄표를 잡아, 그것도 고쳤습니다.
- 바꾸지 않은 것: 생성 블록 표지(`<!-- GENERATED:… — 직접 수정 금지 -->`)와 `Common/`, `chapters.json`, `gates.json`의 생성 표지에는 줄표가 남습니다. 화면에 보이지 않는 기계 표지이고, 블록 치환은 기존 표지 줄을 그대로 두므로 바꾸려면 모든 생성물의 표지를 손으로 고쳐야 합니다. 새 테스트도 HTML 주석은 검사하지 않습니다.
- 확인: render가 바꾼 생성물 41개의 diff 140개 덩어리를 옛 줄에 템플릿 변경을 적용한 기대값과 기계로 대조해 모두 일치했습니다(본문 글자는 그대로). 남은 손 변경 5줄(SDK 줄, 학습 경로 3줄, 부록 E, G 머리말)은 직접 읽었습니다.

## D-040 턴 게이트에 ps1 구문 검사(syntax.ps1)를 더한다

- 날짜: 2026-12-06
- 맥락: 문구를 다듬다 `clean.ps1`에 `Write-Host ((if …) + …)`를 넣을 뻔했습니다(커밋 전에 `$(if …)`로 고침). 사용자가 게이트가 이 스크립트를 실행하지 않는다고 지적했습니다. 게이트는 `build.ps1`, `test.ps1`처럼 단계로 부르는 스크립트만 실행하므로 `clean.ps1`, `list.ps1`, lab의 `sweep.ps1`은 깨져도 통과합니다. 또 확인해 보니 `(if …)`는 구문 오류가 아닙니다. 두 판의 파서 모두 `if`를 명령 이름으로 읽어 통과시키고, 실행할 때 "'if'를 cmdlet으로 인식하지 못함"으로 실패합니다.
- 결정:
  - `scripts/syntax.ps1`이 저장소의 모든 ps1(reference/, bin, obj, TestResults, .git 제외)을 `Parser.ParseFile`로 검사합니다. 실행은 하지 않습니다.
  - 구문 오류와 함께, 명령 자리에 온 키워드(`if`, `switch`, `while`, `try` 등. `foreach`는 ForEach-Object 별칭이라 뺌)를 오류로 봅니다.
  - 지금 판과 다른 판의 PowerShell(pwsh에서는 powershell 5.1, 5.1에서는 pwsh)이 있으면 그 파서로도 검사합니다. 7 전용 문법(`?:`, `&&`, `??`)은 5.1 파서만 잡습니다.
  - 턴 게이트에 `ps1` 단계(`run: script, args: [syntax.ps1]`)를 더하고, CI에도 같은 단계를 둡니다(windows-latest에 두 판이 모두 있음).
- 한계: 다른 판의 PowerShell이 없는 환경에서는 노란 경고를 찍고 그 판 검사를 건너뜁니다. 키워드 검사는 명령 이름만 보므로 없는 cmdlet, 잘못된 매개변수 같은 실행 시 오류는 잡지 못합니다.
- 확인: 임시 폴더에 넣은 파일 네 개로 검사했습니다. 구문 오류(`if (`), `(if …)`, `$a ? 1 : 2`는 잡았고(`?:`는 5.1 파서에서), 정상 파일(`foreach` 별칭, `$(if …)`)과 `bin/` 아래 파일은 통과했습니다. 저장소 ps1 14개는 두 판 모두 오류 0개입니다.
- gates-sha256: b82d84b6b9829f4e

## D-041 CI를 Windows와 Linux에서 돌리고 러너와 액션 버전을 고정한다, Linux에서 드러난 시간 의존 테스트 3곳을 고친다

- 날짜: 2026-12-06
- 맥락: 사용자가 CI를 Windows와 Linux 모두에서, `latest`가 아닌 특정 버전으로 돌리라고 요청했습니다. CI 단계를 WSL Ubuntu 24.04(.NET SDK 11.0.100, pwsh 7.7.0)에서 그대로 재현해 보니, 검사 13개, ps1 구문 검사, 빌드는 통과했습니다. 테스트에서는 시간과 환경에 기대는 테스트 3곳이 실패했습니다. 스크립트는 Linux pwsh에서 고칠 것 없이 돌았습니다.
- 결정:
  - CI는 `windows-2025`, `ubuntu-24.04` 매트릭스(fail-fast 끔)로 같은 단계를 돌립니다. 액션은 릴리스 커밋 SHA로 고정합니다(checkout v7.0.1, setup-dotnet v6.1.0, cache v6.1.0, upload-artifact v7.0.2). 테스트 결과 아티팩트 이름에 OS를 붙입니다.
  - SDK는 global.json(11.0.100)이 계속 정합니다.
- 테스트별 변경과 약화가 아닌 근거(테스트 원장의 "승격된 장의 테스트 본문이 바뀌었습니다" 경고 4개에 대한 답):
  - `C20 OptionsExamples.Timeout_and_raiseexception`: "똑같이 빠른 두 함수는 sigma에 닿지 못한다"는 전제가 Linux에서 8번 중 8번 틀렸습니다(측정 순서 탓에 "1.00x slower, sigma = 6.0"). 1초 안에 닿을 수 없는 sigma(1,000,000)를 직접 주어 timeout을 보여 줍니다. 단언(`"Timeout!"` 포함, 결과 줄에 `"sigma = "` 포함)은 그대로입니다.
  - `C20 AsyncAndHygieneExamples.WarmUp_and_allocAll`, `C20Solutions.Measurement_hygiene`: `allocAll: true`는 다른 스레드의 할당도 세므로, 할당하지 않는 Loop 쪽에 Linux에서 8번 중 2번 760B, 736B가 잡혔습니다. `allocAll: false`는 8번 모두 0B였습니다. "Loop는 0B"는 측정 스레드만 세는 두 번째 실행(`allocAll: false`)에서 그대로 단언합니다. 좁힌 점: `allocAll: true` 실행에서는 0B 대신 "Loop 할당 < Naive 할당"만 단언합니다(결과 줄을 읽는 `Perf.Alloc` 도우미 추가).
  - `OrderFlow SingleFlightTests.Concurrent_reads_of_one_order_call_the_store_once`(BR-031): 동시 조회를 저장소 지연 20ms에 맡겨, CPU가 붐빈 Linux 전체 실행에서 첫 호출이 먼저 끝나 늦은 조회가 저장소를 다시 불렀습니다. 조회를 붙잡아 두는 `GatedOrderRepository`(OrderFlow.Testing)로 바꿔, n개 조회를 모두 시작한 뒤 풀어 줍니다. 단언(`Finds == 1`, 모두 같은 주문)은 그대로이고, 조회가 겹친다는 전제를 시간이 아니라 순서로 보장해 BR-031의 "동시에 들어온"을 더 정확히 만듭니다. 공유를 없앤 뮤턴트(`GetOrAdd` 대신 매번 새 Lazy)를 넣으면 실패하는 것을 확인했습니다.
- 확인: Windows에서 C20 13개, capstone 154개 통과. WSL Ubuntu에서 CI 단계 전체(검사, 구문, 빌드, 테스트 1230개)를 두 번 돌려 실패 0개. C20 timeout 예제는 Linux 8번, Windows 3번 통과.
- 결과: 같은 함수를 비교하면 측정 순서 편향이 sigma에 닿을 수 있다는 점과 `allocAll`의 잡음은 C20 본문(3단계)에서 다룰 거리입니다.


## D-042 저장소 작업을 C# 한 언어로 모으고 진입점을 tasks.cs 하나로 둔다

- 날짜: 2026-12-06
- 맥락:
  - 사용자는 Windows와 Linux를 하나로 관리하기를 원합니다. Linux에서 PowerShell은 기본 도구로 기대할 수 없습니다.
  - 지금 운영 로직은 ps1 12개와 C# 도구(tools/CsCheckBook.Tools) 두 언어에 나뉘어 있습니다.
  - 검토 끝에 버린 안: ps1, sh 래퍼(스크립트가 두 배), 가벼운 실행기 프로젝트(로직이 두 곳), Python(Windows에 기본으로 없고 Roslyn 검사는 C#에 남음).
  - 모든 참여자가 이미 가진 실행 환경은 .NET SDK뿐이고, Roslyn 검사와 API 인벤토리는 C#에서만 돕니다.
- 결정:
  - 운영 로직은 C# 도구 하나에 모읍니다. ps1은 단계적으로 없애고 래퍼도 두지 않습니다(C1~C6).
  - 진입점은 저장소 루트의 파일 기반 앱 `tasks.cs` 하나입니다. 이름은 하는 일(저장소 작업)을 드러내고, dotnet 명령(build, test, tool, run), 저장소 용어(book, targets), C# 관용어(repo는 Repository 패턴)와 겹치지 않게 골랐습니다.
  - 실행: Windows는 `dotnet tasks.cs -- <명령>`, Linux와 macOS는 `./tasks.cs <명령>`입니다.
  - 셔뱅은 `#!/usr/bin/env -S dotnet --`입니다. 이 형태는 모든 인자를 앱에 넘깁니다(실측: `-c`, `--help`, `--no-build`, `--project`).
  - `tasks.cs`는 로직 없이 도구 소스를 `#:include`로 하나씩 나열하고 `#:package`로 패키지를 받습니다.
    - `#:project`(호출당 Windows 3.4~5초)와 와일드카드 `#:include`(3.5초, 문서상 빌드 캐시를 끔)는 MSBuild 평가를 거칩니다.
    - 파일 나열은 빠른 경로를 탑니다. 바뀐 것이 없으면 Windows 1.2초, Linux 0.1~0.6초입니다.
    - 도구 소스, `Directory.Build.props`, `Directory.Packages.props`가 바뀌면 SDK 11.0.100이 다시 빌드합니다(실측). 그래서 오래된 도구를 실행할 위험이 없습니다.
  - `#:property PublishAot=false`를 둡니다. 파일 기반 앱의 기본값(PublishAot=true)은 동적 코드와 리플렉션 JSON을 꺼서, 도구가 실행 중에 처리되지 않은 예외로 끝납니다. 기본값은 SDK마다 바뀔 수 있으므로 `Cli`가 시작할 때 두 기능을 확인하고, 꺼져 있으면 오류로 끝냅니다.
  - `dotnet tasks.cs`에 `--`를 빠뜨리면 dotnet run이 자기 옵션을 먼저 가져갑니다. `-c/--configuration`, `--no-build` 등은 아무 말 없이 사라집니다. 그래서 세 가지를 둡니다.
    - 문서와 CI는 `--`를 정식 형태로 씁니다.
    - 도구 옵션 이름이 dotnet run 옵션과 겹치지 않게 합니다(`usage --configuration`을 `--config`로, 쓰이지 않던 `project`를 값 옵션 목록에서 뺌).
    - 두 이름 집합이 겹치지 않음을 테스트가 확인합니다.
  - 리뷰가 찾은 결함을 고칩니다.
    - 저장소 밖에서 실행하면 루트를 못 찾던 문제: 진입 파일 폴더(`EntryPointFileDirectoryPath`)를 먼저 봅니다.
    - `csharp`가 루트 `.cs`를 보지 않고 `--changed`에서는 `#!`, `#:`를 오류로 보던 문제: 범위에 넣고, `#!`로 시작하는 파일은 파일 기반 앱으로 파싱합니다.
    - `#:property`로 규칙을 끌 수 있던 문제: CB105가 `PublishAot=false` 밖의 `#:property`를 막습니다.
    - 셔뱅 파일의 BOM과 CRLF가 실행을 깨던 문제: encoding이 루트 `.cs`, README.md, .github을 함께 보고, 셔뱅 파일의 BOM과 CRLF를 막습니다.
  - `tasks.cs`는 git에 100755로 기록합니다(`git add --chmod=+x`).
  - 남은 결정(사용자 확인): ps1 구문 검사 단계(D-040)는 ps1이 없어질 때 지우지 않고 "scripts 정책" 단계로 교체합니다(C3, gates-sha256과 함께 기록). 장 문서에는 복사할 수 있는 `dotnet test` 명령과 짧은 `dotnet tasks.cs -- exercise Cnn-Ek` 명령을 함께 생성합니다(C6).
  - 커밋 메시지는 이 커밋부터 Git 권고를 따릅니다(cbea.ms/git-commit, git SubmittingPatches). 제목은 `area: 요약`으로 50자 안팎이고 마침표가 없습니다. 본문은 무엇을, 왜를 적고 72자에서 줄을 바꿉니다. 작업 ID와 게이트 ID는 트레일러 `Task:`, `Gate:`로 둡니다. 게이트 기록 141개가 커밋 해시를 가리키고 이미 푸시했으므로, 기존 메시지는 바꾸지 않습니다.
- 확인:
  - 도구 테스트 179개 통과(새 테스트 12개).
  - 새 테스트가 잡는지 변형으로 확인했습니다. `--configuration`으로 되돌리면 충돌 테스트가 실패하고, `#:include` 한 줄을 빼거나 `#:property NoWarn`을 넣으면 진입점 테스트가 실패합니다.
  - `dotnet tasks.cs -- check` PASS이고, 저장소 밖 폴더에서도 실행됩니다.
  - WSL Ubuntu에서 PATH에 pwsh 없이 셔뱅 실행과 CI 검사 13개가 PASS였습니다(시제품).
- 결과: 다음 단계는 C2(build, test, exercise, list, clean, api, upstream 명령 이전)입니다. ps1은 C6에서 지웁니다.

## D-043 저장소 배치(솔루션, lab, 실무 예제, 도구 경로)를 ssot/layout.yaml 한 파일이 소유한다

- 날짜: 2026-12-06
- 맥락: 사용자가 `BookLayout.cs`의 경로 상수를 보고 설정으로 옮겨야 하지 않느냐고 물었습니다. 찾아보니 같은 경로가 도구 10개 파일 약 20곳에 흩어져 있었습니다(`capstone/OrderFlow`를 render, scaffold, usage, validate, rules, contract, terms가 각자 적음). 실무 예제 장인지도 경로 접두어 `capstone/`로 판정했습니다. 경로 하나를 바꾸면 어디를 고쳐야 하는지 코드를 뒤져야 했고, 하나를 놓쳐도 검사가 잡지 못했습니다.
- 결정:
  - `ssot/layout.yaml`이 솔루션, lab 루트와 폴더 구성(`folders`, `test_kinds`), 실무 예제 폴더와 프로젝트(`tests`, `learning`, `testing`), 규칙서와 테스트 전략 문서, 도구 프로젝트 경로를 소유합니다. 도구는 경로를 `Ssot.Layout`(또는 `Ssot.LoadLayout()`)에서 읽습니다.
  - 실무 예제 장은 curriculum.yaml의 `project`가 `capstone.dir`과 같은 장입니다(`Ssot.Classify`). 접두어 판정을 없앴습니다.
  - 실무 예제 테스트의 네임스페이스 필터(`OrderFlow.Learning.Solutions` 등)는 프로젝트 파일 이름에서 얻습니다.
  - `ssot validate`가 검사합니다: 빈 값, 저장소 루트 기준 / 경로 형식, 실무 예제 경로가 `capstone.dir` 아래인지, 파일과 폴더가 실제로 있는지(실무 예제는 해당 장이 coded 이상일 때), `test_kinds`가 `folders` 안에 있는지. 장의 `project`는 이미 `lab.root/Cnn-slug` 또는 `capstone.dir`과 대조합니다.
- 범위 밖으로 둔 것: "어느 최상위 폴더를 검사하나"라는 목록(encoding, csharp, selftest 복사 대상, 패키지 표)은 경로가 아니라 검사 범위라서 각 검사가 그대로 가집니다. 실무 예제 뼈대(`ScaffoldCommand.CapstoneSkeleton`)는 src 프로젝트 구조를 담은 템플릿이라 그대로 두고, 그 테스트 프로젝트 경로가 layout과 같은지를 테스트로 대조합니다.
- 확인: render 결과는 `scripts/chapters.json`의 출처 줄만 바뀌었고 두 slnx와 test-strategy.md는 그대로입니다. curriculum 스키마에서 계산 속성 `is_capstone`이 빠졌습니다. ps1과의 dry-run 비교 35건, clean 3건이 이전과 같습니다. validate 변이 7개(빈 값, 없는 파일, capstone 밖 경로, 상대 경로 위반, 없는 test_kind, capstone.dir 변경, lab.root 변경)가 각각 오류를 냅니다.

## D-044 usage.json과 coverage.json의 신선도를 턴 게이트가 검사하고, 다시 모으는 명령을 usage --refresh 하나로 둔다

- 날짜: 2026-12-07
- 맥락: 커밋된 `api/5.0.2/usage.json`이 코드와 달랐습니다(C20의 `Check.sigma` +2, `Check.Faster` +2, `Check.threads` +2, `Check.writeLine` +2). D-041 커밋(a67cb10)이 verified 상태인 C20의 예제와 정답을 고쳤는데, 그 턴에는 턴 게이트만 돌았습니다. usage는 장, Part, 단계 게이트에서만 모으고, usage.json이 지금 코드와 맞는지 대조하는 검사는 어디에도 없었습니다. verified 장의 코드를 고치면 장 게이트를 다시 돌리지 않는 한 usage.json이 낡은 채 남습니다. coverage.json도 usage.json에서 계산하므로 같이 낡습니다(generators 분류 사용 수 30 → 31). 조사 중에 `usage --chapter`가 파일 전체의 키 순서를 바꾸는 결함도 드러났습니다. JSON에서 읽은 사전이 Ordinal 비교자를 잃어 문화권 순서로 다시 쓰였습니다.
- 결정:
  - usage.json에 `sources`를 둡니다. usage가 분석하는 프로젝트 폴더마다 분석 대상 원본(.cs, Exercises, Sut, Common, Generated, bin, obj 제외)의 경로와 내용(LF)을 묶은 해시입니다. lab 하나만 모을 때(`--chapter`)는 그 lab의 해시만 바꾸고, 실무 예제 테스트 프로젝트는 여러 장이 나눠 쓰므로 전체 usage만 해시를 바꿉니다.
  - usage는 빌드 목록(cscheckbook.compile.txt)에 없는 분석 대상 파일이 있으면 "빌드가 소스보다 오래되었습니다"로 멈춥니다.
  - `usage --verify`: 있는 프로젝트 폴더마다 기록된 해시가 지금 해시와 같은지, 없는 폴더의 기록이 남았는지, CsCheck 버전이 같은지 봅니다. 빌드가 필요 없어 CI에서도 돕니다.
  - `coverage --verify`: usage.json, manifest.json, ssot로 다시 계산한 보고서가 coverage.json과 같은지 봅니다. 파일은 쓰지 않습니다.
  - 턴 게이트에 `usage-fresh`, `coverage-fresh` 단계를 더하고, `check`와 CI의 정적 검사, selftest 시나리오("usage 없이 예제 수정")에도 넣습니다.
  - 고치는 명령은 `dotnet tasks.cs -- usage --refresh` 하나입니다. 해시가 달라진 프로젝트만 빌드하고, lab만 바뀌었으면 그 장만, 실무 예제가 바뀌었거나 버전, 남은 기록 때문이면 전체 usage를 다시 모은 뒤 coverage를 계산합니다. 두 검사의 실패 메시지가 이 명령을 안내합니다.
  - 절차: lab이나 실무 예제 코드를 고친 턴은 게이트 전에 `usage --refresh`를 돌립니다(CLAUDE.md 턴 루프). 장 게이트도 턴 단계를 먼저 돌므로 같습니다.
  - usage가 파일을 다시 쓸 때 사전을 Ordinal로 옮겨 담습니다(`UsageCommand.Ordinal`).
- 한계: 해시는 분석 대상 파일만 보므로 Sut, Common만 바꾼 경우는 다시 모으라고 하지 않습니다. usage는 그 파일들에서 CsCheck API 사용을 세지 않으므로 결과가 같습니다. 주석만 바꿔도 해시가 달라져 다시 모아야 합니다.
- 확인: C20 예제에 한 줄을 더하면 `usage --verify`가 그 폴더와 기록, 지금 해시를 대며 실패하고, `usage --refresh`가 C20만 빌드해 다시 모은 뒤 PASS합니다. 되돌리고 다시 refresh하면 usage.json이 바이트 단위로 원래와 같습니다. 순서 테스트는 `Ordinal` 없이 실패합니다.
- gates-sha256: 74856956b099b992

## D-045 게이트 실행기를 C#으로 옮기고, ps1 구문 검사 단계를 스크립트 정책 단계로 바꾼다

- 날짜: 2026-12-07
- 맥락: D-042의 C3 단계입니다. 게이트는 `scripts/gate.ps1`이 `scripts/gates.json`을 읽어 단계를 실행하고, 장, Part, 단계 게이트의 빌드와 테스트는 `build.ps1`, `test.ps1`(`run: script`)로 불렀습니다. 그래서 게이트를 돌리려면 PowerShell이 있어야 했습니다. D-042에서 사용자는 ps1 구문 검사 단계(D-040)를 ps1이 없어질 때 지우지 말고 "scripts 정책" 단계로 바꾸기로 정했습니다.
- 결정:
  - `dotnet tasks.cs -- gate --turn | --chapter Cnn [--promote verified|written] | --part Pn | --stage n [--dry-run]`이 `ssot/gates.yaml`을 직접 읽어 단계를 실행합니다(`GateRunCommand`). includes를 먼저 펼치고, `when: promote=값`과 `for_each: each-chapter`, 자리표시자 `{target}`, `{chapter}`, `{results}`, `{promote}`는 gate.ps1과 같게 처리합니다. 하나가 실패해도 나머지를 실행한 뒤 판정합니다.
  - 단계는 같은 프로세스에서 `Cli.RunAsync`로 돕니다. 단계 출력은 화면에 쓰면서 줄 단위로 모으고(`OutputCapture`), 모으는 동안 `Proc`가 dotnet build, test의 출력도 넘겨받습니다(UTF-8 고정). 기록에는 gate.ps1처럼 마지막 25줄과 테스트 합계 줄을 남깁니다.
  - 판정, 기록, 승격은 `gate record`와 같은 코드(`GateCommands.Record`)가 합니다. 단계 결과는 지금처럼 결과 폴더의 `steps.json`에도 씁니다.
  - gates.yaml의 모든 단계는 `run: tool`입니다. `build.ps1 -Chapter`는 `build --chapter`, `test.ps1 ... -ResultsDir`는 `test ... --results-dir`가 됩니다. validate와 실행기는 `run: script`를 오류로 봅니다.
  - 턴 게이트의 `ps1` 단계(syntax.ps1)를 `scripts` 단계로 바꿉니다. 저장소(reference/, bin, obj, TestResults, .git 제외)에 셸 스크립트(.ps1, .psm1, .psd1, .sh, .bash, .zsh, .cmd, .bat)를 둘 수 없습니다. 옮기는 동안 남은 스크립트는 `ScriptsCommand.Retiring` 목록에만 있을 수 있고, 지운 파일은 목록에서도 빼야 합니다. 목록은 C6에서 비웁니다. check, CI, selftest("셸 스크립트 추가")에도 넣습니다.
  - `scripts/gate.ps1`을 지웁니다(래퍼를 두지 않음, D-042). `scripts/gates.json`은 C6에서 다른 json과 함께 지웁니다.
- 한계: C6까지 남은 ps1은 구문 검사를 받지 않습니다. 이 ps1들은 C# 명령으로 이미 옮겼고(C2) C6에서 지웁니다. CI의 syntax.ps1 단계는 C4에서 CI를 다시 짤 때까지 둡니다.
- gates-sha256: 2604664ea8e9bb4b

## D-046 CI를 PowerShell 없이 tasks.cs 명령으로 돌리고, Linux 잡에서 pwsh를 치워 확인한다

- 날짜: 2026-12-07
- 맥락: D-042의 C4 단계입니다. CI는 `shell: pwsh`로 `scripts/tool.ps1`, `syntax.ps1`, `build.ps1`, `test.ps1`을 불렀고, upstream 원본도 PowerShell 명령(Invoke-WebRequest, Expand-Archive)으로 받았습니다. GitHub의 Ubuntu 러너에는 pwsh가 깔려 있어서, CI가 통과해도 PowerShell 없는 Linux에서 돈다는 보장이 없었습니다.
- 결정:
  - 모든 CI 단계는 `dotnet tasks.cs -- <명령>`이고 셸은 두 OS 모두 bash입니다. 검사 묶음은 `check`(턴 게이트의 정적 검사와 계획 커버리지), 빌드는 `build`, 테스트는 `test --skip-build --results-dir TestResults/ci`입니다. 검사 목록을 CI에 따로 적지 않으므로 check와 CI가 어긋나지 않습니다.
  - `upstream restore`를 더합니다. ssot/sources.yaml에 기록된 upstream 커밋의 zip을 받아 zip 주석의 커밋을 대조한 뒤 reference/CsCheck에 풉니다. SSOT와 패키지 버전은 바꾸지 않습니다. CI와 새 클론이 같은 원본을 받습니다.
  - Linux 잡은 처음에 PATH의 pwsh를 치우고 없는지 확인합니다. 그 뒤 단계가 PowerShell에 기대면 실패합니다.
  - Linux 잡은 `./tasks.cs help`로 셔뱅과 실행 비트를 확인합니다. 실행 비트(100755)는 도구 테스트(`Entry_is_recorded_as_executable_in_git`)도 git 인덱스로 확인합니다.
  - ps1 구문 검사 단계(syntax.ps1)를 CI에서 뺍니다. 턴 게이트의 scripts 단계(D-045)가 같은 자리를 맡습니다.
- 확인: 로컬에서 `upstream restore` 뒤 reference 해시가 기준선(514836abd578a6f7)과 같고, `check`가 16개 검사 모두 PASS입니다. 실행 비트를 빼면 새 테스트가 실패합니다. Linux에서 pwsh 없이 도는지는 push 뒤 CI의 ubuntu-24.04 잡으로 확인합니다(로컬 WSL에는 .NET SDK가 없음).
