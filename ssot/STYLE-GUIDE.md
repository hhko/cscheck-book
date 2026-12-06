# STYLE-GUIDE: 문체, 장 템플릿, 코드 규칙

이 문서는 글쓰기와 코드 작성 규칙의 SSOT입니다. 요지는 `CLAUDE.md`에 있고, 세부는 여기에 둡니다.

## 1. 문체
- 본문과 코드 주석은 한국어 합니다체로 씁니다. 식별자는 영어입니다.
- 용어는 `ssot/glossary.yaml`의 `ko` 표기를 씁니다. 금지 이형(`forbidden`)은 쓰지 않습니다.
- 도입 장에서 처음 쓸 때는 `first_use` 형식과 `[[t:id]]` 링크를 붙입니다(예: `축소(shrinking)[[t:shrinking]]`).
- upstream 인용은 `[[src:id]]`로만 합니다. 버전 숫자는 생성 블록에서 가져오고 본문에 직접 쓰지 않습니다.
- 주장에는 코드나 출처를 붙입니다.
- 군더더기를 쓰지 않습니다: 강조어(정말, 매우, 단순히), 메타 문장(이 절에서는, 앞서 말했듯이), 행위자를 숨긴 수동형, 대비 공식("A가 아니라 B", 대비 자체가 가르치는 내용이면 씁니다), 줄표(—), 가운뎃점(·, D-022), 강조용 장식 기호(★, ✅ 등). 과제 난이도 표시(★☆☆)는 정보를 담으므로 씁니다.
- 범위, 횟수, 시간 조건을 정하는 말(만, 한 번, 결국, 모든, 정확히, 더 이상, 이상, 이하)은 군더더기가 아닙니다. 규칙, 요구사항, 단언 문장을 다듬을 때는 이 말을 지키고, 고친 문장을 그 문장을 검증하는 테스트와 맞춰 읽습니다(D-034).

## 2. 장 템플릿
섹션 순서는 `ssot/curriculum.yaml`의 `template_sections`가 SSOT입니다.

| 순서 | 섹션 | 출처 |
|---|---|---|
| 1 | gen:head (목적, 학습목표, 배경, 새 용어) | 생성 ← curriculum |
| 2 | 핵심 개념 | 작성 |
| 3 | 예제 해설 | 작성, 코드는 스니펫 생성 블록 |
| 4 | gen:qa | 생성 ← qa |
| 5 | gen:exercises | 생성 ← exercises |
| 6 | 정답 해설 | 작성 |
| 7 | gen:practices | 생성 ← practices |
| 8 | gen:releases | 생성 ← release-map |
| 9 | gen:sources | 생성 ← sources |

작성 섹션은 200자 이상이어야 하고 `TODO(작성)` 자리표시자가 남으면 안 됩니다(`tool verify-book`).

## 3. C# 15 코드 규칙 (D-017)
기준: .NET 11, C# 15(`LangVersion=15` 고정). 근거: Microsoft Learn "What's new in C# 15"(2026-11-19), "What's new in C# 14".
모든 C# 코드(labs, capstone, `ssot/templates/`, tools)에 적용합니다. 강제 수단은 세 겹입니다.

1. **언어 버전 고정**: `Directory.Build.props`가 `LangVersion=15`를 정하고 다른 값이면 빌드를 멈춥니다. preview 기능(C# 15 메모리 안전성 등)은 쓰지 않습니다.
2. **IDE 규칙을 빌드 오류로**: `.editorconfig`의 규칙을 `EnforceCodeStyleInBuild`와 `TreatWarningsAsErrors`로 검사합니다.
3. **`tool csharp`**: 분석기가 다루지 않는 C# 14, 15 규칙을 구문 트리로 검사합니다(턴 게이트 `csharp` 단계, `tool check`).

### 3.1 C# 15 기능과 사용 규칙
| 기능 | 이렇게 씁니다 | 이렇게 쓰지 않습니다 | 검사 |
|---|---|---|---|
| 컬렉션 식 인자 | `List<string> names = [with(capacity: n), .. values];` `Dictionary<string, int> map = [with(StringComparer.Ordinal)];` | `new List<string>(n)`, `var map = new Dictionary<string, int>(StringComparer.Ordinal);` | IDE0028, IDE0300~0305, CB003 |
| union 타입 | `public union Pet(Cat, Dog, Bird);` + 분기 없는 완전한 `switch` | object와 `is` 검사, 공용 기반 클래스 + `_ => throw` | CB004 |
| closed 계층 | `public closed record class GateState;` + 파생 record | `abstract` 기반 + `_ => throw new UnreachableException()` | CB004 |
| 확장 인덱서, 확장 멤버 | `extension(IEnumerable<int> s) { public int this[int i] => …; }` | `public static T At<T>(this IEnumerable<T> s, int i)` | CB002 |
| 레이블 break/continue | `outer: for (…) { … break outer; }` | `goto`, 탈출용 bool 플래그 | CB001 |
| 정적 인터페이스 멤버 | `public static double ToMeters(double cm) => cm / 100;`를 인터페이스에 둡니다 | 같은 일을 하는 별도 정적 도우미 클래스 | 리뷰 |

선택 기준: 서로 관계없는 기존 타입을 묶으면 `union`, 같은 개념의 변형을 새로 설계하면 `closed` 계층을 씁니다.

### 3.2 C# 14 이하 최신 문법 (함께 강제)
| 기능 | 이렇게 씁니다 | 검사 |
|---|---|---|
| `field` 키워드 | `public int Value { get; set => field = Math.Max(0, value); }` | CB006, IDE0032 |
| null 조건 대입 | `customer?.Order = order;` | CB005 |
| 확장 블록 | `extension<T>(IEnumerable<T> source) { public bool IsEmpty => !source.Any(); }` | CB002 |
| `nameof` 비바인딩 제네릭 | `nameof(List<>)` | IDE0340 |
| 파일 범위 namespace | `namespace CsCheckBook.C14.Examples;` | IDE0161 |
| primary constructor | `internal sealed class Repo(IClock clock)` | IDE0290 |
| 컬렉션 식 | `int[] xs = [1, 2, 3];`, `[.. a, .. b]` | IDE0028, IDE0300~0305 |
| 패턴 매칭 | `is not null`, `is (A or B)`, 속성 패턴, `switch` 식 | IDE0019, 0020, 0066, 0078, 0083, 0170 |
| 대상 형식 `new()` | `Counter c = new();` | IDE0090 |
| 범위, 인덱스 | `s[1..]`, `xs[^1]` | IDE0056, 0057 |
| 잠금 | `System.Threading.Lock` | IDE0330 |
| using 선언 | `using var stream = …;` | IDE0063 |
| 원시, UTF-8 문자열 | `"""…"""`, `"abc"u8` | IDE0230 |

### 3.3 `tool csharp` 규칙 목록
| ID | 잡는 것 | 고치는 법 |
|---|---|---|
| CB000 | C# 15로 파싱되지 않는 코드(preview 문법 포함) | C# 15 정식 문법으로 |
| CB001 | `goto` | 레이블 `break`/`continue` |
| CB002 | `this` 매개변수 확장 메서드 | `extension(…)` 블록 |
| CB003 | List, HashSet, SortedSet, Dictionary, SortedDictionary, Concurrent* 생성자 호출 | `[]`, `[with(…)]`, `[.. src]` |
| CB004 | 타입 패턴 `switch` 식의 `_ => throw` | `union` 또는 `closed` 계층 |
| CB005 | `if (x != null) x.P = v;` | `x?.P = v;` |
| CB006 | 프로퍼티 하나에서만 쓰는 private 백킹 필드 | `field` 키워드 |
| CB100 | csproj의 `LangVersion` 재정의 | 삭제(15 고정 상속) |
| CB101 | `NoWarn`으로 IDE 규칙 끄기 | 코드를 고칩니다 |
| CB102 | `EnforceCodeStyleInBuild=false` | 삭제 |
| CB103 | net11.0이 아닌 `TargetFramework` | 삭제(상속) |
| CB104 | `#pragma warning disable IDE…`, `SuppressMessage`로 IDE 규칙 끄기 | 코드를 고칩니다 |

예외: IDE0250, IDE0251(readonly struct)은 `union` 선언에 오탐을 내므로 suggestion으로 둡니다. 새 규칙이나 예외는 D-###으로 기록하고 이 표와 `tools/CsCheckBook.Tools/Policy/CSharpLintCommand.cs`를 함께 고칩니다.

## 4. 테스트 코드 명명과 태그
- 클래스: `<주제>Examples`, `CnnEk_<주제>Exercise` / `CnnEk_<주제>Solution`, `CnnFacts`. SUT 변형: `<이름>Bug1`, `<이름>Mutants`.
- 메서드: 영어 `<행동>_<조건>` 문장형. 과제 스텁과 정답은 같은 메서드 이름입니다.
- 태그는 `[Property(key, value)]`: Objective, Exercise, Qa, Practice, Chapter, Rule. Slow는 `[Category("Slow")]` + `[Explicit]`.
- 실패 시연은 `ShouldFail.With`로 감싸 green으로 둡니다. 성능 테스트는 Release와 `raiseexception: false`를 씁니다.

## 5. 스니펫과 자리표시자
- 코드 스니펫: `// <snippet id="Cnn-이름">` … `// </snippet>`. 본문에는 `gen:snippet:ID` 생성 블록으로 넣습니다.
- 작성할 곳은 `<!-- TODO(작성): 섹션 -->`로 표시하고, 작성이 끝나면 지웁니다.
