#!/usr/bin/env -S dotnet --
#:package YamlDotNet
#:package Microsoft.CodeAnalysis.CSharp
#:package PublicApiGenerator
#:property PublishAot=false
#:include tools/CsCheckBook.Tools/Api/ApiModels.cs
#:include tools/CsCheckBook.Tools/Api/CoverageCommand.cs
#:include tools/CsCheckBook.Tools/Api/DiffCommand.cs
#:include tools/CsCheckBook.Tools/Api/ReleaseMapCommand.cs
#:include tools/CsCheckBook.Tools/Api/ReleaseNotesCommand.cs
#:include tools/CsCheckBook.Tools/Api/RoslynApi.cs
#:include tools/CsCheckBook.Tools/Api/Scope.cs
#:include tools/CsCheckBook.Tools/Api/SnapshotCommand.cs
#:include tools/CsCheckBook.Tools/Api/UsageCommand.cs
#:include tools/CsCheckBook.Tools/Content/BookCommands.cs
#:include tools/CsCheckBook.Tools/Content/TermsCommand.cs
#:include tools/CsCheckBook.Tools/Core/Args.cs
#:include tools/CsCheckBook.Tools/Core/Cli.cs
#:include tools/CsCheckBook.Tools/Core/Diagnostics.cs
#:include tools/CsCheckBook.Tools/Core/Git.cs
#:include tools/CsCheckBook.Tools/Core/Hashing.cs
#:include tools/CsCheckBook.Tools/Core/Json.cs
#:include tools/CsCheckBook.Tools/Core/NuGet.cs
#:include tools/CsCheckBook.Tools/Core/Repo.cs
#:include tools/CsCheckBook.Tools/Core/TextFile.cs
#:include tools/CsCheckBook.Tools/Core/ToolException.cs
#:include tools/CsCheckBook.Tools/Core/Versions.cs
#:include tools/CsCheckBook.Tools/Gates/CheckCommand.cs
#:include tools/CsCheckBook.Tools/Gates/GateCommands.cs
#:include tools/CsCheckBook.Tools/Gates/GateLog.cs
#:include tools/CsCheckBook.Tools/Gates/GateRunCommand.cs
#:include tools/CsCheckBook.Tools/Gates/SelfTestCommand.cs
#:include tools/CsCheckBook.Tools/Generation/RenderCommand.cs
#:include tools/CsCheckBook.Tools/Generation/ScaffoldCommand.cs
#:include tools/CsCheckBook.Tools/Model/Inventory.cs
#:include tools/CsCheckBook.Tools/Model/SchemaCommand.cs
#:include tools/CsCheckBook.Tools/Model/Ssot.cs
#:include tools/CsCheckBook.Tools/Model/SsotModels.cs
#:include tools/CsCheckBook.Tools/Model/ValidateCommand.cs
#:include tools/CsCheckBook.Tools/Policy/CSharpLintCommand.cs
#:include tools/CsCheckBook.Tools/Policy/EncodingCommand.cs
#:include tools/CsCheckBook.Tools/Policy/ScriptsCommand.cs
#:include tools/CsCheckBook.Tools/Sources/SourcesCommand.cs
#:include tools/CsCheckBook.Tools/Sources/UpstreamCommand.cs
#:include tools/CsCheckBook.Tools/Tasks/BookLayout.cs
#:include tools/CsCheckBook.Tools/Tasks/OutputCapture.cs
#:include tools/CsCheckBook.Tools/Tasks/Proc.cs
#:include tools/CsCheckBook.Tools/Tasks/RunCommands.cs
#:include tools/CsCheckBook.Tools/Tasks/TrxCounts.cs

// 저장소 작업의 단일 진입점입니다(D-042). 로직은 tools/CsCheckBook.Tools에 있고, 이 파일은 그 소스를 함께 컴파일해 인자를 넘기기만 합니다.
// Windows: dotnet tasks.cs -- <명령>    Linux, macOS: ./tasks.cs <명령>    명령 목록: dotnet tasks.cs -- help
// #:include는 와일드카드 없이 파일마다 적습니다(와일드카드는 빌드 캐시를 끕니다). 목록은 TasksEntryTests가 도구 프로젝트와 대조합니다.
return await CsCheckBook.Tools.Core.Cli.RunAsync(args);
