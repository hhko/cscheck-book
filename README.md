# CsCheck Book for Property-Based Testing

.NET용 속성 기반 테스트(Property-Based Testing, PBT) 라이브러리 [CsCheck](https://github.com/AnthonyLloyd/CsCheck)를 처음부터 실무 수준까지 익히는 교재입니다. 장마다 실행할 수 있는 실습 프로젝트와 과제·정답이 있고, 마지막에 실무 예제를 하나 완성합니다.

- **대상 독자**: PBT를 처음 접하는 C# 실무자
- **기준 환경**: .NET 11(`net11.0`) · C# 15 · CsCheck 5.0.2 · TUnit(Microsoft Testing Platform)

> 진행 중인 프로젝트입니다. 현재 단계와 장별 상태는 [book/PROGRESS.md](book/PROGRESS.md)와 [book/TOC.md](book/TOC.md)를 봅니다.

## 왜 지금 속성 기반 테스트인가

AI가 코드를 쓰는 비용은 내려갔고, 그 코드가 맞는지 판단하는 비용이 남았습니다. Claude Code 팀은 코드의 약 90%를 Claude에게 맡기며, 검증 루프가 있어야 에이전트를 여럿 돌릴 수 있다고 말합니다([출처](https://claude.dev/blog/how-the-claude-code-team-thinks-about-verification/)). 그 팀이 투자하라고 꼽은 테스트 중 둘이 이 교재의 주제인 속성 테스트와 차등 테스트입니다.

- **같은 맹점을 피합니다.** 에이전트가 구현과 함께 쓴 예제 테스트는 같은 편향을 갖기 쉽지만, 생성기가 만든 입력은 그 편향을 따르지 않습니다.
- **diff 대신 규칙을 검토합니다.** "디코딩하면 원래 값", "잔액은 음수가 아님" 같은 한 줄 속성이 사람이 정하는 완료 기준입니다.
- **실패가 증거가 됩니다.** 축소한 반례 하나와 시드만 있으면 사람이 바로 읽고 재현합니다.
- **명세가 낡아도 검증합니다.** 리라이트에서는 기존 구현이나 모델이 정답지가 됩니다.

## 목차

| 문서 | 내용 |
|---|---|
| [book/README.md](book/README.md) | 교재 표지, Part별 목차, 학습 경로(입문·실무 빠른 경로·Spec 심화) |
| [book/TOC.md](book/TOC.md) | 장별 목표·과제 수·상태·실습 폴더 표 |
| [book/chapters/](book/chapters/) | 본문 C00~C34 |
| [book/appendix/](book/appendix/) | 부록 A~H: 버전 역사, API 커버리지, 치트시트, 라이브러리 비교, 용어집, FAQ, 출처 색인, 모범 사례 체크리스트 |

| Part | 주제 | 장 |
|---|---|---|
| 0 | 시작하기 | C00 |
| I | 속성 기반 테스트 첫걸음 | C01~C04 |
| II | 생성기 완전 정복 | C05~C11 |
| III | 엔진 원리와 운영 | C12~C13 |
| IV | 상태가 있는 시스템 | C14~C17 |
| V | 회귀·동등성·성능 | C18~C21 |
| VI | 명세(Spec) 테스트 | C22~C26 |
| VII | 실전 모범 사례와 생태계 | C27~C29 |
| VIII | 최종 실무 예제: 주문 처리 서비스 OrderFlow | C30~C34 |

## 빠른 시작

### 준비물

- **.NET SDK**: [global.json](global.json)에 적힌 버전(같은 기능 대역의 최신 패치까지 허용, 프리릴리스 불가)
- **Windows PowerShell 5.1 또는 PowerShell 7**: 실행 스크립트는 두 버전에서 모두 도는 문법만 씁니다.
- **upstream 원본**: `reference/CsCheck-master/`에 CsCheck 소스를 받아 둡니다. 도구가 출처 해시 검사에 쓰므로 고치지 않고, git에도 올리지 않습니다.

패키지 버전은 [Directory.Packages.props](Directory.Packages.props)에서 중앙 관리합니다.

### 처음 실행

저장소 루트에서 실행합니다.

```powershell
.\scripts\check.ps1 -Summary      # 정적 검사와 지표 요약(기록하지 않음)
.\scripts\build.ps1               # 전체 빌드(Release)
.\scripts\test.ps1 -Chapter C00   # C00 장 테스트
.\scripts\exercise.ps1 C00-E1     # 과제 하나 실행(스텁은 구현 전에는 실패하는 것이 정상)
.\scripts\exercise.ps1 C00-E1 -Solution
```

실행 정책 때문에 스크립트가 막히면 다음 형식으로 실행합니다.

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\build.ps1
```

모든 스크립트는 실행할 `dotnet` 명령을 먼저 출력하고 `-DryRun`을 지원합니다. 자세한 사용법은 `Get-Help .\scripts\test.ps1 -Detailed`로 봅니다.

## 실행 스크립트

| 명령 | 용도 |
|---|---|
| `.\scripts\build.ps1 [-Chapter C14 \| -Part P4 \| -Capstone \| -Tools]` | 빌드(기본 전체, Release) |
| `.\scripts\test.ps1 [-Chapter C14] [-Kind Examples\|Facts\|Specs\|Solutions\|Exercises] [-Slow]` | 테스트(과제 스텁과 Slow는 기본 제외) |
| `.\scripts\exercise.ps1 C14-E1 [-Solution]` | 과제 하나 실행 |
| `.\scripts\list.ps1 [-Part P4] [-Chapter C14]` | 장·과제·상태 목록 |
| `.\scripts\check.ps1 [-Summary]` | 수시 점검(기록 없음). 인자가 없으면 빌드 → 전체 테스트 → 전체 검사 |
| `.\scripts\gate.ps1 -Turn \| -Chapter Cnn -Promote verified\|written \| -Part Pn \| -Stage n` | 검증 게이트(`book/gate-log.jsonl`에 기록하고 장 상태를 승격) |
| `.\scripts\tool.ps1 <명령>` | 도구 CLI(ssot·render·scaffold·terms·csharp·coverage 등) |
| `.\scripts\api.ps1 [-Refresh]` | CsCheck 공개 API 인벤토리와 커버리지 |
| `.\scripts\clean.ps1 [-Chapter C14]` | bin·obj·TestResults 삭제(`reference/`는 건드리지 않음) |

## 폴더 구조

```
cscheck-book/
├─ book/            교재: 장 본문, 부록, 목차, 계획(PLAN), 진행(PROGRESS), 게이트 기록
├─ labs/            장마다 하나인 실습 프로젝트 C00~C29 (서로 파일을 공유하지 않음)
├─ capstone/
│  └─ OrderFlow/    최종 실무 예제(C30~C34): src 4계층 + tests 3프로젝트, 규칙서와 테스트 전략
├─ ssot/            단일 진실 원천(SSOT): 목차·용어·과제·문답·출처·모범 사례·게이트·결정 로그
├─ api/             (수집형) CsCheck 공개 API 인벤토리와 커버리지
├─ tools/           검증·생성 도구(CsCheckBook.Tools)와 테스트
├─ scripts/         실행 CLI(PowerShell)
└─ reference/       upstream CsCheck 원본(읽기 전용, git 제외)
```

### 실습 프로젝트(lab) 구성

각 lab은 자기완결 TUnit 프로젝트이며 네임스페이스는 `CsCheckBook.Cnn.<폴더>`입니다. 장마다 `labs/Cnn-*/README.md`에 학습목표와 실행 명령이 있습니다.

| 폴더 | 내용 |
|---|---|
| `Sut/` | 테스트 대상(정상·버그·뮤턴트 변형). CsCheck·TUnit을 참조하지 않습니다. |
| `Common/` | 공통 헬퍼(생성물, 수정 금지) |
| `Examples/` | 예제(항상 통과) |
| `Facts/` | Q&A·FAQ의 사실 주장을 확인하는 테스트 |
| `Exercises/` | 과제 스텁(`[Explicit]`) |
| `Solutions/` | 정답(스포일러 주의) |
| `Specs/` | 명세(Part VI) |

## 만드는 방식

이 저장소는 **코드로 검증한 목차**를 먼저 확정하고 본문을 나중에 씁니다. 전체 계획은 [book/PLAN.md](book/PLAN.md)에 있습니다.

| 단계 | 내용 |
|---|---|
| 1단계 | 기반 구축: SSOT, 도구, lab 뼈대, 실행 스크립트 |
| 2단계 | 코드 우선 구현: 장마다 SUT·예제·Fact·과제·정답을 만들고 장 상태를 `verified`로 올립니다. |
| 3단계 | MD 본문 작성: 장 본문을 쓰고 장 상태를 `written`으로 올립니다. |
| 4단계 | 최종 검증: README 완성과 지표 요약 |

장 상태(`planned → coded → verified → written`)는 게이트만 바꿉니다.

### 기여 규칙 요약

- **SSOT 우선**: 하나의 사실은 한 파일만 소유합니다. 지도는 [ssot/README.md](ssot/README.md)입니다. 변경 순서는 SSOT 수정 → `.\scripts\tool.ps1 ssot validate` → `.\scripts\tool.ps1 render` → 코드·본문 → `.\scripts\gate.ps1 -Turn`입니다.
- **생성물은 직접 고치지 않습니다**: `GENERATED` 표식이 있는 블록과 파일(목차, lab README, `Common/`, `CsCheckBook.slnx`, `scripts/chapters.json` 등)은 `render`·`scaffold`가 만듭니다.
- **C# 15 문법 강제**: 옛 문법은 빌드나 `tool csharp`가 오류로 막습니다. 규칙은 [ssot/STYLE-GUIDE.md](ssot/STYLE-GUIDE.md)에 있습니다.
- **글쓰기**: 본문과 주석은 한국어 합니다체, 식별자는 영어로 씁니다. 용어는 [ssot/glossary.yaml](ssot/glossary.yaml)의 표기를 따릅니다.
- **인코딩**: `*.ps1`은 UTF-8 BOM + CRLF, 그 밖의 파일은 UTF-8(BOM 없음) + LF입니다.
- **판단 기록**: 판단이 필요한 변경은 [ssot/decisions.md](ssot/decisions.md)에 D-###으로 남깁니다.

에이전트(Claude Code) 운영 규칙은 [CLAUDE.md](CLAUDE.md), 2~4단계 시작 방법은 [book/GOAL-PROMPTS.md](book/GOAL-PROMPTS.md)에 있습니다.
