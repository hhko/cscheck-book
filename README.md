# CsCheck Book for Property-based Testing

.NET용 속성 기반 테스트(Property-based Testing, PBT) 라이브러리 [CsCheck](https://github.com/AnthonyLloyd/CsCheck)를 처음부터 실무 수준까지 익히는 저장소입니다. 장마다 실행할 수 있는 실습 프로젝트와 과제, 정답이 있고, 마지막에 실무 예제를 하나 완성합니다.

- **대상 독자**: PBT를 처음 접하는 C# 실무자
- **기준 환경**: .NET 11(`net11.0`), C# 15, CsCheck 5.0.2, TUnit(Microsoft Testing Platform)

> 진행 중인 프로젝트입니다. 현재 단계와 장별 상태는 [book/PROGRESS.md](book/PROGRESS.md)와 [book/TOC.md](book/TOC.md)를 봅니다.

## 왜 지금 속성 기반 테스트인가

AI가 코드를 쓰는 비용은 내려갔고, 그 코드가 맞는지 판단하는 비용이 남았습니다. Claude Code 팀은 코드의 약 90%를 Claude에게 맡기며, 검증 루프가 있어야 에이전트를 여럿 돌릴 수 있다고 말합니다([출처](https://claude.dev/blog/how-the-claude-code-team-thinks-about-verification/)). 그 팀이 투자하라고 꼽은 테스트 가운데 하나가 여기서 다루는 속성 기반 테스트입니다.

더하기 함수 `Add(a, b)` 하나로 무엇이 다른지 봅니다. 이 함수에는 `a`가 10 이상이면 1을 덜 더하는 실수가 숨어 있다고 가정합니다.

**예제 테스트는 작성자가 떠올린 값만 확인합니다.**

```csharp
Assert(Add(1, 2) == 3);
Assert(Add(2, 2) == 4);
```

두 테스트 모두 통과합니다. 작성자가 10 이상의 수를 떠올리지 못했기 때문입니다. 코드를 쓸 때 놓친 경우는 테스트를 쓸 때도 놓치기 쉽고, 코드와 테스트를 같은 에이전트가 쓰면 이 빈틈이 그대로 남습니다.

**속성 테스트는 모든 입력에서 지켜져야 할 규칙을 적습니다.**

```csharp
Gen.Int.Select(Gen.Int).Sample((a, b) => Add(a, b) == Add(b, a));   // 순서를 바꿔도 같다
Gen.Int.Sample(a => Add(a, 0) == a);                                 // 0을 더하면 그대로다
```

여기에는 구체적인 값이 없습니다. CsCheck가 `a`, `b`를 정수 전체 범위에서 골라 기본 100번 확인합니다. 이 차이에서 네 가지 가치가 나옵니다.

- **작성자가 떠올리지 못한 입력까지 시험합니다.** 입력은 작성자의 생각을 거치지 않고 정해 준 범위(여기서는 모든 정수)에서 나옵니다. 그래서 10 이상의 수, 음수, 아주 큰 수가 아무도 떠올리지 않아도 들어가고, 숨은 실수가 드러납니다.
- **사람은 규칙만 검토하면 됩니다.** "순서를 바꿔도 같다", "0을 더하면 그대로다"는 코드를 읽지 않아도 맞는지 판단할 수 있습니다. 에이전트가 바꾼 코드를 줄마다 읽는 대신 이런 규칙에 동의하면, 확인은 도구가 합니다.
- **실패를 이해하기 쉬운 반례로 줄이고 재현합니다.** 처음 실패한 입력은 `(53979869, -22)`처럼 원인을 알기 어려운 값입니다. CsCheck는 이 입력을 조금씩 고쳐 나가지 않습니다. 남은 반복 동안 새 입력을 무작위로 계속 만들고, 지금 반례보다 작은 후보만 속성에 넣어 봅니다. 그중 실패하는 후보가 나오면 그것을 새 반례로 삼습니다(축소). 반복 수는 실패 뒤에도 늘지 않으므로, 반례가 얼마나 작아지는지는 반복 수에 달려 있습니다. 설정마다 12번씩 돌려 보니 기본 100번에서는 `(28, 6)`, `(1, 504)`, `(-6, 19)`, `(99, 0)`처럼 매번 다른 값이 남았습니다. `iter: 10_000`에서는 12번 중 8번, `iter: 100_000`에서는 12번 모두 `(10, 0)` 또는 `(0, 10)`까지 줄어, 10이라는 경계에서 문제가 생긴다는 것이 드러났습니다. 실패 메시지의 시드(`Set seed: "…"`)를 `seed:`에 넣으면 같은 반례를 다시 만들고, 거기서 축소를 이어 갈 수도 있습니다.
- **정답을 몰라도 검증합니다.** `Add`를 더 빠르게 고쳤다면 기존 `Add`와 같은 결과를 내는지 비교하는 것도 속성입니다. 입력마다 정답을 적지 않아도 기존 구현이 정답지가 됩니다.

## 목차

| 문서 | 내용 |
|---|---|
| [book/README.md](book/README.md) | 표지, Part별 목차, 학습 경로(입문, 실무 빠른 경로, Spec 심화) |
| [book/TOC.md](book/TOC.md) | 장별 목표, 과제 수, 상태, 실습 폴더 표 |
| [book/chapters/](book/chapters/) | 본문 C00~C34 |
| [book/appendix/](book/appendix/) | 부록 A~H: 버전 역사, API 커버리지, 치트시트, 라이브러리 비교, 용어집, FAQ, 출처 색인, 모범 사례 체크리스트 |

<!-- GENERATED:parts from ssot/curriculum.yaml — 직접 수정 금지 -->
| Part | 주제 | 장 |
|---|---|---|
| 0 | 시작하기 | C00 |
| 1 | 속성 기반 테스트 첫걸음 | C01~C04 |
| 2 | 생성기 완전 정복 | C05~C11 |
| 3 | 엔진 원리와 운영 | C12~C13 |
| 4 | 상태가 있는 시스템 | C14~C17 |
| 5 | 회귀, 동등성, 성능 | C18~C21 |
| 6 | 명세(Spec) 테스트 | C22~C26 |
| 7 | 실전 모범 사례와 생태계 | C27~C29 |
| 8 | 최종 실무 예제: 주문 처리 서비스 OrderFlow | C30~C34 |
<!-- /GENERATED -->

## 빠른 시작

### 준비물

- **Windows PowerShell 5.1 또는 PowerShell 7**: 실행 스크립트는 두 버전에서 모두 도는 문법만 씁니다.
- **upstream 원본**: `reference/CsCheck-master/`에 CsCheck 소스를 받아 둡니다. 도구가 출처 해시 검사에 쓰므로 고치지 않고, git에도 올리지 않습니다.

<!-- GENERATED:versions from global.json + Directory.Packages.props — 직접 수정 금지 -->
- **.NET SDK `11.0.100`**: [global.json](global.json)이 정합니다. 같은 메이저, 마이너 안에서 더 높은 기능 대역과 패치도 받아들입니다. 프리릴리스는 쓰지 않습니다.
- **NuGet 패키지**: [Directory.Packages.props](Directory.Packages.props)에서 버전을 한꺼번에 관리합니다.

| 패키지 | 버전 | 참조하는 곳 |
|---|---|---|
| CsCheck | 5.0.2 | capstone, labs |
| TUnit | 1.90.3 | capstone, labs, tools |
| PublicApiGenerator | 11.5.4 | tools |
| Microsoft.CodeAnalysis.CSharp | 5.12.0 | tools |
| YamlDotNet | 18.1.0 | tools |
| Microsoft.EntityFrameworkCore.Sqlite | 11.0.0 | capstone |
| Microsoft.AspNetCore.Mvc.Testing | 11.0.0 | capstone |
<!-- /GENERATED -->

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
| `.\scripts\list.ps1 [-Part P4] [-Chapter C14]` | 장, 과제, 상태 목록 |
| `.\scripts\check.ps1 [-Summary]` | 수시 점검(기록 없음). 인자가 없으면 빌드 → 전체 테스트 → 전체 검사 |
| `.\scripts\gate.ps1 -Turn \| -Chapter Cnn -Promote verified\|written \| -Part Pn \| -Stage n` | 검증 게이트(`book/gate-log.jsonl`에 기록하고 장 상태를 승격) |
| `.\scripts\tool.ps1 <명령>` | 도구 CLI(ssot, render, scaffold, terms, csharp, coverage 등) |
| `.\scripts\api.ps1 [-Refresh]` | CsCheck 공개 API 인벤토리와 커버리지 |
| `.\scripts\clean.ps1 [-Chapter C14]` | bin, obj, TestResults 삭제(`reference/`는 건드리지 않음) |

## 폴더 구조

```
cscheck-book/
├─ book/            장 본문, 부록, 목차, 계획(PLAN), 진행(PROGRESS), 게이트 기록
├─ labs/            장마다 하나인 실습 프로젝트 C00~C29 (서로 파일을 공유하지 않음)
├─ capstone/
│  └─ OrderFlow/    최종 실무 예제(C30~C34): src 4계층 + tests 3프로젝트, 규칙서와 테스트 전략
├─ ssot/            단일 진실 원천(SSOT): 목차, 용어, 과제, 문답, 출처, 모범 사례, 게이트, 결정 로그
├─ api/             (수집형) CsCheck 공개 API 인벤토리와 커버리지
├─ tools/           검증, 생성 도구(CsCheckBook.Tools)와 테스트
├─ scripts/         실행 CLI(PowerShell)
└─ reference/       upstream CsCheck 원본(읽기 전용, git 제외)
```

### 실습 프로젝트(lab) 구성

각 lab은 자기완결 TUnit 프로젝트이며 네임스페이스는 `CsCheckBook.Cnn.<폴더>`입니다. 장마다 `labs/Cnn-*/README.md`에 학습목표와 실행 명령이 있습니다.

| 폴더 | 내용 |
|---|---|
| `Sut/` | 테스트 대상(정상, 버그, 뮤턴트 변형). CsCheck, TUnit을 참조하지 않습니다. |
| `Common/` | 공통 헬퍼(생성물, 수정 금지) |
| `Examples/` | 예제(항상 통과) |
| `Facts/` | Q&A, FAQ의 사실 주장을 확인하는 테스트 |
| `Exercises/` | 과제 스텁(`[Explicit]`) |
| `Solutions/` | 정답(스포일러 주의) |
| `Specs/` | 명세(Part 6) |
