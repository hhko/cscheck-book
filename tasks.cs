#!/usr/bin/env -S dotnet --
#:package YamlDotNet
#:package Microsoft.CodeAnalysis.CSharp
#:package PublicApiGenerator
#:property PublishAot=false
#:include tools/CsCheckBook.Tools/ApiInventory.cs
#:include tools/CsCheckBook.Tools/ApiModels.cs
#:include tools/CsCheckBook.Tools/Book.cs
#:include tools/CsCheckBook.Tools/BookLayout.cs
#:include tools/CsCheckBook.Tools/Check.cs
#:include tools/CsCheckBook.Tools/Cli.cs
#:include tools/CsCheckBook.Tools/Coverage.cs
#:include tools/CsCheckBook.Tools/CSharpLint.cs
#:include tools/CsCheckBook.Tools/Encoding.cs
#:include tools/CsCheckBook.Tools/Gate.cs
#:include tools/CsCheckBook.Tools/GateLog.cs
#:include tools/CsCheckBook.Tools/Infrastructure.cs
#:include tools/CsCheckBook.Tools/Inventory.cs
#:include tools/CsCheckBook.Tools/Render.cs
#:include tools/CsCheckBook.Tools/RunCommands.cs
#:include tools/CsCheckBook.Tools/Scaffold.cs
#:include tools/CsCheckBook.Tools/SelfTest.cs
#:include tools/CsCheckBook.Tools/Sources.cs
#:include tools/CsCheckBook.Tools/Ssot.cs
#:include tools/CsCheckBook.Tools/Terms.cs
#:include tools/CsCheckBook.Tools/Upstream.cs
#:include tools/CsCheckBook.Tools/Usage.cs
#:include tools/CsCheckBook.Tools/Validate.cs

// 저장소 작업의 단일 진입점입니다(D-042). 로직은 tools/CsCheckBook.Tools에 있고, 이 파일은 그 소스를 함께 컴파일해 인자를 넘기기만 합니다.
// Windows: dotnet tasks.cs -- <명령>    Linux, macOS: ./tasks.cs <명령>    명령 목록: dotnet tasks.cs -- help
// #:include는 와일드카드 없이 파일마다 적습니다(와일드카드는 빌드 캐시를 끕니다). 목록은 TasksEntryTests가 도구 프로젝트와 대조합니다.
return await CsCheckBook.Tools.Cli.RunAsync(args);
