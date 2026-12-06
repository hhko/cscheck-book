# CsCheckBook.Tools

교재 저장소의 운영 도구입니다. 진입점은 저장소 루트의 `tasks.cs`이고(`dotnet tasks.cs -- help`), 이 프로젝트는 같은 소스를 일반 콘솔 앱으로도 빌드합니다(`Program.cs`).
소스는 주제별 폴더에 두고, 네임스페이스는 폴더를 따릅니다(`CsCheckBook.Tools.<폴더>`). 폴더 이름은 타입 이름과 겹치지 않게 짓습니다. 겹치면 다른 폴더의 코드에서 그 이름이 타입 대신 네임스페이스로 해석됩니다.
파일 하나에 주요 타입 하나를 두고 파일 이름을 그 타입 이름으로 짓습니다(`UpstreamCommand.cs`). 그 타입만 쓰는 작은 레코드는 같은 파일에 둡니다. 여러 파일이 함께 쓰는 DTO 묶음만 `<주제>Models.cs`(`SsotModels.cs`, `ApiModels.cs`)에 모읍니다.

| 폴더 | 주제 | 명령 |
|---|---|---|
| `Core/` | 명령 분배, 인자 해석, 저장소 루트, JSON, NuGet 같은 공통 기반 | `help` |
| `Model/` | SSOT 모델과 읽기, 교차 검증, 테스트 코드 인벤토리 | `ssot` |
| `Generation/` | 생성물 렌더링, lab과 capstone 뼈대 생성과 자기완결 검사 | `render`, `scaffold` |
| `Tasks/` | 빌드, 테스트, 과제 실행과 저장소 배치 | `build`, `test`, `exercise`, `list`, `clean`, `api`, `upstream update`, `check --full` |
| `Content/` | 본문 검사와 용어 린트 | `rules`, `verify-book`, `terms` |
| `Sources/` | upstream 출처 해시와 원본 갱신 | `sources`, `upstream fetch` |
| `Api/` | CsCheck 공개 API 인벤토리, 사용, 커버리지 | `snapshot`, `release-notes`, `release-map`, `diff`, `usage`, `coverage` |
| `Gates/` | 게이트 판정과 기록, 검사 묶음, 자기 검증 | `gate`, `ledger`, `reference`, `gates`, `progress`, `status`, `contract`, `check`, `selftest` |
| `Policy/` | C# 15 문법 강제와 인코딩 정책 | `csharp`, `encoding` |

새 파일은 주제에 맞는 폴더에 두고 `tasks.cs`의 `#:include`에 한 줄을 더합니다. 새 주제가 생기면 이 표에 폴더를 더합니다. `TasksEntryTests`가 `#:include` 목록, 이 표, 네임스페이스, 파일 이름을 실제 소스와 대조합니다.
