# CLAUDE.md: CsCheck 교재 프로젝트 운영 지침

CsCheck 5.0.2 학습 프로그램(교재 + 실습 솔루션)입니다. 계획은 `book/PLAN.md`, 진행은 `book/PROGRESS.md`, 사실은 `ssot/`에 있습니다.
기준: .NET 11(net11.0) + C# 15, TUnit(MTP). 본문, 주석은 한국어 합니다체, 식별자는 영어입니다.

## 1. 폴더 지도
- `ssot/` 작성형 SSOT(YAML, MD)와 `ssot/templates/lab/`(lab 뼈대, 공통 헬퍼 원본), `ssot/schemas/`(생성)
- `book/` 교재: `book/chapters/`(장), `book/appendix/`, `book/PROGRESS.md`, `book/gate-log.jsonl`(수집형)
- `labs/` 장마다 자기완결 TUnit 프로젝트(C00~C29), `capstone/OrderFlow/` 최종 실무 예제(C30~C34)
- `api/` 수집형 API 인벤토리, `tools/` 검증, 생성 도구, `scripts/` 실행 CLI(ps1)
- `reference/` upstream 원본(커밋은 `ssot/sources.yaml`의 `upstream`). 읽기 전용이며, 새 릴리스로 바꿀 때만 `scripts/upstream.ps1`을 씁니다(D-037)

## 2. 시작 절차 (매 턴)
1. `book/PROGRESS.md`의 현재 초점, 다음 할 일을 읽습니다.
2. `.\scripts\check.ps1 -Summary`로 상태를 봅니다.
3. 다음 작업 1~2개를 고릅니다(체크리스트 ID 기준).

## 3. SSOT와 변경 순서
- 하나의 사실은 한 파일만 소유합니다. 지도는 `ssot/README.md`입니다.
- 순서: SSOT 수정 → `.\scripts\tool.ps1 ssot validate` → `.\scripts\tool.ps1 render` → 코드, 본문 → 게이트.
- 새 용어는 `ssot/glossary.yaml`에 먼저 등록하고 본문에서 `[[t:id]]`로 씁니다. upstream 인용은 `ssot/sources.yaml`에 등록하고 `[[src:id]]`로 씁니다.
- 사실 주장은 `ssot/qa.yaml`(claim)과 Fact 테스트로 뒷받침합니다. 판단이 필요한 변경은 `ssot/decisions.md`에 D-###으로 남깁니다.

## 4. 턴 루프와 게이트 의무
- 매 턴 끝: SSOT 갱신 → render → 작업한 장 빌드, 테스트 → `dotnet tasks.cs -- gate --turn` → PROGRESS 갱신 → 커밋 1개.
- lab이나 capstone 코드를 고친 턴은 게이트 전에 `dotnet tasks.cs -- usage --refresh`를 돌립니다. 바뀐 프로젝트만 빌드하고 usage.json, coverage.json을 다시 모읍니다. 턴 게이트의 usage-fresh, coverage-fresh 단계가 빠뜨린 경우를 잡습니다(D-044).
- 장 완료: `dotnet tasks.cs -- gate --chapter Cnn --promote verified`(2단계) / `written`(3단계).
- Part 완료: `dotnet tasks.cs -- gate --part Pn`. 단계 전환: `dotnet tasks.cs -- gate --stage n`.
- 장 상태(curriculum status)는 게이트만 바꿉니다. 손으로 verified, written을 쓰지 않습니다.
- 게이트 FAIL이면 다음 작업으로 넘어가지 않습니다. 원인을 고치고 같은 게이트를 다시 통과시킵니다.
- 같은 게이트가 3번 연속 실패하면 PROGRESS의 "막힌 점"에 적고 접근을 바꿉니다(필요하면 D-###).

## 5. 명령표
| 명령 | 용도 |
|---|---|
| `.\scripts\build.ps1 [-Chapter C14 \| -Part P4 \| -Capstone \| -Tools]` | 빌드(기본 전체, Release) |
| `.\scripts\test.ps1 [-Chapter C14 \| -Part P4 \| -Capstone \| -Tools] [-Kind Examples] [-Slow]` | 테스트(과제, Slow 제외가 기본) |
| `.\scripts\exercise.ps1 C14-E1 [-Solution]` | 과제 하나 실행 |
| `.\scripts\list.ps1` | 장, 과제, 상태 목록 |
| `.\scripts\check.ps1 [-Summary]` | 수시 점검(기록 없음) |
| `dotnet tasks.cs -- gate --turn \| --chapter Cnn [--promote S] \| --part Pn \| --stage n` | 검증 게이트(기록, 승격, D-045) |
| `.\scripts\tool.ps1 <명령>` | 도구 CLI(ssot, render, scaffold, csharp, terms, coverage 등) |
| `dotnet tasks.cs -- <명령>` | 같은 도구 CLI의 진입점(Linux, macOS는 `./tasks.cs <명령>`). ps1을 C#으로 옮기는 중(D-042) |
| `.\scripts\api.ps1 [-Refresh]` | API 인벤토리, 커버리지 |
| `dotnet tasks.cs -- scripts` | 스크립트 정책(셸 스크립트 금지, 턴 게이트의 scripts 단계) |
| `.\scripts\upstream.ps1 -Version x` | upstream 원본을 그 릴리스의 빌드 커밋으로 갱신(사용자가 요청할 때만, rehash는 하지 않음) |
모든 스크립트는 실행할 dotnet 명령을 먼저 출력하고 `-DryRun`을 지원합니다.

## 6. 코드 규칙
### 6.1 C# 15 강제 (D-017, 예외 없음)
모든 C# 코드(labs, capstone, 템플릿, tools)는 C# 15 최신 문법으로 씁니다. 옛 문법은 빌드 오류이거나 `tool csharp`(턴 게이트) 오류입니다.
- `LangVersion`은 `Directory.Build.props`의 15 고정입니다. 프로젝트에서 바꾸거나 preview를 쓰지 않습니다.
- 컬렉션: `[]`, `[.. src]`, `[with(capacity), ..]`, `[with(StringComparer.Ordinal)]`. `new List<T>()`, `new Dictionary<K,V>(comparer)` 금지.
- 닫힌 경우의 집합은 `union`(서로 다른 타입) 또는 `closed` 계층(record 파생)으로 모델링하고, switch에 `_ => throw`를 두지 않습니다.
- 확장은 `extension(T receiver) { … }` 블록(프로퍼티, 인덱서 포함). `this` 매개변수 확장 메서드 금지.
- 중첩 루프 탈출은 레이블 `break outer;`/`continue outer;`. `goto` 금지.
- 백킹 필드 대신 `field` 키워드, `if (x != null) x.P = v;` 대신 `x?.P = v;`, `nameof(List<>)`.
- 그 밖에 파일 범위 namespace, primary constructor, 패턴 매칭, 대상 형식 `new()`, 범위 연산자, `System.Threading.Lock`은 IDE 규칙이 강제합니다.
- `#pragma warning disable IDE…`, `SuppressMessage`, `NoWarn`, `EnforceCodeStyleInBuild=false`로 규칙을 끄지 않습니다.
- 전체 목록과 예시는 `ssot/STYLE-GUIDE.md`의 "C# 15 코드 규칙"입니다.
### 6.2 lab 구조
- lab끼리 파일을 공유하지 않습니다(ProjectReference, 폴더 밖 Compile 금지). 앞 장 코드가 필요하면 복사하고 머리 주석에 원본 장을 적습니다.
- 폴더: Sut, Common(생성, 수정 금지), Examples, Facts, Exercises, Solutions, Specs. 네임스페이스 `CsCheckBook.Cnn.<폴더>`.
- `Sut/`는 CsCheck, TUnit을 참조하지 않습니다. 파일마다 `using CsCheck;`를 씁니다(global using 금지).
- 태그: `[Property("Objective","Cnn-Ok")]`, `[Property("Exercise","Cnn-Ek")]`, `[Property("Qa","Cnn-Fk")]`, `[Property("Practice","AP-###")]`, capstone은 `[Property("Chapter","C3x")]`, `[Property("Rule","BR-###")]`.
- `[Explicit]`는 과제 스텁과 `[Category("Slow")]`에만 씁니다. 과제 스텁과 정답은 같은 메서드 이름을 씁니다.
- 스니펫: `// <snippet id="…">` … `// </snippet>`. 공통 헬퍼를 바꾸려면 `ssot/templates/lab/Common/`을 고치고 scaffold를 돌립니다.

## 7. 글쓰기 규칙
- 합니다체, 용어는 `ssot/glossary.yaml` 표기(금지 이형 사용 금지), 첫 등장은 first_use 형식과 `[[t:id]]`.
- 버전 숫자는 본문에 직접 쓰지 않고 생성 블록에서 가져옵니다. 세부 규칙은 `ssot/STYLE-GUIDE.md`.

## 8. 금지 사항
- `reference/` 수정(`upstream.ps1` 갱신 제외), 생성 블록, 생성 파일 직접 수정(Common, chapters.json, gates.json, slnx, TOC 등).
- 테스트 삭제, Skip, 속성 약화로 통과시키기, 게이트 정의(`ssot/gates.yaml`), 검사 도구 완화.
- push, 비밀 파일 커밋(`.claude/settings.local.json` 등).

## 9. 커밋 규칙
- 작업 1개 = 커밋 1개(SSOT + 생성물 + 코드). 로컬 커밋만 합니다.
- 메시지(D-042, Git 권고): 제목 `area: 요약`(50자 안팎, 마침표 없음), 빈 줄, 본문에 무엇을, 왜(72자 줄바꿈), 빈 줄, 트레일러 `Task: S2-14`, `Gate: G-0042`.

## 10. 환경 메모
- SDK 11.0.100(global.json, latestFeature). 기본 구성 Release.
- 스크립트는 Windows PowerShell 5.1과 PowerShell 7 공통 문법이고, Linux에서는 pwsh로 돕니다(CI는 windows-2025, ubuntu-24.04, D-041). 인코딩(D-018): `*.ps1`은 UTF-8 BOM+CRLF, 그 밖은 UTF-8(BOM 없음)+LF이며 `tool encoding`이 검사합니다. 실행 정책이 막히면 `powershell -ExecutionPolicy Bypass -File .\scripts\build.ps1`.
- 도구 직접 실행: `dotnet tasks.cs -- <명령>`(파일 기반 앱, D-042). `--`를 빠뜨리면 dotnet run이 `-c`, `--no-build` 같은 옵션을 먼저 가져갑니다.
