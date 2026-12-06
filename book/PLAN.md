> 승인된 계획 사본입니다(승인일 2026-12-04, 원본: Claude Code 계획 파일). 이후 계획 변경은 `ssot/decisions.md`에 D-###으로 기록하고 이 파일에 반영합니다.

# CsCheck 학습 프로그램(교재 + 실습 솔루션) 구축 계획

> **기준 변경(2026-12-04, D-002, D-017)**: 사용자 요청으로 대상을 .NET 11(net11.0), C# 15로 바꾸고, 모든 코드에 C# 15 최신 문법을 강제한다. net10 기준과 `C19-equality.Net11` 선택 프로젝트는 폐기했다.

## 1. Context
- 사용자는 CsCheck(.NET용 property-based/random testing 라이브러리)의 최신 소스 **5.0.2**를 `.\reference\CsCheck`에 받아 두었다(처음 받은 폴더 이름은 CsCheck-master, D-038에서 바꿈). PBT를 처음 접하는 C# 실무자가 기본 개념부터 CsCheck 고급 기능(모델 기반, 병렬, 성능, 회귀, 동등성, 인과 프로파일링, Spec 모델 검사)까지 익힐 수 있도록 **목차와 학습 프로그램**(예제 코드, Q&A, FAQ, 코드 과제, 정답)을 만드는 것이 목표다.
- 조사 범위: 문서(README, docs/*, llms.txt, AGENTS.md), 예제(Tests/ 22개 파일, 454개 테스트, Tests/Specs 사례 9개), 공개 API 소스, 에이전트 스킬(plugins/cscheck), 릴리스 노트. GitHub Releases는 비어 있으므로 **NuGet에 올라간 89개 버전의 nuspec releaseNotes**에서 수집했다.
- 진행 원칙(사용자 지시):
  1. **1단계만 사용자 승인**을 받고, 이후 단계는 사용자가 `/goal`로 자동 수행한다.
  2. **코드를 먼저** 작성해 목차의 목적, 목표를 검증하고 누락된 목차와 목표를 보강한다. 그렇게 **코드로 검증된 목차**를 확정한 뒤 마지막에 MD 본문을 쓴다.
  3. **공개 API 사용 여부로 학습 범위를 정량 측정**하고, 쓰이지 않은 API로 목차의 누락 개념을 검출한다.
  4. 이 기준 데이터는 CsCheck 버전업 때 다시 돌릴 수 있도록 **프로그램으로 수집**한다.
  5. 작업에 필요한 사실은 모두 **SSOT(단일 진실 원천)**에서 관리한다. 용어집, 진행 상황, 목차 등이 해당한다.
  6. **장마다 자기완결 실습 프로젝트**를 둔다. SUT와 테스트 헬퍼까지 그 장의 lab 폴더 안에 두고, 장 사이에 공유하는 코드 폴더는 두지 않는다. 장별, 전체 빌드와 실행은 `scripts/*.ps1`로 한다. 7절에서 구성 규칙, 장별 표, 스크립트를 정한다.
  7. 마지막 목차는 **최종 실무 예제**(Part 8, OrderFlow)다.
  8. 목차는 **기존 테스트의 한계와 PBT의 필요성**(C01)에서 시작하고, **PBT, CsCheck 모범 사례와 안티패턴**(C28)을 별도 장으로 둔다. 모범 사례는 `ssot/practices.yaml`에서 관리하고 시연 테스트로 검증한다.
  9. /goal로 자동 진행하는 동안 **완료 단계마다 스크립트(`dotnet tasks.cs -- gate`)로 SSOT 준수를 검증**하고, 통과해야 다음으로 넘어간다. 중간에 생긴 실수를 그 자리에서 바로잡기 위해서다.
  10. 루트 **`CLAUDE.md`**에 운영 지침을 둔다. Claude Code가 세션마다 이 파일을 자동으로 읽으므로, 자동 진행과 컨텍스트 압축 뒤 재개를 이 파일이 이끈다.

## 2. 확정 사항
| 항목 | 결정 |
|---|---|
| 테스트 프레임워크 | TUnit (upstream과 동일, Microsoft.Testing.Platform) |
| 산출물 | Markdown 교재(`book/`) + 빌드, 실행 가능한 .NET 솔루션 + SSOT(`ssot/`) + 도구(`tools/`) |
| 학습자 | C# 실무 경험자이며 PBT는 처음. LINQ 쿼리 구문과 SelectMany처럼 CsCheck에 중요한 부분만 보충 |
| 대상 버전 | CsCheck 5.0.2(NuGet), **.NET 11(net11.0) + C# 15**(SDK 11.0.100, 2026-11-10 정식, STS). C# union 기반 Equality도 C19 lab에서 바로 다룬다(D-002) |
| 코드 문법 | 모든 C# 코드는 **C# 15 최신 문법**으로 쓴다. LangVersion 15 고정 + IDE 규칙 빌드 오류화 + `tool csharp`(CB###)로 강제한다(D-017, STYLE-GUIDE 3절) |
| 언어 | 본문, 주석은 한국어(합니다체), 식별자는 영어. 표기는 모두 용어집 SSOT를 따른다 |
| 범위 측정 | 공개 API 인벤토리 프로그램(PublicApiGenerator + Roslyn). 버전업 때 다시 실행 |
| 목차 규모 | 장 35개(C00~C34) + 부록 8개(A~H). C01은 기존 테스트의 한계와 PBT의 필요성, C28은 모범 사례, 안티패턴, 마지막 Part 8(C30~C34)이 최종 실무 예제 |
| 코드 구성 | 1장 = 1 자기완결 실습 프로젝트(`labs/Cnn-*`): SUT, 헬퍼, 예제, Fact, 과제, 정답이 장 폴더에 모두 있다. 공유 코드 폴더 없음, 공통 헬퍼는 템플릿에서 생성한 복사본. 실무 예제는 레이어드 솔루션(`capstone/OrderFlow/`) |
| 실행 CLI | `scripts/*.ps1`: 장별, Part별, 전체 빌드와 실행, 과제 실행, 완료 판정, API 인벤토리. Windows PowerShell 5.1과 PowerShell 7 겸용(이 PC: 5.1.19041, 7.6.9, 실행 정책 RemoteSigned) |
| 검증 게이트 | 턴, 장, Part, 단계마다 `dotnet tasks.cs -- gate`로 SSOT 준수와 코드 상태를 검증하고 기록한다. 통과해야 다음으로 진행하며, 장 상태는 게이트만 바꾼다(5.8절) |
| 에이전트 지침 | 루트 `CLAUDE.md`: 운영 규칙의 SSOT. Claude Code가 세션마다 자동으로 읽어 /goal 자동 진행과 재개를 이끈다(5.9절) |
| 위치 | 저장소 루트(`reference/`는 읽기 전용, 수정 금지) |
| 원본 탐색 보조 | codebase-memory 인덱스 `E-2026-GitHub-cscheck-book-reference-CsCheck-master` (생성 완료) |

## 3. 조사 핵심 요약 (교재에 반영할 사실)
- **설계 핵심**
  - 생성과 축소가 모두 PCG 기반이다. Arb도 축소기(shrinker)도 없다.
  - 축소는 Size 비교에 기반한 병렬 몬테카를로 탐색이다. 시드로 재현할 수 있고, 나중에 이어서 축소할 수 있다.
  - 실패 메시지는 seed, shrinks, skipped, total로 이루어진다. skipped는 오류가 아니다.
- **5.0의 큰 변화**
  - 대상 프레임워크: net10/net11, AOT.
  - 정수 생성기가 극값을 약 1/64 확률로 생성한다.
  - `Array`/`List` 등이 확장 속성이 되어 `using CsCheck`가 필수다.
  - OneOfConst는 OneOf로 통합됐고, ModelEqual, Dbg, GenOperationAsync<T>는 제거됐으며, ILogger는 ISampleLogger로 바뀌었다.
  - 추가: SpecReport<S>, ConformExhaustive, Faster warmUp/JIT 표기.
  - 설정값이 잘못되면 예외를 던진다.
  - 시드와 Hash 값이 바뀌었다.
- **기능 도입 연표**
  - 0.9 Hash
  - 2.0 ModelBased, Metamorphic, Concurrent, Causal, Recursive
  - 2.2 Equality
  - 2.5~2.7 Async
  - 4.0 SampleConcurrent를 SampleParallel로 개명
  - 4.1 Tyche
  - 4.4 BigO(문서화 안 됨)
  - 4.8 Equality 필드/union
  - 4.9 **Spec**
  - 5.0.x
- **문서에 거의 없는 공개 API**
  - Check.BigO
  - Gen.*.Special/OneTwo, Decimal.Unit, Gen.Date, Gen.Seed
  - Clone, ShuffleSelect, Recursive+GenMap
  - Size/PCG 공개 멤버, IInvoke Faster, HashStream
  - 사용자 정의 ISampleLogger
  - Spec.GenTrace/Trace/SpecViolation, `Exhaustive(out violation)`
  - EqualityFields.Union/Case
- **함정**
  - `Gen.Single`(float)과 `gen.Single()`은 이름이 같다.
  - `iter: 0`은 아무것도 실행하지 않고 통과한다.
  - 비동기 Operation은 컴파일 오류다.
  - Shuffle과 Seed는 Size가 0이라 축소되지 않는다.
  - DateTimeOffset에는 범위 인덱서가 없다.
- **upstream 정리**
  - InternalsVisibleTo로만 쓰이는 내부 API는 공개 API로 소개하지 않는다.
  - README 예제 일부가 테스트와 어긋나 있으므로 테스트 파일 기준으로 인용한다.
  - Spec.md의 일부 수치는 각주로 바로잡는다.

## 4. 산출물 구조
```
cscheck-book\
├─ CLAUDE.md                        에이전트 운영 지침 (5.9절, Claude Code가 세션마다 읽음)
├─ reference\CsCheck\               읽기 전용 원본
├─ ssot\                            작성형 SSOT (5절)
│  ├─ README.md                     SSOT 지도: 파일별 소유 사실, 형식, 생성물, 검증, 운영 규칙
│  ├─ curriculum.yaml               목차, 학습목표, 장 상태, 장 프로젝트 경로
│  ├─ glossary.yaml                 용어집 (한글, 영문, 코드 표기, 정의, 허용/금지 이형)
│  ├─ exercises.yaml                코드 과제, 정답 등록부
│  ├─ qa.yaml                       Q&A, FAQ와 뒷받침 Fact 테스트
│  ├─ sut-catalog.yaml              테스트 대상(정상/버그/뮤턴트) 등록부
│  ├─ sources.yaml                  upstream 인용 출처(경로, 줄, 해시)
│  ├─ release-map.yaml              릴리스 노트 항목 ↔ 장/API 매핑
│  ├─ practices.yaml                모범 사례(BP-###), 안티패턴(AP-###) 등록부와 시연 테스트 연결
│  ├─ gates.yaml                    검증 게이트 정의(수준별 검사 목록) → scripts/gates.json(생성)
│  ├─ api-scope.yaml                API 커버리지 범위, 제외 사유, arity 묶음
│  ├─ decisions.md                  결정 로그 (ADR-lite, D-###)
│  ├─ STYLE-GUIDE.md                문체, 장 템플릿, 명명, 태깅, 스니펫 규칙
│  ├─ templates\lab\                lab 뼈대 템플릿: csproj, Common\*.cs(공통 헬퍼), 스모크 테스트 → scaffold가 각 lab에 생성
│  └─ schemas\*.schema.json         도구가 C# 모델에서 생성 (편집기 검증용)
├─ book\
│  ├─ README.md                     표지, 학습 경로, 목차 (생성 블록 포함)
│  ├─ PLAN.md                       승인된 계획 사본 (/goal이 참조)
│  ├─ PROGRESS.md                   진행 SSOT
│  ├─ gate-log.jsonl                (수집형) 게이트 실행 기록: 결과, 커밋, 해시, 테스트 원장 기준선
│  ├─ TOC.md                        생성물 ← curriculum.yaml
│  ├─ chapters\Cnn-<slug>.md        C00~C34: 서술은 작성형, 표준 섹션은 생성 블록
│  └─ appendix\                     A(릴리스), B(API), E(용어집), F(FAQ), G(출처 색인), H(모범 사례 체크리스트)는 생성, C, D는 작성
├─ labs\                            장별 자기완결 실습 프로젝트: 1장 = 1 TUnit 프로젝트 (C00~C29, 7절)
│  ├─ Directory.Build.props         공통 빌드 설정 (코드는 공유하지 않음)
│  └─ C00-setup\ … C29-ai-and-test-gaps\   각각 Sut\ Common\ Examples\ Facts\ Exercises\ Solutions\ (Specs\)
├─ capstone\OrderFlow\              최종 실무 예제: 실무형 레이어드 솔루션 (Part 8, C30~C34, 7.6절)
├─ api\<version>\                   수집형 SSOT: CsCheck.<tfm>.api.txt, manifest.json, release-notes.json, usage.json, coverage.json
├─ tools\CsCheckBook.Tools\         scaffold, SSOT 검증, 렌더링, API 인벤토리, 커버리지, 교재 검증 CLI
├─ tools\CsCheckBook.Tools.Tests\   도구 골든 테스트 (렌더, 용어 린트, 커버리지 계산)
├─ scripts\                         실행 CLI (7.7절): build, test, exercise, list, check, gate, tool, api, clean, syntax.ps1, _common.ps1, chapters.json, gates.json(생성)
└─ CsCheckBook.slnx (생성, Part별 솔루션 폴더), global.json, Directory.Build.props, Directory.Packages.props, .editorconfig   빌드, 버전 SSOT
```

## 5. SSOT(단일 진실 원천) 체계
### 5.1 원칙
1. **하나의 사실은 한 파일만 소유한다.** 다른 곳에서는 ID로 참조하거나, 도구가 그 파일로부터 생성한다. 복사해 붙여 넣지 않는다.
2. **SSOT는 두 종류다.**
   - 작성형: 사람이나 에이전트가 편집한다. YAML 또는 MD.
   - 수집형: 도구가 외부(NuGet 패키지, 빌드된 코드)에서 수집하고 계산한다. JSON이며 직접 편집하지 않는다.
3. **생성물에는 표식을 단다.** 형식은 `<!-- GENERATED:<블록> from ssot/<파일> — 직접 수정 금지 -->…<!-- /GENERATED -->`이다. 내용을 고치려면 SSOT를 고친다. `render --verify`가 생성물이 최신인지 검사한다.
4. **스키마의 SSOT는 도구의 C# 모델 타입이다.**
   - `JsonSchemaExporter`로 `ssot/schemas/*.schema.json`을 생성한다. YAML 첫 줄의 `# yaml-language-server: $schema=…`로 편집기가 즉시 검증한다.
   - `ssot validate`는 타입과 교차 참조 규칙을 검사한다.
   - YAML 파서는 YamlDotNet을 쓴다.
5. **사실을 바꿀 때의 순서**: SSOT 수정 → `ssot validate` → `render` → 코드나 본문 수정 → `check`.

### 5.2 ID 규칙 (모든 교차 참조의 키)
| 대상 | 형식 | 예 |
|---|---|---|
| Part / 장 | `P1` / `C05` | `C14` |
| 학습목표 | `C05-O2` | |
| 코드 과제 | `C05-E3` | |
| Q&A(이해 확인) / FAQ | `C05-Q1` / `C05-F2` | |
| 용어 | `t:<영문-kebab>` | `t:shrinking`, `t:property-pbt` |
| 출처 | `src:<kebab>` | `src:gentests-abs-minvalue` |
| 테스트 대상 | `sut:<kebab>` | `sut:varint`, `sut:lru-cache` |
| 결정 | `D-001` | |
| 릴리스 항목 | `rel:<버전>#<번호>` | `rel:5.0.0#14` |
| 실무 예제 비즈니스 규칙 | `BR-###` | `BR-012` |
| 모범 사례 / 안티패턴 | `BP-###` / `AP-###` | `AP-003` |
| 게이트 기록 | `G-####` | `G-0042` |
| API 패밀리 | `api:<타입>.<멤버>` | `api:Check.Sample`, `api:GenInt.Positive` |

### 5.3 SSOT 목록
| SSOT | 소유하는 사실 | 생성, 소비처 | 핵심 검증 |
|---|---|---|---|
| **CLAUDE.md** (에이전트 운영 규칙) | 턴 루프, 게이트 의무, 금지 사항, 명령표, 코드, 글쓰기 규칙의 요지(세부는 SSOT 링크) | Claude Code 세션 컨텍스트(자동으로 읽힘) | 적힌 경로, 스크립트가 존재(ssot validate), 변경은 D-### |
| **book/PROGRESS.md** (진행) | 단계별 작업 체크리스트(ID), 현재 초점, 막힌 점, 다음 할 일 | /goal 매 턴의 시작과 끝 | 장 상태는 curriculum에만 둔다(중복 금지). 현재 상태, 게이트 기록, 마지막 검증 결과 블록은 생성물, 완료 표시에는 커밋, 게이트 ID가 있어야 함 |
| **ssot/glossary.yaml** (용어집) | 용어 ID, 한글 선호 표기, 영문, 코드 표기, 첫 등장 형식, 정의(한 줄), 설명, 허용 이형, **금지 이형**, 범주, 도입 장, 관련 용어, API, 근거 출처 | 부록 E(가나다순 + 영문 색인), STYLE-GUIDE 대역표, 장별 "새 용어" 박스, 본문 첫 등장 앵커 링크 | 5.4절 용어 린트 |
| **ssot/curriculum.yaml** (목차, 목표) | Part와 장(ID, slug, 제목, **project 경로, 추가 헬퍼**), 목적, 배경 요약, 선수 장, 학습목표(ID, 문장, API 패밀리), 도입 용어, 출처, 릴리스 참조, **장 상태**(planned → coded → verified → written), 학습 경로(입문/실무 빠른 경로/Spec 심화), 장 템플릿 섹션 목록 | TOC.md, README 목차, 장 머리 블록(목적, 목표, 배경, 새 용어), **장 프로젝트 scaffold, 장 README, CsCheckBook.slnx, scripts/chapters.json**, 계획 커버리지, usage의 장 매핑 | 목표 ID가 유일하고 통과 테스트에 연결됨, API 패밀리가 manifest에 존재, 장 파일 존재, 선수 장이 앞 순서 |
| **ssot/exercises.yaml** (과제) | 과제 ID, 장, 유형(A~E), 난이도, 목표, SUT, 제목, 설명, 힌트, 스텁/정답 테스트 FQN, 해설 요지, 기대 반례(B), 뮤턴트 목록(D) | 장 "코드 과제", "정답 해설" 블록, README 과제 색인 | 스텁은 [Explicit], 정답이 존재하고 통과, 유형별 규칙(B는 CsCheckException 단언, D는 MutantAssert, E는 Exhaustive 크기 고정) |
| **ssot/qa.yaml** (문답) | Q&A, FAQ ID, 장, 주제, 질문, 답, 사실 주장 여부(`claim`), 뒷받침 Fact 테스트 FQN, 관련 용어, API | 장 Q&A, FAQ 블록, 부록 F(주제별 통합 FAQ, 장 FAQ를 중복 없이 모음) | `claim: true`면 Fact 테스트가 있어야 하고 통과해야 함 |
| **ssot/sut-catalog.yaml** (테스트 대상) | SUT ID, 타입, 목적, 변형(정상/버그/뮤턴트), 버그 설명(정답 해설에만 노출), 사용 장, 과제 | 과제 블록, 정답 해설 | 타입이 해당 장 lab의 `Sut` 네임스페이스에 존재, 버그 변형마다 검출하는 정답 테스트 존재, 뮤턴트 전부 검출 |
| **ssot/sources.yaml** (원본 출처) | 출처 ID, reference 상대 경로, 줄 범위, 심벌(메서드명), **내용 해시**, 설명 | 본문 `[[src:ID]]` 링크, 부록 G | 파일과 범위가 존재하고 해시가 일치. 버전업 때 드리프트 목록을 내고 심벌로 줄 번호를 재고정 |
| **ssot/practices.yaml** (모범 사례) | BP-###(모범 사례), AP-###(안티패턴): 분야, 한 줄 규칙, 이유, 도입 장, 시연 테스트 FQN(안티패턴은 문제 재현과 고친 버전), 검증 방식(test 또는 process), 근거 출처, 관련 용어 | C28 체크리스트, 장별 "모범 사례, 함정" 블록, 부록 H | test 항목은 통과하는 시연 테스트(`[Property("Practice",…)]`)가 있어야 하고 process 항목은 출처가 있어야 함, 도입 장이 목차에 존재 |
| **ssot/release-map.yaml** (릴리스 매핑) | 릴리스 항목과 장, API 패밀리, 종류(추가/개선/수정/브레이킹)의 대응. 도구가 제안한 것을 큐레이션 | 장 "관련 릴리스" 블록, 부록 A(연표, 4.x→5.0 마이그레이션 표) | 5.0 브레이킹 항목이 전부 장에 매핑됨, 존재하는 항목만 참조 |
| **capstone/OrderFlow/docs/business-rules.md** (실무 예제 요구사항) | BR-### 규칙 문장, 근거, 범주. 실무 예제의 요구사항 원문 | Spec 요구사항의 id와 인용문, 테스트 `[Property("Rule","BR-012")]`, `test-strategy.md`(규칙 → 기법 매핑, 생성) | 모든 BR이 통과 테스트 1개 이상에 연결됨, Spec 인용문이 규칙서 문장과 일치 |
| **ssot/api-scope.yaml** (API 범위) | 제외할 API 패밀리와 사유 분류(obsolete-error, object/컴파일러 생성, 기계적 arity 묶음, 내부 보조) | coverage | 모든 제외에 사유가 있고, 존재하는 패밀리만 지정 |
| **ssot/gates.yaml** (게이트 정의) | 게이트 수준별 검사 목록과 통과 조건(5.8절) | `scripts/gates.json`(생성), `dotnet tasks.cs -- gate` | 해시가 1단계 기준선과 다르면 그 변경을 설명하는 D-###이 있어야 함 |
| **ssot/templates/lab/** (lab 뼈대) | lab csproj 뼈대, 공통 헬퍼 코드(Out, ShouldFail, MutantAssert, SpecAssert, LabSmokeTest) | 각 lab의 csproj와 `Common/` (scaffold가 생성 표식을 달아 복사) | `scaffold --verify`: 모든 lab의 Common이 템플릿과 같음 |
| **ssot/decisions.md** (결정 로그) | D-###: 맥락, 결정, 결과, 관련 ID. 목차 추가, 삭제, 제외, 용어 선택, 도구 대체 같은 판단 기록 | PLAN과 PROGRESS에서 참조 | ID 유일, 참조 무결성 |
| **ssot/STYLE-GUIDE.md** (문체, 규칙) | 문체(합니다체), 장 템플릿 섹션 순서, 코드, 테스트 명명, 태깅, 스니펫, 자리표시자 규칙 | verify-book의 판정 기준 | 템플릿 섹션 목록이 curriculum과 일치 |
| **빌드, 버전** (global.json, Directory.*.props) | SDK, TFM, CsCheck, TUnit, 도구 패키지 버전 | 본문의 버전 표기는 생성 블록으로만 | 본문에 버전 하드코딩 금지 |
| **scripts/*.ps1** (실행 절차) | 빌드, 실행, 검증 절차. 실행하는 dotnet 명령을 먼저 출력한다 | lab README와 C00의 실행 명령 블록(생성), /goal 완료 조건 | `scripts/chapters.json`이 최신(render --verify), 1단계 시나리오를 PS 5.1, 7에서 실행 |
| **코드** (labs/, capstone/) | 모든 예제, 정답 코드. `// <snippet id="…">` 영역 | MD 코드 블록(생성) | 스니펫 일치, 빌드, 테스트 |
| **수집형** book/gate-log.jsonl | 게이트 실행 기록(결과, 커밋, 해시, 테스트 목록) | PROGRESS 생성 블록, 장 상태 대조, 테스트 원장 | 덧붙이기만 하고 직접 편집하지 않음 |
| **수집형** api/<ver>/* | 공개 API(manifest, api.txt), 릴리스 노트 원문, 코드의 API 사용, 목표 태그(usage), 커버리지 | coverage, 부록 A, B, release-map 제안 | 직접 편집 금지(해시와 생성 표식으로 확인) |

### 5.4 용어집 SSOT 상세
- **항목 예**
  ```yaml
  - id: t:shrinking
    ko: 축소
    en: shrinking
    first_use: 축소(shrinking)          # 도입 장 첫 등장 형식
    code: [Size, shrinks]               # 관련 코드 표기, 메시지 토큰
    definition: 실패한 입력을, 실패를 유지한 채 더 단순한 입력으로 줄이는 과정
    description: |
      CsCheck는 Size가 더 작은 후보를 무작위로 생성해 실패하는지 확인하는 방식으로 축소한다 …
    allowed: [축소]
    forbidden: [슈링킹, 쉬링킹, 수축]
    category: pbt-core                  # pbt-core | cscheck | stats | concurrency | spec | dotnet | testing
    introduced_in: C03
    related: [t:seed, t:size, t:skipped, t:counterexample]
    api: [api:Check.Sample]
    sources: [src:comparison-integrated-shrinking]
  ```
- **충돌 용어를 먼저 확정한다.** 예를 들어 property는 세 가지로 갈린다.
  - PBT의 property는 `t:property-pbt` "속성"
  - C#의 property는 `t:property-csharp` "프로퍼티"
  - C#의 attribute는 `t:attribute-csharp` "특성"

  이렇게 나누어 "속성"이 두 뜻으로 쓰이지 않게 한다. Sample(메서드명은 그대로) / 표본, seed / 시드, spec / 명세, fault / 결함, conformance / 적합성, vacuous / 공허한 참도 같은 방식으로 정한다.
- **용어 린트** (`tools … terms`, `check`에 포함)
  - 대상: `book/**/*.md`(코드 블록 제외), `src/`, `tests/`의 `//`, `///` 주석
  - 금지 이형을 쓰면 오류다.
  - `introduced_in` 장에서 처음 등장할 때는 `first_use` 형식이어야 하고 용어집 앵커 링크가 있어야 한다. 아니면 오류다.
  - 굵게 쓴 용어와 "새 용어" 태그가 용어집에 없으면 미등록 용어로 처리한다. 최종 검사에서는 오류다.
  - 영문 단독 표기는 경고다. 한글 선호 표기가 있는데 영문만 쓴 경우이며, 코드 표기나 API 이름은 제외한다.
- **코드 표기**
  - 식별자는 `en`과 `code`를 기준으로 영어로 짓고, 주석에는 `ko`를 쓴다.
  - 테스트 메서드명은 영어로 짓고, 목표 ID는 속성(TUnit `[Property]`)으로 단다.
- **1단계 시드**: 약 100개 용어. curriculum의 모든 도입 용어와 충돌 용어를 포함한다.

### 5.5 수작업 SSOT 예 (curriculum / exercises / qa / sources)
```yaml
# curriculum.yaml (장 1개)
- id: C03
  part: P1
  slug: failure-shrinking-seed
  project: labs/C03-failure-shrinking-seed     # scaffold, render, 스크립트가 쓰는 경로
  helpers: []                                  # 기본(Out, ShouldFail, LabSmokeTest) 외 추가 헬퍼
  title: 실패, 축소, 시드 재현
  purpose: 실패를 읽고, 재현하고, 더 단순하게 만드는 법을 익힌다
  background: 예제 테스트의 실패와 달리 PBT의 실패는 생성된 입력이다. 재현성과 축소가 실무 가치를 결정한다 …
  prerequisites: [C02]
  objectives:
    - { id: C03-O1, text: "실패 메시지(seed, shrinks, skipped, total, 마지막 줄 반례)를 해석한다", api: [api:Check.Sample] }
    - { id: C03-O2, text: "seed: 와 CsCheck_Seed로 재현하고 축소를 이어 간다", api: [api:Check.Sample, api:Check.Seed] }
  terms: [t:shrinking, t:seed, t:skipped, t:counterexample]
  sources: [src:gentests-abs-minvalue, src:comparison-version-same]
  releases: [rel:5.0.0#14]
  status: planned
# exercises.yaml
- { id: C03-E1, chapter: C03, type: B, difficulty: 1, objectives: [C03-O1, C03-O2], sut: sut:abs-distance,
    stub: CsCheckBook.C03.Exercises.C03E1_AbsDistanceExercise.Find_Bug, solution: CsCheckBook.C03.Solutions.C03E1_AbsDistanceSolution.Find_Bug,
    expected_counterexample: "-2147483648" }
# qa.yaml
- { id: C13-F3, chapter: C13, kind: faq, topic: 실행 설정, question: "iter: 0이면 어떻게 되나요?",
    answer: "아무 반복도 실행하지 않고 통과합니다 …", claim: true,
    backed_by: CsCheckBook.C13.Facts.C13Facts.Iter0_Runs_Nothing_And_Passes }
# sources.yaml
- { id: src:gentests-abs-minvalue, path: Tests/GenTests.cs, lines: 489-494,
    symbol: Int_Finds_Math_Abs_Of_MinValue, sha256: "<1단계 계산>" }
```

### 5.6 PROGRESS.md 구조 (진행 SSOT)
```
# PROGRESS
<!-- GENERATED:status from curriculum.yaml + gate-log.jsonl -->  현재 단계, 장 상태 집계, 마지막 게이트 <!-- /GENERATED -->
## 현재 초점: 작업 ID / 장
## 단계별 체크리스트   S1-01 … S4-xx (ID, 완료 여부, 커밋, 게이트 ID)
## 막힌 점 / 결정 대기  (결정이 나면 decisions.md D-###로 옮김)
## 다음 할 일 (최대 5개)
<!-- GENERATED:gates from book/gate-log.jsonl -->  최근 게이트 10건 <!-- /GENERATED -->
<!-- GENERATED:last-check from tools check --summary -->  빌드, 테스트, 커버리지, 린트 수치 <!-- /GENERATED -->
```
- 장별 상태 표는 curriculum.yaml의 `status`에서 생성한 TOC.md에만 있다.
- 완료 표시([x])에는 커밋 해시가, 게이트가 걸린 작업에는 게이트 ID가 있어야 한다. 턴 게이트가 검사한다.

### 5.7 운영 규칙
- **운영 규칙의 SSOT는 루트 `CLAUDE.md`다**(5.9절). 아래는 그 요지다. 1단계에서 CLAUDE.md로 옮긴 뒤에는 CLAUDE.md에서만 바꾼다.
- **/goal 매 턴 시작**: CLAUDE.md와 PROGRESS.md를 읽고 `.\scripts\check.ps1 -Summary`로 현재 상태를 본 뒤, 다음 작업 1~2개를 고른다.
- **/goal 매 턴 끝**:
  1. SSOT를 갱신한다(새 용어, 출처, 과제, 문답, 모범 사례, 결정).
  2. `.\scripts\tool.ps1 render`를 실행한다.
  3. 작업한 장을 `.\scripts\build.ps1 -Chapter Cnn`과 `.\scripts\test.ps1 -Chapter Cnn`으로 확인한다.
  4. `dotnet tasks.cs -- gate --turn`을 통과시킨다. 실패하면 고치고 다시 돈다.
  5. PROGRESS를 갱신하고 작업 1개를 커밋 1개로 남긴다.
  6. 요약과 게이트 결과 표를 출력한다.
- **완료 단계마다 게이트를 통과해야 다음으로 넘어간다**(5.8절): 장을 마치면 장 게이트, Part를 마치면 Part 게이트, 단계를 넘어갈 때 단계 게이트.
- **선등록 규칙**
  - 새 용어는 먼저 glossary에 등록하고 쓴다.
  - 새 사실 주장은 qa(`claim`)와 Fact 테스트로 뒷받침한다.
  - upstream 인용은 sources에 등록한 뒤 `[[src:ID]]`로만 쓴다.
  - 판단이 필요한 변경은 decisions에 기록한다.
- **커밋**: 로컬 git에서 작업 1개(SSOT + 생성물 + 코드)를 한 커밋으로 만든다. 메시지는 Git 권고를 따른다(D-042): 제목 `area: 요약`, 본문에 무엇을, 왜, 트레일러 `Task:`, `Gate:`. push는 하지 않는다.

### 5.8 검증 게이트 (완료 단계마다 SSOT 준수를 스크립트로 검증)
/goal로 자동 진행하는 동안 실수가 쌓이지 않도록, 완료 단계마다 `dotnet tasks.cs -- gate`로 SSOT 준수와 코드 상태를 검증한다. 게이트를 통과하지 못하면 다음 작업으로 넘어가지 않는다.

- **게이트 수준**

  | 게이트 | 언제 | 명령 | 검사 내용 | 통과하면 |
  |---|---|---|---|---|
  | 턴 | 매 턴 끝, 커밋 전 | `dotnet tasks.cs -- gate --turn` | 정적 검사만(수십 초): ssot validate, render --verify, scaffold --verify, terms(변경 파일), 테스트 원장, reference 해시, PROGRESS 정합성, CLAUDE.md 경로 | 기록 |
  | 장 | 장 코드 완료(2단계), 장 본문 완료(3단계) | `dotnet tasks.cs -- gate --chapter C14 --promote verified` / `written` | 턴 검사 + 장 빌드, 테스트(정답 포함) + 장 계약 + (written이면) 그 장의 verify-book | 장 상태 승격 |
  | Part | Part의 모든 장이 승격된 뒤 | `dotnet tasks.cs -- gate --part P4` | Part 안 모든 장의 장 게이트 재실행(회귀 확인), Part 단위 용어 일관성, coverage 갱신 | Part 완료 기록 |
  | 단계 | 단계를 넘어갈 때 | `dotnet tasks.cs -- gate --stage 2` / `3` / `4` | 단계 종료 조건 전체. 2: 모든 장 verified, coverage --check 100% / 3: 모든 장 written, 전체 verify-book / 4: 전체 빌드, 테스트, Slow, `check --all` | 다음 단계 허용 |
  | 1단계 | 1단계 끝 | `dotnet tasks.cs -- gate --stage 1` | 1단계 완료 기준 + 기준선 기록(reference 해시, gates.yaml 해시, 테스트 원장) | 승인 요청 |
- **장 계약** (장 게이트가 그 장에 대해 검사하는 SSOT 연결)
  - 학습목표마다 그 목표 태그가 달린 통과 테스트가 1개 이상 있다.
  - 과제마다 [Explicit] 스텁과 통과하는 정답이 짝을 이룬다. 유형별 규칙(B: CsCheckException과 반례, D: MutantAssert, E: 크기 고정)을 지킨다.
  - `claim: true`인 문답마다 통과하는 Fact 테스트가 있다.
  - sut-catalog의 SUT가 존재하고, 버그 변형마다 그것을 잡는 정답 테스트가 있다.
  - 그 장에서 도입한 모범 사례, 안티패턴마다 시연 테스트가 있다.
  - 장이 주장한 API 패밀리를 그 장 코드가 실제로 쓴다(역방향 커버리지).
  - 인용한 출처가 sources에 있고 해시가 맞다. 새 용어는 glossary에 있다.
  - (C30~C34) BR마다 통과 테스트가 있고, Spec 인용문이 규칙서와 같다.
- **SSOT별 위반 검출표**

  | SSOT | 잡아내는 실수 | 검사 | 게이트 |
  |---|---|---|---|
  | 생성물 전부(TOC, README, 장 생성 블록, chapters.json, gates.json, slnx, Common) | 생성물을 직접 고침 | render --verify, scaffold --verify | 턴 |
  | glossary | 미등록 용어, 금지 이형, 첫 등장 형식 위반 | terms | 턴(변경 파일), 장, 단계 3 |
  | curriculum | 상태를 손으로 바꿈, 목표와 테스트 불일치 | 상태↔게이트 기록 대조, 목표 태그 | 턴, 장 |
  | exercises / qa / sut-catalog / practices | 짝 없는 과제, 근거 없는 사실 주장, 잡히지 않는 버그 변형, 시연 없는 모범 사례 | 장 계약 | 장 |
  | sources | 해시 불일치, 등록하지 않은 upstream 인용 | sources drift, 인용 형식 검사 | 턴, 장 |
  | release-map / api-scope | 없는 항목 참조, 사유 없는 제외, 브레이킹 미매핑 | ssot validate, coverage | Part, 단계 2 |
  | business-rules | BR과 테스트의 단절, Spec 인용문 불일치 | rules | 장(C30~C34) |
  | decisions / gates.yaml | 끊어진 참조, 결정 없는 게이트 정의 변경 | ssot validate, 해시 대조 | 턴 |
  | PROGRESS | 증거(커밋, 게이트 ID) 없는 완료 표시 | PROGRESS 정합성 | 턴 |
  | 테스트 코드 | 결정 없는 테스트 삭제, Skip 추가, 과제, Slow 밖의 [Explicit] | 테스트 원장 | 턴, 장 |
  | reference/ | 원본 수정 | 트리 해시를 1단계 기준선과 비교 | 턴 |
- **구현**
  - 게이트 정의의 SSOT는 `ssot/gates.yaml`(수준별 검사 목록)이다. render가 스크립트용 `scripts/gates.json`을 만든다.
  - `dotnet tasks.cs -- gate`이 정의된 단계(빌드, 테스트, 도구 검사)를 차례로 실행한다. 마지막에 `tool gate record`가 결과를 판정해 `book/gate-log.jsonl`에 기록하고, 통과하면 장 상태를 승격한다.
  - 기록 항목: 게이트 ID(`G-0001`), 수준과 대상, 시각, 커밋 해시와 작업 트리 상태, 검사별 결과, 테스트 수, gates.yaml, reference 해시.
  - 장 상태(`status`)는 게이트만 바꾼다. 손으로 바꾸면 ssot validate가 게이트 기록과 대조해 잡는다.
  - **테스트 원장**: 마지막으로 통과한 게이트의 테스트 목록(FQN, 태그)과 비교한다. 삭제와 Skip은 그것을 명시한 D-###(`removes:`)이 없으면 실패다. 승격된 장의 테스트 본문이 바뀌면 보고서에 표시한다.
  - **회귀 강등**: Part, 단계 게이트에서 이미 승격된 장이 깨지면 그 장을 coded로 강등하고 PROGRESS에 재작업 항목을 만든다.
- **실패하면**
  1. 게이트는 실패 항목을 파일, ID와 함께 출력하고 exit 1로 끝난다. 상태 승격과 다음 작업 진행은 막힌다.
  2. 원인을 고치고 같은 게이트를 다시 돈다.
  3. 같은 게이트가 3번 연속 실패하면 PROGRESS의 "막힌 점"에 기록하고 접근을 바꾼다. 계획을 바꿔야 하면 D-###으로 결정한다.
  4. 게이트 정의나 검사 도구를 완화해서 통과시키지 않는다. gates.yaml의 해시가 기준선과 다르면, 그 변경을 설명하는 D-###이 새 해시를 참조할 때까지 모든 게이트가 실패한다.

### 5.9 CLAUDE.md (에이전트 운영 지침)
- **역할**: 루트 `CLAUDE.md`는 Claude Code가 세션마다 자동으로 읽는 운영 지침이다. /goal 자동 진행과 컨텍스트 압축 뒤 재개가 이 문서에 기대므로, 운영 규칙(턴 루프, 게이트 의무, 금지 사항)의 SSOT로 둔다.
- **원칙**
  - 사실은 복사하지 않고 SSOT 경로를 가리킨다.
  - 짧게 유지한다(150줄 이하 목표).
  - 바꿀 때는 D-###으로 기록한다.
  - `ssot validate`가 CLAUDE.md에 적힌 경로와 스크립트 이름이 실제로 있는지 검사한다.
- **구성**
  1. 프로젝트 한 줄 소개와 폴더 지도
  2. 시작 절차: PROGRESS.md 읽기 → `check.ps1 -Summary` → 다음 작업 고르기
  3. SSOT 지도 요약과 변경 순서(SSOT 수정 → validate → render → 코드 → gate)
  4. 매 턴 루프와 게이트 의무(5.7, 5.8절의 요지), 게이트 실패 시 절차
  5. 명령표: `scripts/*.ps1`
  6. 코드 규칙: lab 자기완결(파일 공유 금지), 폴더, 네임스페이스, 태그, 스니펫, 파일마다 `using CsCheck;`, `Sut/` 의존 규칙, 과제 [Explicit], Slow 규약
  7. 글쓰기 규칙: 합니다체, 용어집 표기, `[[src:ID]]` 인용, 버전 하드코딩 금지. 자세한 것은 STYLE-GUIDE로 연결한다
  8. 금지 사항: reference/ 수정, 생성물 직접 수정, 테스트 삭제, Skip, 속성 약화, 게이트 완화, push, 비밀 커밋
  9. 커밋 규칙: 작업 1개 = 커밋 1개, 메시지 형식, 게이트 ID
  10. 환경 메모: PowerShell 5.1/7 공통 문법과 BOM, 실행 정책, SDK 11(.NET 11, C# 15), Release 기본

## 6. 학습 목차 초안
1단계에서 `curriculum.yaml`에 장마다 목적, 목표, 배경을 작성하고, 2단계에서 코드로 보강해 확정한다. 각 장의 원본 출처 경로는 `reference/CsCheck/` 기준이다.

### Part 0. 시작하기
- **00 교재 안내와 실습 환경**
  - 목표:
    - 솔루션 구성(장마다 자기완결 lab), `scripts/*.ps1`로 장 빌드, 실행, 과제 실행
    - 스크립트가 출력하는 dotnet 명령 읽기: `dotnet test --project` + `--treenode-filter`, [Explicit] 과제 규칙, 실행 정책
    - `writeLine`을 TUnit 출력에 연결하기, Release로 실행하는 이유
    - SSOT와 용어집 사용법(학습자용)
  - 출처: AGENTS.md, Tests/TUnitX.cs

### Part 1. Property-based testing 첫걸음
- **01 기존 테스트의 한계와 PBT가 필요한 이유**
  - 목표:
    - 예제 기반 테스트가 보장하는 것과 놓치는 것: 작성자가 떠올린 입력만 검사한다(선택 편향), 경계값을 빠뜨린다, 입력 조합이 폭발한다, 테스트와 구현이 같은 오해를 공유한다
    - 통과하는 예제 테스트와 100% 라인 커버리지가 있어도 버그가 남는 사례를 코드로 확인한다: 중간값 계산의 정수 오버플로, 서로게이트 쌍을 자르는 문자열 절단
    - 뮤턴트로 테스트 강도를 비교한다: 예제 테스트가 놓친 뮤턴트를 속성 하나가 모두 잡는다
    - PBT가 더하는 것(규칙 서술, 입력 자동 탐색, 축소, 시드 재현)과 비용, 예제 테스트가 더 나은 경우
    - CsCheck가 지원하는 테스트 스타일 지도(random, model-based, metamorphic, parallel, regression, performance, spec)와 이 교재의 학습 경로
  - 배경: QuickCheck에서 FsCheck/Hedgehog를 거쳐 CsCheck까지
  - 출처: docs/GettingStarted.md("Why use CsCheck alongside normal unit tests?", "When should I use CsCheck?"), docs/Why.md, docs/Comparison.md, README
- **02 예제에서 규칙으로: 첫 속성**
  - 목표:
    - 예제 테스트를 규칙으로 바꾼다: "규칙을 서술하고 입력은 생성기에 맡긴다"
    - `Gen<T>`와 `Sample`, bool 반환 형태와 예외 형태, 기본 100회
    - 첫 왕복 테스트, 찾은 반례를 이름 있는 예제 테스트로 남기는 보완 관계
  - 출처: GettingStarted.md, FizzBuzzTests
- **03 실패, 축소, 시드 재현**
  - 목표:
    - 실패 메시지 해석, `seed:`와 `CsCheck_Seed`, 축소 이어가기
    - `print:`, InnerException(5.0)
    - 반례를 예제 테스트로 승격, Where로 다른 종류의 반례 찾기
  - 출처: GenTests.cs:489, Comparison.md, CheckTests.cs:333-346
- **04 좋은 속성 찾기: 패턴 카탈로그**
  - 목표:
    - 패턴: 왕복, 불변식, 멱등, 오라클, 귀납, 대수 법칙(부동소수 함정), 답 먼저 생성, "예외 없음"
    - 함정: 동어반복, 공통 버그 맹점, 속성 약화 금지
    - 오라클 자체를 검증하기 (BigRational 버그 사례)
  - 출처: ArraySerializerTests, HashTests, CheckTests.cs:18-77, SolveRootTests, MathXTests, Allocator_Tests

### Part 2. 생성기(Gen) 완전 정복
- **05 기본 생성기와 값 분포**
  - 목표:
    - 정수: `[min,max]`, Uniform, Positive, NonNegative, 5.0 분포(극값 약 1/64)
    - 실수: 기본 범위, 4종 혼합 분포, Unit, OneTwo, Special
    - Char/String, 날짜, 시간, Guid, Bool, Enum<T>
    - `Gen.Single` 이름 혼동
- **06 컬렉션 생성기**
  - 목표:
    - Array/List/HashSet/ArrayUnique/Array2D/Dictionary/SortedDictionary
    - 길이 지정과 Nonempty, 기본 길이 0~127, 길이가 먼저 축소됨
    - 유일 컬렉션의 한계, 확장 속성에는 `using CsCheck` 필요
- **07 조합 I**
  - 목표:
    - Select: 생성기 2~16개, 튜플 2~8개, 중첩
    - Where: WhereLimit, 필터 대신 생성으로 대체
    - OneOf/Frequency로 경계값 주입
    - `Const(값)`과 `Const(팩토리)`, Null/Nullable
- **08 조합 II**
  - 목표:
    - SelectMany와 의존 생성(5.0부터 IGen<R> 반환 가능)
    - LINQ 쿼리 구문과 축소 순서, 튜플 분해
    - Shuffle/ShuffleSelect, Clone
- **09 도메인 모델, 재귀, 경계 생성**
  - 목표:
    - record 도메인 생성기 라이브러리(ModelGen), 구성 vs 필터
    - Recursive(깊이 제한, JSON), Recursive+GenMap(BinHeap)
    - 동점과 "같은 값 다른 표현" 생성
- **10 분포 확인**
  - 목표:
    - classify(표, '/' 중첩), 1%짜리 형태를 놓칠 확률
    - Check.ChiSquared(`iter:1, time:-2`)
    - `gen.Single()`로 미리보기
- **11 사용자 정의 생성기**
  - 목표:
    - `Generate(PCG, Size?, out Size)` 규약
    - PCG 공개 멤버, Size와 min 기반 조기 중단
    - 결정론, Gen.Seed, IGen<T> 공변성

### Part 3. 엔진 원리와 운영
- **12 축소의 원리**
  - 목표:
    - 병렬 워커와 공유 최소값, skipped
    - Arb 방식, 트리 방식과 비교, 축소 이어가기
    - Shrinking Challenge 13문제
- **13 실행 설정, CI, 로깅**
  - 목표:
    - iter/time/seed/threads 우선순위, `Check.*` 속성과 `CsCheck_*` 환경변수 12종
    - 5.0의 설정 검증, `iter:0` 함정, `threads:1`이 필요한 경우
    - 장시간 실행 전략
    - logger:와 Tyche, 사용자 정의 ISampleLogger

### Part 4. 상태가 있는 시스템
- **14 모델 기반 테스트**
  - 목표:
    - SampleModelBased와 Operation<A,M>
    - Check.Equal 의미론과 EqualUnordered
    - 반환값은 연산 내부에서 검사, print*, classify 연산 커버리지
- **15 메타모픽 테스트**
  - 목표:
    - SampleMetamorphic, 관계 카탈로그
    - Sample 기반 메타모픽(재정렬, 부호 대칭, Alabama paradox), 공통 버그 맹점
- **16 병렬, 동시성 테스트**
  - 목표:
    - 선형화 가능성, SampleParallel(순차 0~10 + 병렬 2~5)
    - replay와 스레드 접미사 시드, 모델 버전, 경쟁 조건 버그 사냥
- **17 비동기 코드 테스트**
  - 목표:
    - SampleAsync, SampleModelBasedAsync/GenOperationAsync
    - single-flight 캐시 검증, async Operation이 금지된 이유

### Part 5. 회귀, 동등성, 성능
- **18 회귀 테스트**
  - 목표:
    - Single(pred)로 시드를 얻고 Single(pred, seed)로 고정, SingleLimit
    - Check.Hash: 부트스트랩, 반올림, 로컬 캐시, 첫 차이
    - Hash.Add, HashStream
- **19 동등성 계약 테스트**
  - 목표:
    - Equality 3단계, Compared/Ignored(세터 오버로드 함정)
    - 완전성, IEqualityComparer, Case/Union, C# 15 union 타입(UnionFields)
    - CompareTo는 Sample로 검증
- **20 성능 테스트**
  - 목표:
    - Faster: 부호 검정, sigma, 출력 해석
    - repeat/timeout/raiseexception, EqualSkip, IInvoke, FasterAsync
    - JIT 티어링과 warmUp, allocAll, 측정 위생
- **21 복잡도, 인과 프로파일링**
  - 목표:
    - Check.BigO(문서화 안 됨)
    - Causal.Profile/Region과 Result 해석, MedianEstimate

### Part 6. 명세(Spec) 테스트
- **22 Spec 입문**
  - 목표:
    - 문서를 요구사항으로, 요구사항을 상태 기계로
    - From/Action/Terminal/Invariant/Reachable/Never/Rule, 불변 record, 포화 카운터
    - Exhaustive 리포트, 크기 고정 단언, Mermaid
  - 출처: SpecIntroTests
- **23 요구사항 심화**
  - 목표:
    - Response/Precedes/NeverAfter(until 함정)/AtMost와 over, 예산
    - 진행 요구, `Exhaustive(out)`, Spec.Sample, Boundary
    - 사용자 정의 Equals와 대칭 축소의 위험
- **24 결함 주입**
  - 목표:
    - Fault, Faults/SampleFaults, FaultOutcome
    - CaughtBy, Unexercised, 안티-퇴화 쌍
- **25 구현 적합성**
  - 목표:
    - 의존 방향: 구현 → 명세 → 테스트
    - Conform, ConformExhaustive(clone:), 비결정성
    - GenTrace/Trace/Transition/SpecViolation
- **26 Spec 사례 연구**
  - 목표:
    - BlockingQueue, Fencing, RefreshCache, AlternatingBit, FIX, Disruptor, EWD998, SpecScale를 읽어 나가는 가이드
    - 축소판 재구현 과제

### Part 7. 실전 모범 사례와 생태계
- **27 실전 도입 전략**
  - 목표:
    - 기법 선택표: 문제 유형별로 Sample, ModelBased, Metamorphic, Parallel, Hash, Faster, Spec 중 무엇을 쓰는가
    - 기존 테스트 스위트에 PBT를 들이는 순서, 예제 테스트와의 공존
    - 통과를 믿는 법: 장시간 실행, 뮤턴트
    - 리팩터링 안전망: 구버전 오라클 + Faster
- **28 PBT, CsCheck 모범 사례와 안티패턴**
  - 목표:
    - 모범 사례 체크리스트(BP-###)를 분야별로 익힌다: 속성 설계, 생성기 설계, 실패 처리와 재현, 실행 예산과 CI, 상태, 동시성, 회귀, 성능, Spec, 코드 구성, 명명, 리뷰
    - 안티패턴(AP-###)마다 문제를 코드로 재현하고 고친 버전과 비교한다: 동어반복 속성, 구현을 복제한 오라클, 과도한 Where, 분포를 확인하지 않은 생성기, 비결정적 SUT(시계, 전역 난수), 반복 사이 공유 상태, 실패한 속성 약화, Debug 빌드 성능 측정
    - upstream 권고(AGENTS.md, llms.txt, 플러그인 스킬)를 체크리스트로 정리한다
    - 리뷰 체크리스트로 약한 테스트 모음을 진단하고 고친다(과제)
  - 출처: AGENTS.md, llms.txt, plugins/cscheck/skills/*, docs/GettingStarted.md, README
- **29 AI 에이전트와 테스트 갭**
  - 목표:
    - llms.txt/AGENTS.md, 플러그인 스킬 3종
    - uncovered/candidates/mutants로 SUT의 갭을 측정하는 실습 (선택 실행)

### Part 8. 최종 실무 예제: 주문 처리 서비스 OrderFlow
실무형 레이어드 솔루션(7.6절)에 앞의 모든 기법을 적용한다. 요구사항의 원천은 `business-rules.md`의 BR-###이다.
- **30 실무 예제 개요와 테스트 전략**
  - 목표:
    - 비즈니스 규칙서를 읽고 솔루션 구조를 이해한다
    - 규칙마다 검증 기법을 고르는 표를 작성한다 (Sample/ModelBased/Metamorphic/Parallel/Equality/Hash/Faster/Spec)
    - 도메인 생성기 라이브러리(`OrderFlow.Testing`)를 설계한다
    - CI 계획: 빠른 스위트와 야간 장시간 실행
- **31 도메인 계층 검증**
  - 목표:
    - Money/Quantity/Sku 값 객체의 Equality 계약
    - 가격, 할인, 세금 속성
      - 불변식: 주문 합계 = 라인 합, 할인 ≤ 금액
      - 오라클: decimal 기준 계산
      - 메타모픽: 라인 순서, 분할, 병합
    - 할인 배분의 합계 보존과 단조성, 반올림 경계(1m과 1.00m)
    - 가격 엔진 회귀(Single + Hash)
- **32 애플리케이션, 인프라 계층: 상태, 동시성, 영속성**
  - 목표:
    - 재고 예약의 모델 기반 테스트
    - 동시 예약 선형화: 초과 예약 버그 사냥
    - 비동기 저장소와 single-flight 캐시
    - JSON DTO 왕복
    - EF Core + SQLite 저장소 왕복: decimal, DateTimeOffset, 정렬, 대소문자 같은 표현 함정
- **33 주문 수명주기 명세와 적합성**
  - 목표:
    - 규칙서를 Spec으로 옮긴다 (인용문 = BR 문장)
    - Exhaustive로 증명한다
    - Faults와 CaughtBy로 요구사항이 충분한지 확인한다
    - ConformExhaustive로 실제 `OrderService`가 명세를 따르는지 검증한다
    - Mermaid 상태도를 문서에 넣는다
- **34 API 계약, 성능, 운영과 회고**
  - 목표:
    - Minimal API 계약 테스트: WebApplicationFactory에 생성된 요청을 보내 왕복, 멱등 키, 검증 오류 응답을 확인한다
    - Faster로 최적화를 검증하고, BigO로 복잡도 회귀를 막는다
    - CI 운영: 시드 재현 절차, 반례를 예제 테스트로 승격
    - mutants.cs로 테스트 강도를 측정하고 회고한다

### 부록
- **A** 버전 역사와 마이그레이션 (생성: release-notes + release-map)
- **B** 공개 API 레퍼런스, 커버리지 (생성)
- **C** 치트시트
- **D** 라이브러리 비교
- **E** 용어집 (생성: glossary)
- **F** 통합 FAQ (생성: qa)
- **G** 출처, upstream 예제 색인 (생성: sources)
- **H** 모범 사례, 안티패턴 체크리스트 (생성: practices)

## 7. 장별 코드(프로젝트) 구성
### 7.1 구성 원칙
- **1장 = 1 자기완결 실습 프로젝트** (`labs/Cnn-<slug>/`, TUnit 테스트 프로젝트 하나)
  - 그 장의 테스트 대상(SUT), 공통 헬퍼, 예제, Fact, 과제, 정답, (Part VI는) 명세를 모두 장 폴더 안에 둔다.
  - **lab끼리는 파일을 공유하지 않는다.** 공유 코드 폴더, lab 사이의 프로젝트 참조, 폴더 밖 파일을 끌어오는 링크(`<Compile Include="../…" />`)를 모두 두지 않는다. 장 폴더 하나만 열면 되고, 다른 장이 깨져도 그 장은 빌드, 실행된다. `scaffold --verify`가 csproj와 컴파일 항목을 검사해 이를 강제한다.
  - 빌드 설정과 패키지 버전만 루트와 `labs/`의 `Directory.*.props`에서 상속한다(버전 SSOT).
  - usage 분석이 프로젝트 하나를 장 하나에 매핑한다.
- **공통 헬퍼는 템플릿에서 생성한 복사본이다.**
  - 원본은 `ssot/templates/lab/Common/*.cs` 하나다. `scaffold`가 각 lab의 `Common/`에 복사하고 첫 줄에 `// GENERATED from ssot/templates/lab/Common/<파일> — 직접 수정 금지` 표식을 단다.
  - `<auto-generated>` 표식은 쓰지 않는다. 그 표식이 붙으면 nullable 문맥이 꺼져 경고가 나고, TreatWarningsAsErrors에서 빌드가 깨진다.
  - 장마다 필요한 헬퍼만 받는다. 기본은 `Out`, `ShouldFail`, `LabSmokeTest`이고 추가분은 curriculum의 `helpers:`로 정한다(7.5절 표).
  - `scaffold --verify`가 모든 복사본이 템플릿과 같은지 검사한다.
- **앞 장의 코드가 필요하면 복사한다.** 예를 들어 C24는 C22, C23의 명세에 결함을 주입하므로 그 명세의 복사본을 자기 폴더에 두고, 머리 주석에 원본 장을 적는다. 각 장을 독립적으로 완결시키려는 선택이며 D-###으로 기록한다.
- **의존 방향**: 구현(`Sut/`) → 명세(`Specs/`) → 테스트. upstream AGENTS.md의 규칙과 같다. 한 프로젝트 안이라 컴파일러가 막아 주지 않으므로 `scaffold --verify`가 검사한다(`Sut/` 파일은 CsCheck, TUnit 심벌을 참조하지 않는다).
- **Part VIII은 실무형 솔루션 구조를 그대로 쓴다** (7.6절). capstone 안에서는 실무처럼 프로젝트를 나누되, capstone 밖과는 아무것도 공유하지 않는다.
- **뼈대와 목록은 SSOT에서 생성한다.**
  - `scaffold`: curriculum.yaml과 템플릿으로 장 프로젝트, 폴더, Common, 스모크 테스트를 만든다. 멱등이며 작성된 파일은 덮어쓰지 않는다.
  - `render`: 장 README, `CsCheckBook.slnx`(Part별 솔루션 폴더), `scripts/chapters.json`을 만든다.
- **C# 15 코드 규칙**: 모든 lab, capstone, 템플릿, 도구 코드는 C# 15 최신 문법으로 쓴다. 컬렉션 식과 `with(...)` 인자, `union`, `closed` 계층, `extension` 블록(확장 인덱서 포함), 레이블 `break`/`continue`, `field` 키워드, null 조건 대입을 쓰고 옛 문법은 빌드 오류 또는 `tool csharp` 오류로 막는다(D-017, `ssot/STYLE-GUIDE.md` 3절).

### 7.2 장 프로젝트 내부 구조와 명명
```
labs\C14-model-based\
├─ C14-model-based.csproj   <ChapterId>C14</ChapterId>만 둔다. 나머지는 labs\Directory.Build.props에서 상속
├─ README.md                (생성) 학습목표, 실행 명령(scripts), 파일 지도, 교재 장 링크
├─ Sut\         RingBuffer.cs, SieveLruCache.cs, SieveLruCacheBug1.cs …   namespace CsCheckBook.C14.Sut        CsCheck, TUnit 미참조
├─ Common\      Out.cs, ShouldFail.cs, MutantAssert.cs, LabSmokeTest.cs    namespace CsCheckBook.Common         생성, 수정 금지
├─ Examples\    RingBufferModelBasedExamples.cs                            namespace CsCheckBook.C14.Examples   항상 green
├─ Facts\       C14Facts.cs                                                namespace CsCheckBook.C14.Facts      Q&A/FAQ 사실 검증
├─ Exercises\   C14E1_RingBufferExercise.cs                                namespace CsCheckBook.C14.Exercises  [Explicit] 스텁
├─ Solutions\   C14E1_RingBufferSolution.cs                                namespace CsCheckBook.C14.Solutions  정답, 스포일러 주의
└─ Specs\       (Part 6 장만) <이름>Spec.cs + <이름>SpecTests.cs           namespace CsCheckBook.Cnn.Specs
```
- **공통 헬퍼** (`ssot/templates/lab/Common/`, 모두 `internal`)

  | 헬퍼 | 역할 | 참고한 upstream 코드 |
  |---|---|---|
  | `Out` | `writeLine:` 출력을 TUnit 테스트 출력으로 보낸다 | `Tests/TUnitX.cs`의 `TUnitX.WriteLine` |
  | `ShouldFail` | 실패 시연과 B 유형 정답용. `CsCheckException`을 단언하고 메시지(seed, shrinks, 반례)를 출력해 테스트는 green으로 둔다 | `Tests/GenTests.cs:492`의 `Assert.Throws<CsCheckException>` 패턴 |
  | `MutantAssert` | D 유형. 같은 속성이 정상 구현에서는 통과하고 뮤턴트에서는 모두 실패하는지 단언한다 | (없음) |
  | `SpecAssert` | E 유형. Exhaustive 리포트의 상태, 전이 수 고정과 CaughtBy 표를 단언한다 | `Tests/Specs/SpecIntroTests.cs`의 리포트 단언 |
  | `LabSmokeTest` | 장마다 테스트가 1개 이상 있게 한다(MTP 종료 코드 8 방지). ChapterId 메타데이터가 폴더 이름과 맞는지 확인한다 | (없음) |
- **클래스 이름**: `<주제>Examples`, `C14E1_<주제>Exercise`와 `…Solution`(같은 과제는 같은 접두사), `CnnFacts`. SUT 변형은 `<이름>Bug1`, `<이름>Mutants.All`.
- **메서드 이름**: 영어 `<행동>_<조건>`. 과제와 정답은 같은 메서드 이름을 쓴다(짝 검증에 사용).
- **태그**
  - `[Property("Objective","C14-O2")]`
  - `[Property("Exercise","C14-E1")]`: 스텁과 정답 모두. 스크립트가 과제 하나를 고를 때 쓴다
  - `[Property("Qa","C14-F2")]`
  - `[Property("Practice","AP-003")]`: 모범 사례, 안티패턴 시연 테스트
  - `[Property("Rule","BR-012")]`, `[Property("Chapter","C31")]` (Part 8)
  - `[Category("Slow")]` + `[Explicit]`
- **스니펫**: `// <snippet id="C14-ringbuffer-model">` … `// </snippet>`
- **`using CsCheck;`는 파일마다 명시한다.** global using을 쓰지 않는 것은, 확장 속성에 using이 필요하다는 점(CS1061)을 C06에서 가르치기 때문이다.

### 7.3 공통 빌드 설정 (`labs/Directory.Build.props`)
- `net11.0`, `LangVersion 15`(고정, 다른 값이면 빌드 오류), `OutputType Exe`(TUnit), `IsTestProject`, Nullable, ImplicitUsings, TreatWarningsAsErrors, `EnforceCodeStyleInBuild`(최신 문법 IDE 규칙을 빌드 오류로)
- `TieredCompilation=false`: Faster 결과를 안정시킨다
- TUnit, CsCheck 패키지 참조. 버전은 `Directory.Packages.props`에서 중앙 관리한다. 프로젝트 참조는 없다
- `ChapterId`를 AssemblyMetadata로 넣는다. usage 분석의 장 매핑과 `LabSmokeTest`에 쓴다
- 루트 `.editorconfig`: C# 규칙, `*.ps1`은 UTF-8 BOM

### 7.4 SUT 설계 규칙 (`labs/Cnn-*/Sut/`)
- 변형이 있는 SUT는 **인터페이스 + 구현** 형태로 둔다: `RingBuffer`(정상), `RingBufferBug1`(버그), `RingBufferMutants.All`(뮤턴트 목록).
- 같은 속성을 모든 변형에 돌릴 수 있게 한다. `MutantAssert`와 `ShouldFail`이 이것을 사용한다.
- 버그 설명은 `sut-catalog.yaml`과 정답 해설에만 둔다. 이름에 버그 내용을 넣지 않는다(번호만). 버그 사냥 과제는 블랙박스로 다루도록 안내한다.
- Spec의 대상 구현은 `Sut/`에, 명세는 `Specs/`에 둔다(구현은 명세를 모른다).

### 7.5 장별 프로젝트 표
`C00-setup` 형식의 폴더 이름은 `labs/` 아래에 둔다. 과제 열의 A~E는 8절의 유형이며, ×뒤 숫자는 개수다. 추가 헬퍼 열은 기본 헬퍼(`Out`, `ShouldFail`, `LabSmokeTest`) 외에 받는 것이다.

| 장 | 프로젝트 | 주요 SUT (`Sut/`) | Examples 구성 | 과제 | 추가 헬퍼 | 특이 설정 |
|---|---|---|---|---|---|---|
| C00 | C00-setup | (없음) | 첫 Sample, writeLine 출력, 스크립트와 필터 실행 | A | (없음) | C00-E1은 1단계에서 파이프라인 검증용으로 먼저 만든다 |
| C01 | C01-why-pbt | Midpoint(정수 오버플로), TextTruncate(서로게이트 쌍 절단) | 통과하는 예제 테스트, 같은 SUT에 속성 적용, 예제 테스트와 속성의 뮤턴트 검출 비교표 | A, D | MutantAssert | 커버리지 시연은 `.\scripts\test.ps1 -Chapter C01 -Coverage` |
| C02 | C02-from-examples-to-rules | StringCodec, FizzBuzz | 예제 테스트를 속성으로 바꾸기, 첫 왕복, bool 형태와 예외 형태 | A×2, B | (없음) | (없음) |
| C03 | C03-failure-shrinking-seed | AbsDistance(MinValue 버그), VersionTriple | 실패 읽기, 시드 재현, 축소 이어가기, print, 반례 승격 | B×2, A | (없음) | 실패 시연은 `ShouldFail`로 감싸 green 유지 |
| C04 | C04-property-patterns | Varint, RunLength, Slug, 정렬 변형, Fraction, QuadraticSolver, Allocator | 패턴별 클래스 9개(왕복 ~ 오라클 검증) | A×2, B, D | MutantAssert | (없음) |
| C05 | C05-primitive-generators | Percent, Clamp, DateRange(윤년) | 정수, 실수(Special), Char/String, 날짜, Enum/Guid, Single 혼동 | C, B×2 | (없음) | 분포 표는 Out으로 출력 |
| C06 | C06-collection-generators | Dedupe, TopK, MatrixOps | 컬렉션 종류별, 길이, Nonempty, 유일 컬렉션 한계 | A, B, C | (없음) | CS1061은 문서로만 다룸 |
| C07 | C07-combinators-1 | ShippingFee(경계값) | Select의 인자 수와 중첩, Where vs 구성, OneOf/Frequency, Const, Null | A, B, C | (없음) | (없음) |
| C08 | C08-combinators-2 | IntervalMerge, Scheduler | SelectMany, 쿼리 구문 축소 순서, 튜플, Shuffle/ShuffleSelect, Clone | A, B, D | MutantAssert | (없음) |
| C09 | C09-domain-and-recursive | Portfolio(축약), ExprTree, Json | ModelGen 라이브러리, 구성 vs 필터, Recursive, GenMap(BinHeap), 동점, 표현 차이 | A, B, C | (없음) | (없음) |
| C10 | C10-distribution | ReservoirSampler(편향 버그) | classify 표, 중첩 라벨, ChiSquared, 미리보기 | C×2, B | (없음) | 통계 테스트는 `iter:1, time:-2` |
| C11 | C11-custom-generators | SemVer, IPv4 | GenPercent(단말), GenSemVer(합성 + min), PCG, Size 순서, Seed | C, A, D | MutantAssert | (없음) |
| C12 | C12-shrinking | 챌린지 대상 함수들 | 몬테카를로 축소, skipped, 이어가기, 챌린지(축소 품질 단언) | A×3 | (없음) | 일부 Slow |
| C13 | C13-settings-ci-logging | CultureParser | 우선순위, 환경변수, iter:0, threads:1, Tyche, 사용자 정의 로거 | A, B | (없음) | 환경변수는 정적 생성자에서 읽히므로 자기 실행 파일을 환경변수와 함께 자식 프로세스로 다시 실행해 검증 |
| C14 | C14-model-based | RingBuffer, SieveLruCache(버그 변형), SortedBag | 기본, Equal 의미론, 반환값 검사, classify, print | A, B×2, D | MutantAssert | (없음) |
| C15 | C15-metamorphic | MapLike, DiscountAllocator, SearchIndex | SampleMetamorphic, 관계 카탈로그, Sample 기반 메타모픽 | A×2, B | (없음) | (없음) |
| C16 | C16-parallel | RacyCounter/AtomicCounter, LockFreeStack(버그) | 선형화, 기본, 모델 버전, replay와 스레드 시드 | B×2, A | (없음) | 일부 Slow |
| C17 | C17-async | SingleFlightCache, AsyncRepository | SampleAsync 형태들, ModelBasedAsync, 스탬피드 | A, B | (없음) | (없음) |
| C18 | C18-regression | PricingEngine(+리팩터링판) | Single 고정, Hash 부트스트랩, 반올림, HashStream, 첫 차이 | A, B | (없음) | Hash 캐시는 테스트마다 정리하고 격리 |
| C19 | C19-equality | Money, OrderLine(Ignored 버그), Shape(Either) | 기본, Compared/Ignored, 세터 함정, Comparer, Case/Union, CompareTo | B×2, A | (없음) | C# 15 union 타입은 이 lab에서 UnionFields로 다룬다 |
| C20 | C20-performance | SumLoop/Linq, Builder, MapSlim | Faster 기본, 출력 해석, repeat/timeout, EqualSkip/IInvoke, FasterAsync, JIT | A×2 | (없음) | Release 필수, `raiseexception:false`, Slow |
| C21 | C21-bigo-and-causal | Dedupe(선형/이차), 영역이 있는 파이프라인 | BigO 추정, Causal.Profile | A×2 | (없음) | Slow |
| C22 | C22-spec-intro | OrderLifecycle, TrafficLight | Specs: Exhaustive, 크기 고정, Mermaid | E×2 | SpecAssert | (없음) |
| C23 | C23-spec-requirements | VendingMachine, RetryPolicy | Response, Precedes/NeverAfter, AtMost over, Exhaustive(out), Sample, Boundary | E×2, B | SpecAssert | (없음) |
| C24 | C24-spec-faults | (없음, `Specs/`에 C22, C23 명세 복사본) | 결함 표, CaughtBy, SampleFaults, 안티-퇴화 | E×2 | SpecAssert | 복사본 머리 주석에 원본 장 표기 |
| C25 | C25-spec-conformance | BoundedQueue(정상 + off-by-one) | Conform, ConformExhaustive(clone), 비결정성, GenTrace | E, B | SpecAssert | (없음) |
| C26 | C26-spec-case-studies | DiningPhilosophers, TwoPhaseCommit(축소판) | upstream 사례 읽기 가이드와 축소판 재구현 | E×2 | SpecAssert | Slow |
| C27 | C27-practical-strategies | LegacyCalculator(구/신) | 기법 선택, 구버전 오라클, 예제 테스트와 공존, 통과 신뢰 | A, D | MutantAssert | (없음) |
| C28 | C28-best-practices | 안티패턴 시연 대상(시계 의존 함수, 반복 사이 공유 상태, 치우친 생성기 대상 등) | AP마다 문제 재현과 고친 버전, BP 체크리스트 예제, 약한 테스트 리뷰 | A, D×2 | MutantAssert | 시연 테스트에 `[Property("Practice","AP-003")]` |
| C29 | C29-ai-and-test-gaps | GapTarget 라이브러리 | 스크립트 실행 가이드와 기록 | A | (없음) | upstream 스크립트는 선택 실행, 기본 스위트에서 제외 |

### 7.6 최종 실무 예제 솔루션 (Part 8, `capstone/OrderFlow/`)
```
capstone\OrderFlow\
├─ OrderFlow.slnx                  실무 저장소처럼 단독으로 여는 솔루션 (루트 slnx에도 포함)
├─ docs\business-rules.md          규칙서 SSOT (BR-###, Spec 인용문과 테스트 태그의 원천)
├─ docs\test-strategy.md           (생성) 규칙 → 기법, 테스트 매핑표
├─ src\OrderFlow.Domain\           Money, Quantity, Sku, Order, 가격, 할인, 세금, 배분 규칙
├─ src\OrderFlow.Application\      OrderService(수명주기), InventoryService(예약), 포트(결제, 저장소)
├─ src\OrderFlow.Infrastructure\   System.Text.Json DTO, EF Core + SQLite 저장소, single-flight 캐시
├─ src\OrderFlow.Api\              ASP.NET Core Minimal API
├─ tests\OrderFlow.Testing\        도메인 생성기 라이브러리 (테스트 프로젝트들이 참조하는 테스트 유틸리티)
├─ tests\OrderFlow.Tests\          실무형 테스트 스위트, 항상 green: Domain\ Application\ Infrastructure\ Api\ Specs\ Performance\ Regression\
├─ tests\OrderFlow.Learning\       학습용: Exercises\([Explicit] 스텁) + Solutions\. 예: 새 규칙 추가, 버그 PR 잡기
└─ ci\orderflow.yml                CI 예시(빠른 스위트, 야간 CsCheck_Time, 시드 재현), 문서용
```
- **lab 원칙과의 관계**: capstone은 C30~C34 다섯 장이 솔루션 하나를 함께 쓴다. 실무 저장소의 프로젝트 분리와 테스트 유틸리티 프로젝트(`OrderFlow.Testing`)를 보여 주는 것이 C30의 학습 목표이기 때문이다. capstone 밖과는 아무것도 공유하지 않는다.
- **의존 방향**: Domain ← Application ← Infrastructure ← Api. 테스트 프로젝트는 필요한 계층과 `OrderFlow.Testing`을 참조한다. 명세는 `OrderFlow.Tests/Specs`에 둔다.
- **장 구분**: 테스트 클래스마다 `[Property("Chapter","C31")]`를 단다. 실무형 네임스페이스는 그대로 두고, 스크립트는 `[Chapter=C31]` 필터로 장 단위 실행을 한다. `scaffold --verify`가 Chapter 속성 누락을 잡는다.
- **추가 패키지**: Microsoft.AspNetCore.Mvc.Testing, Microsoft.EntityFrameworkCore.Sqlite. 버전은 중앙 관리한다.
- **커버리지**: usage 분석에 포함한다(`OrderFlow.Learning`의 Exercises는 제외).

### 7.7 실행 스크립트 (`scripts/`)
| 스크립트 | 용도 | 주요 매개변수 |
|---|---|---|
| `build.ps1` | 빌드. 인자가 없으면 전체 솔루션 | `-Chapter C14`, `-Part P4`, `-Capstone`, `-Tools`, `-Configuration` |
| `test.ps1` | 테스트 실행. 인자가 없으면 전체(과제, Slow 제외) | `-Chapter`, `-Part`, `-Kind Examples/Facts/Specs/Solutions/Exercises`, `-Slow`, `-Coverage`, `-List`, `-Filter`, `-NoBuild` |
| `exercise.ps1` | 과제 하나 실행. 스텁은 구현 전에 실패하는 것이 정상 | `C14-E1`, `-Solution`, `-Chapter C14 -List` |
| `list.ps1` | 장, Part, 과제 목록, 장 상태(curriculum status), 프로젝트 경로 | `-Part`, `-Chapter` |
| `check.ps1` | 수시 점검(기록하지 않음). `-Summary`는 정적 검사와 지표만, 인자가 없으면 빌드 → 전체 테스트 → `tools check --all` | `-Summary`, `-IncludeSlow` |
| `gate.ps1` | 검증 게이트(5.8절). gates.json의 검사를 실행해 `book/gate-log.jsonl`에 기록하고, 통과하면 장 상태를 승격한다 | `-Turn`, `-Chapter C14 -Promote verified`, `-Part P4`, `-Stage 1~4` |
| `tool.ps1` | 도구 CLI 래퍼(`dotnet run --project tools/CsCheckBook.Tools -c Release -- …`) | 도구 명령 그대로 |
| `api.ps1` | API 인벤토리. 기본은 usage → coverage | `-Refresh`(snapshot, release-notes부터), `-Version 5.1.0 -DiffFrom 5.0.2`(새 버전 수집과 diff) |
| `clean.ps1` | bin, obj, TestResults 삭제 | `-Chapter` |
| `syntax.ps1` | 모든 ps1의 구문 검사(5.1, 7 파서, 명령 자리의 키워드). 턴 게이트의 ps1 단계(D-040) | `-Path`, `-ThisEditionOnly` |
| `_common.ps1` | 공통 함수(dot-source): 루트 찾기, chapters.json 읽기, ID 해석, dotnet 호출과 종료 코드, 결과 표 | (없음) |

```
.\scripts\build.ps1                              # 전체 솔루션 빌드
.\scripts\build.ps1 -Chapter C14                 # C14 lab만 빌드
.\scripts\test.ps1 -Chapter C14                  # C14 예제, Fact, 정답 (과제, Slow 제외)
.\scripts\test.ps1 -Chapter C14 -Kind Examples   # C14 예제만
.\scripts\exercise.ps1 C14-E1                    # 과제 스텁 (구현 전에는 실패가 정상)
.\scripts\exercise.ps1 C14-E1 -Solution          # 정답
.\scripts\test.ps1 -Part P6                      # Part 6(C22~C26)를 장마다 빌드, 실행하고 결과 표 출력
.\scripts\test.ps1 -Chapter C32                  # capstone 장 ([Chapter=C32] 필터)
.\scripts\test.ps1 -Slow                         # Slow 범주만
.\scripts\check.ps1                              # 빌드 + 전체 테스트 + tools check --all
dotnet tasks.cs -- gate --turn                         # 턴 게이트 (SSOT 정적 검사, 커밋 전)
dotnet tasks.cs -- gate --chapter C14 --promote verified  # 장 게이트: 통과하면 C14 상태 승격
```
- **장 해석은 `scripts/chapters.json`만 본다.**
  - render가 curriculum.yaml과 exercises.yaml로 생성한다: 장 ID, Part, 제목, 상태, 실행 대상(프로젝트 + 종류 + treenode 필터), 과제별 스텁, 정답 필터.
  - 스크립트에 장 목록이나 경로 규칙을 하드코딩하지 않는다. 장을 추가하거나 Part를 바꿔도 스크립트는 그대로다.
  - lab 장의 필터 예: `/*/CsCheckBook.C14.Examples/*/*`, 과제 `/*/CsCheckBook.C14.Exercises/*/*[Exercise=C14-E1]`
  - capstone 장의 필터 예: `/*/*/*/*[Chapter=C32]`(OrderFlow.Tests), 과제 `/*/OrderFlow.Learning.Exercises/*/*[Exercise=C32-E1]`
- **명령 투명성**: 실행하는 dotnet 명령을 먼저 한 줄로 출력하고, `-DryRun`은 출력만 한다. C00에서 이 명령을 설명해 스크립트 없이도 같은 일을 할 수 있게 한다.
- **기본값과 종료 코드**
  - `-Configuration Release`가 기본이다(성능 장 때문).
  - `$ErrorActionPreference = 'Stop'`, `Set-StrictMode -Version Latest`. dotnet의 종료 코드를 그대로 돌려준다.
  - 대상이 여럿이면 대상별 결과 표(통과, 실패, 건너뜀, 시간)를 출력하고 하나라도 실패하면 1을 돌려준다. 수치는 `--report-trx` 결과에서 읽는다.
- **[Explicit]와 필터**
  - 기본 실행은 필터 없이 돌린다. TUnit은 [Explicit] 테스트(과제, Slow)를 제외한다.
  - TUnit은 필터에 걸린 테스트가 모두 [Explicit]일 때만 그것들을 실행한다. 그래서 `-Kind Exercises`와 `-Slow`는 Explicit 테스트만 고르는 필터로 만든다.
  - 필터에 걸린 테스트가 없으면 MTP 종료 코드는 8이다. 여러 대상을 도는 실행에서는 `--ignore-exit-code 8`로 "0개"로 표시하고, 단일 대상 실행에서는 오류로 둔다(잘못된 ID를 바로 알린다).
- **호환성**: Windows PowerShell 5.1과 PowerShell 7의 공통 문법만 쓴다. `??`, 삼항 연산자, 파이프라인 `&&`, `ConvertFrom-Json -AsHashtable`, `ForEach-Object -Parallel`은 쓰지 않는다. 한국어 도움말 때문에 UTF-8 BOM으로 저장하고, JSON은 `Get-Content -Raw -Encoding UTF8`로 읽는다. 모든 스크립트에 주석 기반 도움말(`Get-Help`)을 단다.
- **실행 정책**: 이 PC는 RemoteSigned라 로컬 스크립트가 바로 실행된다. 다른 환경을 위해 `powershell -ExecutionPolicy Bypass -File .\scripts\build.ps1` 형식을 C00과 README에 적는다.

## 8. 장별 학습 프로그램 구성
- **장 템플릿** (섹션 순서의 SSOT는 STYLE-GUIDE와 curriculum에 둔다)

  | 섹션 | 출처 |
  |---|---|
  | 목적, 학습목표, 배경, 새 용어 | 생성 ← curriculum |
  | 핵심 개념 | 작성 |
  | 예제 해설 | 작성, 스니펫은 생성 ← 코드 |
  | Q&A, FAQ | 생성 ← qa |
  | 코드 과제, 정답 해설 | 생성 ← exercises, 해설 서술은 작성 |
  | 모범 사례, 함정 | 생성 ← practices (그 장에서 도입한 BP, AP) |
  | 관련 릴리스 | 생성 ← release-map |
  | 출처, 더 읽을거리 | 생성 ← sources |
- **과제 유형**
  - A 속성 작성
  - B 버그 사냥: 정답은 CsCheckException과 축소된 반례를 확인한다.
  - C 생성기 설계: classify나 ChiSquared로 검증한다.
  - D 속성 강도: 정상 구현은 통과하고 뮤턴트는 모두 검출해야 한다.
  - E 명세 작성: Exhaustive가 닫히고, 크기가 고정되고, CaughtBy가 맞아야 한다.
- **검증 연결**
  - 테스트에는 `[Property("Objective","C05-O2")]`를 단다. TUnit 지원 여부는 1단계에서 확인하고, 안 되면 Category나 이름 규칙을 쓴다.
  - Fact 테스트에는 `[Property("Qa","C13-F3")]`를 단다.
  - 모범 사례, 안티패턴 시연 테스트에는 `[Property("Practice","AP-003")]`를 단다.

## 9. 공개 API 인벤토리, 커버리지 시스템 (`tools/CsCheckBook.Tools`)
**기반 기술**
- PublicApiGenerator 11.5.x (Mono.Cecil 기반)
- Roslyn `Microsoft.CodeAnalysis.CSharp.Workspaces`/`Workspaces.MSBuild` 5.x와 MSBuildLocator
- YamlDotNet, System.CommandLine
- CsCheck 버전은 MSBuild 속성 `CsCheckVersion`으로 주입한다. PublicApiAnalyzers는 라이브러리 자기 프로젝트에 넣어야 하므로 쓰지 않는다.

| 명령 | 내용 |
|---|---|
| `snapshot` | PublicApiGenerator로 `api.txt`(diff 가능한 기준선)를 만들고, Roslyn으로 `manifest.json`(DocumentationCommentId, 종류, 소속 타입, 패밀리 키, 범주, 시그니처, Obsolete, XML 문서 요약)을 만든다 |
| `release-notes` | NuGet flatcontainer에서 모든 버전의 nuspec을 모아 `release-notes.json`을 만든다. `release-map suggest`는 API 패밀리 이름을 매칭해 매핑 후보를 제안한다 |
| `usage` | `labs/*`와 `capstone/OrderFlow/tests/*`를 의미 분석한다(Exercises, `Sut/`, `Common/`은 제외)(호출, 멤버 접근, 인덱서, 생성자, LINQ 쿼리 절, 확장 속성). 목표, Qa 태그와 테스트 목록도 함께 수집한다 |
| `coverage [--planned] [--check]` | manifest를 usage 또는 curriculum의 api, api-scope와 맞춰 타입, **패밀리**, 오버로드 커버리지와 범주별, 장별 매트릭스(부록 B)를 낸다. 역방향도 검사한다(장이 주장한 API를 그 장 코드가 실제로 사용하는지) |
| `diff --from --to` | 버전 사이의 API 변경을 뽑는다. 결과가 교재 갱신 목록이다 |
| `scaffold [--verify]` | curriculum.yaml과 `ssot/templates/lab/`으로 lab 장 프로젝트(csproj, 폴더, Common 헬퍼, 스모크 테스트)와 capstone 뼈대를 만든다. 멱등이며 작성된 파일은 덮어쓰지 않는다. `--verify`는 lab 간 파일 공유 금지(ProjectReference, 폴더 밖 Compile 항목 없음), 폴더, 네임스페이스 규칙, Common 동기화, `Sut/` 의존 규칙(CsCheck, TUnit 미참조), 과제↔정답 짝, capstone 테스트 클래스의 Chapter 속성을 검사한다 |
| `gate record` / `ledger` / `reference hash` | 게이트 결과를 판정해 gate-log에 기록하고 장 상태를 승격, 강등한다 / 테스트 원장을 비교한다 / reference 트리 해시를 계산한다 |
| `rules` | OrderFlow 규칙서의 BR이 통과 테스트에 연결되는지, Spec 인용문이 규칙서와 일치하는지 검사한다 |
| `ssot validate` / `ssot schema` | 스키마, 교차 참조를 검증한다 / JSON Schema를 생성한다 |
| `render [--verify]` | TOC, README, 장 생성 블록, 부록 A, B, E, F, G, H, 장 README, `CsCheckBook.slnx`, `scripts/chapters.json`, PROGRESS의 last-check 블록을 생성하고, `--verify`로 최신성을 검사한다 |
| `terms` | 5.4절 용어 린트 |
| `sources rehash / drift` | 출처 해시를 계산하고 드리프트를 보고한다 |
| `verify-book` | 장 필수 섹션과 자리표시자 제거, 목표↔통과 테스트, 과제↔정답, 스니펫 일치, 링크, 모범 사례(BP, AP)↔시연 테스트를 검사한다 |
| `check [--all] [--summary]` | 위 검사를 묶어 실행한다. `--all`은 validate, scaffold --verify, render --verify, terms, rules, coverage --check, sources drift, verify-book을 모두 돈다. 빌드와 테스트는 `scripts/check.ps1`이 그 앞에서 돈다 |

- **갭 루프**: 미사용 API 패밀리마다 다음 셋 중 하나로 처리하고 `decisions.md`에 기록한다.
  - (a) 기존 목표에 예제 추가
  - (b) curriculum에 절이나 장 추가 (누락 개념)
  - (c) api-scope에 사유를 적어 제외
- **버전업 절차**: `.\scripts\api.ps1 -Version <새 버전> -DiffFrom <현재 버전>`(snapshot, release-notes, diff) → 변경 검토와 결정 기록 → `Directory.Packages.props`의 CsCheck 버전 변경 → `.\scripts\check.ps1`(sources drift 포함). 여기서 실패한 항목이 교재 갱신 목록이다.

## 10. 실행 단계
### 1단계 (이 단계만 사용자 승인)
1. **작업 공간**
   - 로컬 `git init`을 한다. `.gitignore`에는 bin/obj/TestResults와 `reference/`를 넣는다.
   - 계획을 `book/PLAN.md`로 복사하고, `PROGRESS.md`와 `ssot/decisions.md`를 만든다. 결정 로그에는 이번 계획의 결정(TUnit, net11, C# 15, YAML SSOT, PublicApiGenerator+Roslyn, 용어 정책, 자기완결 lab과 헬퍼 템플릿, ps1 CLI, 실무 예제 OrderFlow 등)을 D-001부터 기록한다.
   - 루트 `CLAUDE.md`를 5.9절 구성으로 작성하고, `ssot/gates.yaml`에 5.8절의 게이트 정의를 적는다.
2. **빌드 기반**
   - global.json(SDK 11.0.100 latestFeature, MTP), Directory.Build.props(net11.0, LangVersion 15 고정, Nullable, TreatWarningsAsErrors, EnforceCodeStyleInBuild), `.editorconfig`(C# 15 최신 문법 IDE 규칙, ps1은 UTF-8 BOM)
   - Directory.Packages.props: CsCheck 5.0.2, TUnit 최신 안정판(현재 1.90.3), Roslyn, PublicApiGenerator, YamlDotNet, System.CommandLine, EF Core Sqlite, Mvc.Testing
   - `labs/Directory.Build.props`, `ssot/templates/lab/`(csproj 뼈대, Common 헬퍼 5종)
3. **도구 v1** (`tools/CsCheckBook.Tools`, 골든 테스트 `tools/CsCheckBook.Tools.Tests`)
   - `snapshot`, `release-notes`, `release-map suggest`, `usage`, `coverage --planned`
   - `ssot validate/schema`, `scaffold [--verify]`, `render`, `terms`, `csharp`(C# 15 문법 강제), `sources rehash`, `check --summary`, `gate record`, `ledger`, `reference hash`
   - PublicApiGenerator가 C# 14 extension 블록을 어떻게 표기하는지 확인하고, 이상하면 Roslyn 표기로 보완한다.
4. **SSOT 초기 작성**
   - **curriculum.yaml**: 장 35개(C00~C34) 전부의 project 경로, 추가 헬퍼와 목적, 배경, 학습목표(ID), API, 도입 용어, 출처, 릴리스, 학습 경로
   - **glossary.yaml**: 약 100개 용어, 충돌 용어 확정
   - **sources.yaml**: 조사에서 확인한 upstream 인용, 해시 계산
   - **release-map.yaml**: 제안을 받아 큐레이션, 5.0 브레이킹 항목 전부 매핑
   - **api-scope.yaml**
   - **sut-catalog.yaml**, **exercises.yaml**: 계획 항목. 장마다 과제 3~5개의 ID, 유형, 난이도, 한 줄 설명
   - **qa.yaml**: FAQ 후보 질문
   - **practices.yaml**: upstream AGENTS.md, llms.txt, 플러그인 스킬, docs에서 모은 모범 사례(BP), 안티패턴(AP) 초안. ID, 분야, 한 줄 규칙, 도입 장, 출처
   - **STYLE-GUIDE.md**: 완성본
   - `ssot/README.md`: SSOT 지도
   - **capstone/OrderFlow/docs/business-rules.md** 초안: BR-### 규칙 ID와 한 줄 규칙. 수명주기, 가격, 할인, 세금, 재고 예약, 결제, API 규칙을 담는다
5. **scaffold와 render**
   - `scaffold`: `labs/C00~C29` 전부, `capstone/OrderFlow` 뼈대(계층 4개, 테스트 프로젝트 3개, `OrderFlow.slnx`)
   - `render`: `CsCheckBook.slnx`, `scripts/chapters.json`, TOC.md, README 목차, 장 README, 장 C00~C34 md(목적, 목표, 배경, 새 용어 생성 블록과 작성 섹션 자리표시자), 부록 A, B, E, G, H 초안
   - 파이프라인 검증용으로 C00-E1 스텁과 정답을 먼저 만든다.
6. **실행 스크립트**: 7.7절의 스크립트 9개(`gate.ps1` 포함)와 `_common.ps1`. 모두 주석 기반 도움말을 단다.
7. **스크립트 시나리오 검증**: 아래를 Windows PowerShell 5.1과 PowerShell 7에서 각각 실행하고 결과를 PROGRESS에 기록한다.
   - 빌드: `build.ps1`(전체), `build.ps1 -Chapter C14`, `build.ps1 -Capstone`
   - 실행: `test.ps1`(전체 스모크), `test.ps1 -Chapter C00`, `test.ps1 -Part P6`, `test.ps1 -Chapter C32`(capstone 필터), `test.ps1 -Chapter C14 -Kind Exercises`(과제가 아직 없으므로 오류로 끝나야 한다)
   - 과제: `exercise.ps1 C00-E1`(스텁 실패가 정상), `exercise.ps1 C00-E1 -Solution`(통과), 없는 ID(오류 메시지)
   - TUnit 동작: [Explicit] 제외, 선택 규칙, 클래스, 메서드 `[Property]` 필터(`[Exercise=…]`, `[Chapter=…]`), `[Category=Slow]`, 종료 코드 8과 `--ignore-exit-code 8`, TRX 결과 읽기, `--coverage`
   - `-DryRun` 출력이 실제로 실행한 dotnet 명령과 같은지 확인한다.
   - 게이트: `dotnet tasks.cs -- gate --turn`과 `dotnet tasks.cs -- gate --chapter C00`(승격 없이)이 통과한다. 일부러 실수를 만들어 게이트가 잡는지 확인하고 되돌린다: 생성 블록 직접 수정, 미등록 용어 사용, 테스트 삭제, 장 상태를 손으로 변경, reference 파일 수정
8. **계획 커버리지 100%**: `.\scripts\api.ps1 -Refresh`와 `coverage --planned`로 범위 안의 모든 패밀리를 매핑하거나 사유와 함께 제외한다. 누락 개념은 curriculum에 보강하고 decisions에 기록한다.
9. **1단계 게이트**: `dotnet tasks.cs -- gate --stage 1`을 통과시켜 기준선(reference 해시, gates.yaml 해시, 테스트 원장)을 `book/gate-log.jsonl`에 기록한다.
10. **보고와 승인 요청**: 빌드, 스모크, 스크립트 시나리오 결과, API 규모(소스 기준 약 1,000개 선언. 정확한 값은 도구로 확정), 계획 커버리지, 용어 수, 목차 변경점을 보고하고 아래 `/goal` 문구를 제시한다.

1단계 완료 기준:
- `dotnet tasks.cs -- gate --stage 1` PASS. 이 게이트는 다음을 검사한다.
  - 전체 Release 빌드 경고 0 (labs 전부 + capstone + tools)
  - 전체 스모크 테스트 통과
  - `scaffold --verify`: 다시 실행해도 변경 없음(멱등), Common 동기화, lab 간 파일 공유 없음
  - 정적 검사: ssot validate, render --verify, terms, csharp(C# 15), sources, coverage --planned 100%
  - CLAUDE.md에 적힌 경로, 명령이 모두 유효하다
  - 7번의 실수 주입 시나리오를 게이트가 모두 잡는다
- 7번 시나리오가 PS 5.1과 PS 7에서 모두 기대대로 동작한다.

### 2~4단계: 사용자가 `/goal`로 자동 수행
> 실제로 입력할 단계별 `/goal` 문장(.NET 11, C# 15 기준)과 시작, 재개 방법은 `book/GOAL-PROMPTS.md`에 있습니다. 아래 문장은 승인 당시의 원문입니다.

`/goal`은 사용자만 입력할 수 있는 명령이다. 무인 실행을 하려면 입력하기 전에 auto 모드로 바꾸는 것을 권장한다.
```
/goal .\book\PLAN.md 의 2~4단계(코드 우선 구현 → 코드로 검증된 목차 확정 → MD 본문 작성 → 최종 검증)를 끝까지 수행한다. 운영 규칙은 CLAUDE.md, 사실의 원천은 ssot/ 와 book/PROGRESS.md 이다. 빌드, 실행, 검증은 scripts\*.ps1 로만 한다.
게이트 의무: 매 턴 끝 dotnet tasks.cs -- gate --turn, 장 완료 시 dotnet tasks.cs -- gate --chapter Cnn --promote verified(2단계), written(3단계), Part 완료 시 dotnet tasks.cs -- gate --part Pn, 단계 전환 시 dotnet tasks.cs -- gate --stage n. 게이트가 FAIL이면 다음 작업으로 넘어가지 않고 원인을 고친 뒤 같은 게이트를 다시 통과시킨다. 장 상태는 게이트로만 바꾼다.
완료 조건(마지막 턴 출력에 실제 명령 결과로 보여야 함):
1) dotnet tasks.cs -- gate --stage 4 → PASS(exit 0). 결과 표에 다음이 모두 나타남
   a) 전체 Release 빌드 경고 0, 오류 0
   b) labs\* 와 capstone\OrderFlow 테스트 실패 0 (Examples, Facts, Solutions, Specs, Slow). [Explicit]는 과제와 Slow에만 허용
   c) tools check --all 통과: ssot validate, scaffold --verify, render --verify, csharp(C# 15 문법 강제), terms, rules(BR↔테스트), sources drift, coverage --check(범위 내 public API 패밀리 100% 사용 또는 사유 있는 제외, 장별 주장 일치), verify-book(필수 섹션, 자리표시자 없음, 목표↔통과 테스트, 과제↔정답, 모범 사례↔시연 테스트, 스니펫, 링크)
   d) 테스트 원장: 결정 없는 테스트 삭제, Skip 0, reference 해시와 게이트 정의 해시가 기준선과 일치
2) book/gate-log.jsonl 에 모든 장의 verified, written 게이트, Part P0~P8 게이트, 단계 2~4 게이트가 PASS로 기록됨
3) ssot/curriculum.yaml 모든 장 status = written, book/PROGRESS.md 전 항목 완료
제약: reference/ 수정 금지. 생성 블록과 생성 파일(Common\, chapters.json, gates.json, slnx 등) 직접 수정 금지. 실패한 속성을 약화하거나 테스트를 삭제, Skip해서 통과시키지 않는다. 게이트 정의(ssot/gates.yaml)와 검사 도구를 완화하지 않는다. 매 턴 끝에 PROGRESS 요약과 dotnet tasks.cs -- gate --turn 결과 표를 출력한다.
또는 250턴이 지나면 중단하고 남은 작업과 이유를 보고한다.
```
- **2단계, 코드 우선 구현**
  - Part I부터 VIII까지 장 순서대로 다음을 만든다. Part VIII에서는 OrderFlow 계층 구현과 규칙서 BR 연결을 함께 진행한다. 동시에 sut-catalog, exercises(FQN), qa, sources, glossary를 갱신한다.
    - SUT
    - Examples(목표마다 테스트 1개 이상)와 Fact 테스트
    - Exercises 스텁과 Solutions 정답
  - 장 하나가 끝날 때마다 다음 순서로 진행한다.
    1. `.\scripts\build.ps1 -Chapter Cnn`
    2. `.\scripts\test.ps1 -Chapter Cnn`, 과제마다 `.\scripts\exercise.ps1 Cnn-Ek -Solution`
    3. `.\scripts\api.ps1` (usage → coverage)
    4. 갭 루프를 돈다.
    5. `dotnet tasks.cs -- gate --chapter Cnn --promote verified`. 상태 승격은 게이트만 한다.
  - Part의 모든 장이 verified가 되면 `dotnet tasks.cs -- gate --part Pn`을 통과시킨다.
  - 장시간 테스트는 Slow 범주나 [Explicit]로 분리해 기본 스위트를 몇 분 안에 끝나게 유지한다.
  - 완료 조건: `dotnet tasks.cs -- gate --stage 2` 통과(모든 장 verified, coverage --check 100%). 이것이 **코드로 검증된 목차**다.
- **3단계, MD 본문 작성**
  - 작성 섹션(핵심 개념, 예제 해설, 정답 해설 서술)과 부록 C, D를 쓴다.
  - 표준 섹션은 render로 생성한다.
  - 선택: 산문 부분만 humanize-korean으로 윤문한다.
  - 장마다 `dotnet tasks.cs -- gate --chapter Cnn --promote written`으로 상태를 올리고, Part마다 Part 게이트를, 끝나면 `dotnet tasks.cs -- gate --stage 3`을 통과시킨다.
- **4단계, 최종 검증**: README를 완성하고 지표(API 커버리지, 테스트, 과제, 용어, 문답, 모범 사례 수)를 요약한 뒤 `dotnet tasks.cs -- gate --stage 4`를 통과시킨다.

## 11. 검증 방법
```
.\scripts\build.ps1                       # 전체 빌드: dotnet build CsCheckBook.slnx -c Release (경고 = 오류)
.\scripts\test.ps1                        # labs + capstone 전체 (과제, Slow는 [Explicit]라 제외)
.\scripts\test.ps1 -Chapter C14           # 장 하나: dotnet test --project labs/C14-model-based -c Release
.\scripts\exercise.ps1 C04-E1 -Solution   # 과제 정답 하나
dotnet tasks.cs -- gate --turn                  # 턴 게이트: SSOT 정적 검사 (커밋 전)
dotnet tasks.cs -- gate --chapter C14 --promote verified   # 장 게이트: 장 계약 검사 후 상태 승격
dotnet tasks.cs -- gate --stage 4               # 최종 판정: 빌드 + 전체 테스트 + Slow + tools check --all + 원장, 해시
```
- 스크립트는 실행하는 dotnet 명령을 먼저 출력한다. 같은 명령을 직접 실행해 결과를 대조할 수 있다.
- 게이트 결과는 `book/gate-log.jsonl`에 남고 PROGRESS의 생성 블록에 요약된다.
- 스크립트와 게이트 자체는 1단계 7번 시나리오(PS 5.1과 7, 실수 주입)로 검증한다.

## 12. 위험과 대응
- **PublicApiGenerator가 C# 14 extension 멤버를 이상하게 표기할 수 있다.** 커버리지의 기준은 Roslyn manifest로 하고 txt는 참고용 기준선으로 쓴다.
- **MSBuildWorkspace 로딩이 실패할 수 있다.** `dotnet build -getItem:Compile,ReferencePath` 결과로 Compilation을 직접 구성하는 방식으로 대체한다.
- **SSOT 관리 부담이 크다.**
  - 생성과 검증을 도구로 자동화한다.
  - 스키마 오류는 편집기에서 바로 보인다.
  - 1단계는 계획 항목 수준으로만 채우고, 상세는 2단계에서 코드와 함께 채운다.
- **확률적 테스트가 불안정할 수 있다.**
  - 버그 사냥 정답은 iter/time을 충분히 주고 예외 타입을 단언한다. 필요하면 시드를 고정한다(버전 고정이 전제).
  - 통계 테스트는 `iter:1, time:-2`를 쓴다.
- **성능 수치는 환경에 따라 다르다.** `raiseexception:false`와 Slow 분류를 쓰고, 수치는 예시로만 인용한다.
- **upstream 문서와 테스트가 어긋난다.** sources는 테스트 파일 기준으로 등록하고 차이는 각주로 단다.
- **.NET 11은 STS(지원 18개월)다.** .NET 12 LTS가 나오면 기준 이전을 검토한다(D-002). C# 15 IDE 분석기의 오탐(IDE0250, IDE0251이 union 선언에 반응)은 suggestion으로 내리고 D-017에 기록한다.
- **테스트 프로젝트가 30개 이상이라 전체 빌드, 실행 시간이 길어질 수 있다.** 평소 작업은 `-Chapter`, `-Part` 단위로 한다(증분 빌드). 전체 실행은 Part를 마칠 때와 최종 판정에만 한다. 전체 빌드는 MSBuild 병렬로, 전체 테스트는 MTP의 모듈 병렬 실행으로 돈다.
- **공통 헬퍼 복사본이 어긋날 수 있다.** 원본은 템플릿 하나이고 복사본에는 생성 표식이 있다. 헬퍼를 바꿀 때는 템플릿을 고치고 `scaffold`를 다시 돈다. 어긋남은 `scaffold --verify`가 잡는다.
- **PowerShell 5.1과 7의 차이.** 5.1은 BOM 없는 UTF-8 스크립트를 ANSI(CP949)로 읽어 한글이 깨지고, 7 전용 문법은 5.1에서 파싱 오류가 난다. UTF-8 BOM 저장(.editorconfig), 공통 문법 제한, 1단계의 두 버전 시나리오 실행으로 막는다.
- **에이전트가 게이트를 우회하거나 완화할 수 있다.** 장 상태는 게이트만 바꾸고 게이트 기록과 대조한다. gates.yaml과 검사 도구의 변경은 결정 기록과 해시 대조로 막고, /goal 제약에도 적는다.
- **게이트가 무거우면 진행이 느려진다.** 턴 게이트는 정적 검사만 해서 수십 초 안에 끝낸다. 빌드와 테스트는 장 게이트부터 돌리고, 전체 실행은 Part, 단계 게이트에서만 한다.
- **실무 예제의 외부 의존(EF Core, SQLite, ASP.NET Core)**: 인메모리 SQLite와 WebApplicationFactory만 써서 외부 서비스 없이 실행되게 한다.
- **분량이 크고 컨텍스트가 압축된다.** PROGRESS.md와 SSOT만 읽으면 다시 이어서 할 수 있게 유지한다.
