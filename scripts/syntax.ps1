<#
.SYNOPSIS
  저장소의 모든 ps1을 PowerShell 파서로 검사합니다(실행하지 않음). 턴 게이트의 ps1 단계입니다.
.DESCRIPTION
  게이트가 실행하지 않는 스크립트(clean.ps1, list.ps1, lab의 sweep.ps1 등)의 구문 오류를 잡습니다.
  키워드를 명령 이름으로 쓴 곳도 오류로 봅니다. 예: Write-Host ((if ($x) { 1 } else { 2 }) + 1)은 파서가 통과시키지만,
  실행하면 'if'를 cmdlet으로 찾다가 실패합니다. 식 안에서는 $(if …)로 씁니다.
  스크립트는 Windows PowerShell 5.1과 PowerShell 7에서 모두 돌아야 하므로(CLAUDE.md 10절), 다른 판의 PowerShell이
  설치돼 있으면 그 파서로도 한 번 더 검사합니다. 7 전용 문법(?:, &&, ??)은 5.1 파서만 잡습니다.
  reference/, bin, obj, TestResults, .git 아래는 보지 않습니다.
.EXAMPLE
  .\scripts\syntax.ps1
.EXAMPLE
  .\scripts\syntax.ps1 -Path C:\temp\copy -ThisEditionOnly
#>
[CmdletBinding()]
param([string]$Path, [switch]$ThisEditionOnly, [switch]$DryRun)
. (Join-Path $PSScriptRoot '_common.ps1')

# _common.ps1이 $script:Root(저장소 루트)를 쓰므로 검사 루트는 $Path로 받습니다.
$base = $script:Root
if ($Path) { $base = (Resolve-Path $Path).Path }
$skip = '[\\/](reference|bin|obj|TestResults|\.git)[\\/]'
$files = @(Get-ChildItem -Path $base -Recurse -File -Filter '*.ps1' -Force |
    Where-Object { $_.FullName.Substring($base.Length) -notmatch $skip } |
    Sort-Object FullName)
$edition = "PowerShell $($PSVersionTable.PSVersion.Major).$($PSVersionTable.PSVersion.Minor)"
Write-Host ("> [System.Management.Automation.Language.Parser]::ParseFile  # {0}, ps1 {1}개" -f $edition, $files.Count) -ForegroundColor Cyan
if ($DryRun) { exit 0 }

# 명령 자리에 오면 파서는 통과시키지만 실행 때 cmdlet을 찾다 실패하는 키워드입니다. foreach는 ForEach-Object의 별칭이라 뺍니다.
$keywords = @('if', 'elseif', 'else', 'for', 'while', 'do', 'until', 'switch', 'try', 'catch', 'finally', 'function', 'filter', 'param', 'trap', 'data', 'class', 'enum', 'begin', 'process', 'end')
$errors = 0
foreach ($f in $files) {
    $rel = $f.FullName.Substring($base.Length).TrimStart('\', '/')
    $parseErrors = $null
    $ast = [System.Management.Automation.Language.Parser]::ParseFile($f.FullName, [ref]$null, [ref]$parseErrors)
    foreach ($e in @($parseErrors)) {
        $errors++
        Write-Host ("{0}:{1}:{2}: {3}" -f $rel, $e.Extent.StartLineNumber, $e.Extent.StartColumnNumber, $e.Message) -ForegroundColor Red
    }
    $calls = $ast.FindAll({ param($n) $n -is [System.Management.Automation.Language.CommandAst] }, $true)
    foreach ($c in @($calls)) {
        $name = $c.GetCommandName()
        if ($name -and $keywords -contains $name) {
            $errors++
            Write-Host ("{0}:{1}:{2}: 키워드 '{3}'를 명령 자리에 씁니다. 식 안에서는 `$({3} …)로 감쌉니다" -f $rel, $c.Extent.StartLineNumber, $c.Extent.StartColumnNumber, $name) -ForegroundColor Red
        }
    }
}
Write-Host ("syntax ({0}): ps1 {1}개, 오류 {2}개" -f $edition, $files.Count, $errors)
$code = 0
if ($errors -gt 0) { $code = 1 }

if (-not $ThisEditionOnly) {
    $other = 'pwsh'
    if ($PSVersionTable.PSEdition -eq 'Core') { $other = 'powershell' }
    if (Get-Command $other -ErrorAction SilentlyContinue) {
        $otherArgs = @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', $PSCommandPath, '-Path', $base, '-ThisEditionOnly')
        Write-Host ('> ' + (Format-Command $other $otherArgs)) -ForegroundColor Cyan
        & $other @otherArgs
        if ($LASTEXITCODE -ne 0) { $code = 1 }
    }
    else { Write-Host "다른 판의 PowerShell($other)을 찾지 못해 그 파서 검사는 건너뜁니다" -ForegroundColor Yellow }
}
exit $code
