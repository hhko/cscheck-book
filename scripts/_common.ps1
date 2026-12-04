<#
.SYNOPSIS
  scripts/*.ps1 공통 함수(dot-source 전용). Windows PowerShell 5.1과 PowerShell 7 공통 문법만 씁니다.
#>
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$OutputEncoding = [System.Text.Encoding]::UTF8

$script:Root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path

function Get-RepoPath([string]$Relative) {
    return (Join-Path $script:Root ($Relative -replace '/', '\'))
}

function Read-JsonFile([string]$Relative) {
    $path = Get-RepoPath $Relative
    if (-not (Test-Path $path)) { throw "파일이 없습니다: $Relative (먼저 .\scripts\tool.ps1 render)" }
    return (Get-Content -Raw -Encoding UTF8 -Path $path | ConvertFrom-Json)
}

function Get-Book { return (Read-JsonFile 'scripts/chapters.json') }

function Get-Chapter([string]$Id) {
    $book = Get-Book
    $c = @($book.chapters | Where-Object { $_.id -eq $Id.ToUpperInvariant() })
    if ($c.Count -eq 0) { throw "없는 장입니다: $Id (.\scripts\list.ps1로 목록 확인)" }
    return $c[0]
}

function Get-PartChapters([string]$Id) {
    $book = Get-Book
    $p = @($book.parts | Where-Object { $_.id -eq $Id.ToUpperInvariant() })
    if ($p.Count -eq 0) { throw "없는 Part입니다: $Id" }
    return @($p[0].chapters | ForEach-Object { Get-Chapter $_ })
}

function Format-Command([string]$Exe, [string[]]$Arguments) {
    $parts = @($Exe) + @($Arguments | ForEach-Object { if ($_ -match '[\s&]') { '"' + $_ + '"' } else { $_ } })
    return ($parts -join ' ')
}

# dotnet 같은 외부 명령을 실행합니다. 명령을 먼저 출력하고, -DryRun이면 출력만 합니다.
function Invoke-External([string]$Exe, [string[]]$Arguments, [switch]$DryRun, [string]$WorkDir) {
    Write-Host ('> ' + (Format-Command $Exe $Arguments)) -ForegroundColor Cyan
    if ($DryRun) { return 0 }
    $previous = Get-Location
    if ($WorkDir) { Set-Location $WorkDir } else { Set-Location $script:Root }
    try {
        $eap = $ErrorActionPreference
        $ErrorActionPreference = 'Continue'
        # 출력은 호스트(정보 스트림)로 보내고 함수 반환값에는 종료 코드만 남깁니다.
        & $Exe @Arguments 2>&1 | ForEach-Object { Write-Host ([string]$_) }
        $code = $LASTEXITCODE
        $ErrorActionPreference = $eap
    }
    finally { Set-Location $previous }
    return [int]$code
}

function Get-ToolDll { return (Get-RepoPath (Get-Book).tools.dll) }

# 도구가 없거나 소스가 더 새로우면 Release로 빌드합니다.
function Initialize-Tool([switch]$DryRun) {
    $dll = Get-ToolDll
    $needs = -not (Test-Path $dll)
    if (-not $needs) {
        $stamp = (Get-Item $dll).LastWriteTimeUtc
        $newer = @(Get-ChildItem -Path (Get-RepoPath 'tools/CsCheckBook.Tools') -Recurse -Include *.cs, *.csproj -File |
            Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' -and $_.LastWriteTimeUtc -gt $stamp })
        $needs = $newer.Count -gt 0
    }
    if ($needs) {
        $code = Invoke-External 'dotnet' @('build', 'tools/CsCheckBook.Tools/CsCheckBook.Tools.csproj', '-c', 'Release', '-nologo', '-v', 'q') -DryRun:$DryRun
        if ($code -ne 0) { throw "도구 빌드 실패(exit $code)" }
    }
}

function Invoke-Tool([string[]]$Arguments, [switch]$DryRun) {
    Initialize-Tool -DryRun:$DryRun
    return (Invoke-External 'dotnet' (@((Get-ToolDll)) + $Arguments) -DryRun:$DryRun)
}

# TRX 파일(하위 폴더 포함)의 합계를 읽습니다.
function Read-TrxCounts([string]$Dir) {
    $sum = [ordered]@{ total = 0; passed = 0; failed = 0; skipped = 0; files = 0 }
    if (-not (Test-Path $Dir)) { return $sum }
    foreach ($f in Get-ChildItem -Path $Dir -Recurse -Filter *.trx -File) {
        [xml]$x = Get-Content -Raw -Encoding UTF8 -Path $f.FullName
        $c = $x.TestRun.ResultSummary.Counters
        $sum.total += [int]$c.total
        $sum.passed += [int]$c.passed
        $sum.failed += [int]$c.failed + [int]$c.error + [int]$c.timeout + [int]$c.aborted
        $sum.skipped += [int]$c.notExecuted
        $sum.files += 1
    }
    return $sum
}

function Format-Counts($Counts) {
    return ('total: {0} succeeded: {1} failed: {2} skipped: {3}' -f $Counts.total, $Counts.passed, $Counts.failed, $Counts.skipped)
}

function New-ResultsDir([string]$Name) {
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $dir = Get-RepoPath ("TestResults/$Name-$stamp")
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
    return $dir
}

function Write-Table([object[]]$Rows, [string[]]$Columns) {
    Write-Host ('| ' + ($Columns -join ' | ') + ' |')
    Write-Host ('|' + (($Columns | ForEach-Object { '---' }) -join '|') + '|')
    foreach ($r in $Rows) { Write-Host ('| ' + (($Columns | ForEach-Object { [string]$r.$_ }) -join ' | ') + ' |') }
}
