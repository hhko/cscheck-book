# CsCheck Book for Property-based Testing

[![CI](https://github.com/hhko/cscheck-book/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/hhko/cscheck-book/actions/workflows/ci.yml)

.NET용 속성 기반 테스트(Property-based Testing, PBT) 라이브러리 [CsCheck](https://github.com/AnthonyLloyd/CsCheck)를 처음부터 실무 수준까지 익히는 저장소입니다. 장마다 실행할 수 있는 실습 프로젝트와 과제, 정답이 있고, 마지막에 실무 예제를 하나 완성합니다.

- **대상 독자**: PBT를 처음 접하는 C# 실무자
- **기준 환경**: .NET 11(`net11.0`), C# 15, CsCheck 5.0.2, TUnit(Microsoft Testing Platform)

> 진행 중인 프로젝트입니다. 현재 단계와 장별 상태는 [book/PROGRESS.md](book/PROGRESS.md)와 [book/TOC.md](book/TOC.md)를 봅니다.

## 왜 지금 속성 기반 테스트인가

AI 에이전트에게 코드를 맡기면 여러분에게 남는 일은 그 코드가 맞는지 확인하는 것입니다. Claude Code 팀은 코드의 약 90%를 Claude에게 맡기고, 검증 루프가 있어야 에이전트를 여럿 돌릴 수 있다고 말합니다([출처](https://claude.dev/blog/how-the-claude-code-team-thinks-about-verification/)). 그 팀이 투자하라고 꼽은 테스트 가운데 하나가 여기서 다루는 속성 기반 테스트입니다.

더하기 함수 `Add(a, b)`로 두 테스트를 비교합니다. 이 함수에는 `a`가 10 이상이면 1을 덜 더하는 실수가 숨어 있다고 가정합니다.

**예제 테스트는 작성자가 떠올린 값만 확인합니다.**

```csharp
Assert(Add(1, 2) == 3);
Assert(Add(2, 2) == 4);
```

두 테스트 모두 통과합니다. 작성자가 10 이상의 수를 떠올리지 못했기 때문입니다. 코드를 쓸 때 놓친 경우는 테스트를 쓸 때도 놓치기 쉽습니다. 코드와 테스트를 같은 에이전트가 쓰면 더 그렇습니다.

**속성 테스트는 어떤 입력에서도 성립해야 하는 규칙을 적습니다.**

```csharp
Gen.Int
   .Select(Gen.Int)
   .Sample((a, b) => Add(a, b) == Add(b, a));   // 순서를 바꿔도 같다

Gen.Int
   .Sample(a => Add(a, 0) == a);                // 0을 더하면 그대로다
```

여기에는 구체적인 값이 없습니다. CsCheck가 `a`, `b`를 정수 전체 범위에서 골라 기본 100번 확인합니다.

- **작성자가 떠올리지 못한 입력까지 시험합니다.** CsCheck는 정해 준 범위(여기서는 모든 정수)에서 입력을 고릅니다. 아무도 떠올리지 않은 10 이상의 수, 음수, 큰 수가 들어가므로 순서 바꾸기 속성은 100번 안에 실패합니다.
- **여러분은 규칙만 검토합니다.** "순서를 바꿔도 같다", "0을 더하면 그대로다"가 맞는지는 코드를 읽지 않고도 판단합니다. 리뷰어는 에이전트가 바꾼 코드를 줄마다 읽지 않고 규칙에 동의하고, 확인은 CsCheck에 맡깁니다.
- **실패하면 이해하기 쉬운 반례로 줄여 줍니다.** 처음 실패한 입력은 `(53979869, -22)`처럼 원인을 알기 어려운 값입니다. CsCheck는 남은 반복 동안 더 작은 입력에서도 실패하는지 찾아보고, 찾을 때마다 반례를 바꿉니다(축소). 기본 100번으로는 `(28, 6)` 정도에서 멈추기도 하지만, 반복을 늘리면(`iter: 100_000`) `(10, 0)`까지 줄어 10에서 문제가 생긴다는 것을 알 수 있습니다. 실패 메시지의 시드(`Set seed: "…"`)로 같은 반례를 다시 만들 수 있습니다.
- **정답을 몰라도 검증합니다.** 성능 때문에 `Add`를 고쳐 썼다면, 새 `Add`가 기존 `Add`와 같은 결과를 내는지 비교하는 것도 속성입니다. 입력마다 정답을 적을 필요 없이 기존 구현을 정답지로 씁니다.

## AI가 테스트까지 쓰는데 왜 배워야 하나

에이전트는 통과 또는 실패로 답하는 검사가 있어야 스스로 고치며 끝까지 갑니다. 검사가 없으면 "다 된 것처럼 보일 때" 멈춥니다([Claude Code 모범 사례](https://code.claude.com/docs/en/best-practices)). 요구사항에서 그 검사를 정하는 개발자가 에이전트가 갈 방향을 정합니다. 같은 요구사항을 두 방식으로 맡겨 봅니다. 하나는 PBT를 에이전트에게 맡기는 방식이고, 다른 하나는 PBT 방향을 에이전트에게 제시하는 방식입니다.

> 요구사항(이 저장소 실무 예제의 BR-012): 주문 할인은 라인 금액에 비례해 배분하고, 배분 합계는 할인 금액과 정확히 같다.

두 경우 모두 입력은 같은 생성기가 만듭니다.

```csharp
var orders = Gen.Int[1, 1000].Array[1, 5]                                        // 라인 1~5개, 각 1~1000원
   .SelectMany(lines => Gen.Int[0, lines.Sum()].Select(discount => (lines, discount)));  // 소계 이하의 할인
```

**PBT를 맡길 때: "요구사항대로 만들고 속성 기반 테스트도 써 줘"라고만 말합니다.**

에이전트는 라인마다 비례 금액을 반올림하는 코드를 짜고, 그 코드를 읽고 속성을 씁니다.

```csharp
// 구현: 라인마다 할인 × 라인 금액 / 소계를 반올림
// 속성: 라인마다 같은 식으로 계산한 값과 같다
orders.Sample((lines, discount) =>
    Allocate(discount, lines).Zip(lines)
        .All(x => x.First == (int)Math.Round((decimal)discount * x.Second / lines.Sum())));
```

100번 모두 통과합니다. 속성이 구현의 식을 다시 계산하므로 식이 틀려도 함께 틀립니다(동어반복 속성). 요구사항의 "배분 합계가 할인 금액과 정확히 같다"는 아무도 확인하지 않았습니다.

**PBT 방향을 제시할 때: 요구사항을 속성으로 옮겨 합격 기준으로 줍니다.**

"할인 배분을 구현하고, 아래 속성이 모두 통과할 때까지 고쳐 줘."

```csharp
orders.Sample((lines, discount) =>
    Allocate(discount, lines).Sum() == discount);                     // 배분 합계는 할인 금액과 같다

orders.Sample((lines, discount) =>
    Allocate(discount, lines).Zip(lines).All(x => x.First <= x.Second));  // 어떤 라인도 제 금액보다 많이 받지 않는다
```

같은 코드에서 첫 속성이 실패합니다. CsCheck가 내놓는 반례는 `([30, 762, 251], 596)`처럼 라인 세 개와 할인 596원이고, 반복을 늘려 줄이면 `([146, 146], 107)`까지 좁혀지기도 합니다. 금액이 같은 라인 두 개가 53.5원씩 받아야 하는데, 코드가 둘 다 54원으로 반올림해 108원을 나눠 줍니다. 남는 금액을 나머지가 큰 라인부터 1원씩 더 주도록 고치면 두 속성이 통과하고, 에이전트는 그때 멈춥니다.

두 경우 모두 에이전트가 코드와 속성 기반 테스트를 썼고, 속성을 정한 쪽과 그 출처만 달랐습니다.

| | PBT를 맡김 | PBT 방향을 제시함 |
|---|---|---|
| 속성을 정한 쪽 | 에이전트(자기가 짠 코드에서) | 개발자(요구사항 문장에서) |
| 코드가 틀리면 | 속성도 같이 틀려 통과 | 반례를 내며 실패 |
| 에이전트가 멈추는 때 | 테스트가 통과했을 때 | 요구사항을 지켰을 때 |

Anthropic 연구팀은 Claude가 코드의 이름, 주석, 타입에서 속성을 추론해 NumPy 같은 라이브러리의 실제 버그를 찾게 했습니다. 같은 글은 코드에 암묵적 가정이 있으면 무엇을 확인할 속성으로 삼을지는 그 라이브러리의 관리자만 정할 수 있다고 적습니다([Anthropic, 2026](https://www.anthropic.com/research/property-based-testing)). 여러분이 만드는 서비스라면 그 결정은 요구사항을 아는 여러분이 합니다.

이 저장소의 목표는 요구사항을 속성으로 옮기고 그 속성이 제 역할을 하는지 따지는 능력을 기르는 것입니다. 장마다 그 일부를 연습합니다.

- 요구사항 문장에서 속성을 뽑고, 구현을 베낀 속성을 가려냅니다(C02, C04).
- 반올림이 갈리는 입력처럼 문제가 되는 값이 나오도록 생성기를 설계합니다(Part 2).
- 반례와 시드로 실패를 재현하고, 코드와 속성 가운데 무엇이 틀렸는지 판단합니다(C03, Part 3).
- 명세를 속성으로 옮겨 에이전트에게 줄 합격 기준을 만듭니다(Part 6).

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

- **Windows PowerShell 5.1 또는 PowerShell 7**: 실행 스크립트는 두 버전에서 모두 도는 문법만 씁니다. Linux, macOS에서는 PowerShell 7(`pwsh`)로 실행합니다. CI는 Windows와 Linux(Ubuntu)에서 같은 단계를 돌립니다.
<!-- GENERATED:upstream from ssot/sources.yaml — 직접 수정 금지 -->
- **upstream 원본**: CsCheck 5.0.2 릴리스 커밋 [AnthonyLloyd/CsCheck@d32f571](https://github.com/AnthonyLloyd/CsCheck/tree/d32f57134bf24ad86cee1bdc13262def8de62764)(2026-11-29). `.\scripts\upstream.ps1 -Version 5.0.2`로 `reference/CsCheck/`에 받습니다. 읽기 전용이고 git에 올리지 않습니다.
<!-- /GENERATED -->

<!-- GENERATED:versions from global.json + Directory.Packages.props — 직접 수정 금지 -->
- **.NET SDK `11.0.100`**: [global.json](global.json)이 정합니다. 같은 메이저, 마이너 버전에서 기능 대역이나 패치가 더 높은 SDK가 설치돼 있으면 그 SDK를 씁니다. 프리릴리스는 쓰지 않습니다.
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
| `.\scripts\test.ps1 [-Chapter C14 \| -Part P4 \| -Capstone \| -Tools] [-Kind Examples\|Facts\|Specs\|Solutions\|Exercises] [-Slow]` | 테스트(과제 스텁과 Slow는 기본 제외) |
| `.\scripts\exercise.ps1 C14-E1 [-Solution]` | 과제 하나 실행 |
| `.\scripts\list.ps1 [-Part P4] [-Chapter C14]` | 장, 과제, 상태 목록 |
| `.\scripts\check.ps1 [-Summary]` | 수시 점검(기록 없음). 인자가 없으면 빌드 → 전체 테스트 → 전체 검사 |
| `dotnet tasks.cs -- gate --turn \| --chapter Cnn --promote verified\|written \| --part Pn \| --stage n` | 검증 게이트(`book/gate-log.jsonl`에 기록하고 장 상태를 승격) |
| `.\scripts\tool.ps1 <명령>` | 도구 CLI(ssot, render, scaffold, terms, csharp, coverage 등) |
| `.\scripts\api.ps1 [-Refresh]` | CsCheck 공개 API 인벤토리와 커버리지 |
| `.\scripts\syntax.ps1` | 모든 ps1의 구문을 PowerShell 5.1, 7 파서로 검사(턴 게이트가 실행) |
| `.\scripts\upstream.ps1 -Version x` | upstream 원본을 그 릴리스의 빌드 커밋(NuGet nuspec)으로 다시 받고, 바뀐 인용 출처를 보고 |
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
