<#
.SYNOPSIS
  도구 CLI(tools/CsCheckBook.Tools)를 실행합니다. 소스가 바뀌었으면 먼저 Release로 빌드합니다.
.EXAMPLE
  .\scripts\tool.ps1 ssot validate
.EXAMPLE
  .\scripts\tool.ps1 render --verify
.EXAMPLE
  .\scripts\tool.ps1 csharp
#>
param([Parameter(ValueFromRemainingArguments = $true)][string[]]$ToolArgs)
. (Join-Path $PSScriptRoot '_common.ps1')
if ($null -eq $ToolArgs) { $ToolArgs = @('--help') }
exit (Invoke-Tool $ToolArgs)
