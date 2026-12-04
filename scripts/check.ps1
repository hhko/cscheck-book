<#
.SYNOPSIS
  수시 점검(기록하지 않음). -Summary는 정적 검사와 지표만, 인자가 없으면 빌드 → 전체 테스트 → tool check --all.
.EXAMPLE
  .\scripts\check.ps1 -Summary
.EXAMPLE
  .\scripts\check.ps1 -IncludeSlow
#>
[CmdletBinding()]
param([switch]$Summary, [switch]$IncludeSlow, [switch]$DryRun)
. (Join-Path $PSScriptRoot '_common.ps1')

if ($Summary) { exit (Invoke-Tool @('check', '--summary') -DryRun:$DryRun) }
$failed = 0
& (Join-Path $PSScriptRoot 'build.ps1') -DryRun:$DryRun
if ($LASTEXITCODE -ne 0) { $failed++ }
& (Join-Path $PSScriptRoot 'test.ps1') -NoBuild -DryRun:$DryRun
if ($LASTEXITCODE -ne 0) { $failed++ }
if ($IncludeSlow) {
    & (Join-Path $PSScriptRoot 'test.ps1') -Slow -NoBuild -DryRun:$DryRun
    if ($LASTEXITCODE -ne 0) { $failed++ }
}
$code = Invoke-Tool @('check', '--all') -DryRun:$DryRun
if ($code -ne 0) { $failed++ }
if ($failed -gt 0) { exit 1 }
exit 0
