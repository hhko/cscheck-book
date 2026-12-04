<#
.SYNOPSIS
  CsCheck 공개 API 인벤토리와 커버리지. 기본은 빌드 → usage → coverage.
.DESCRIPTION
  -Refresh는 snapshot, release-notes, release-map suggest부터 다시 수집합니다.
  -Version과 -DiffFrom은 새 버전을 수집하고 현재 버전과의 공개 API 차이를 api/diff-*.md로 냅니다.
.EXAMPLE
  .\scripts\api.ps1
.EXAMPLE
  .\scripts\api.ps1 -Refresh
.EXAMPLE
  .\scripts\api.ps1 -Version 5.1.0 -DiffFrom 5.0.2
#>
[CmdletBinding()]
param([switch]$Refresh, [string]$Version, [string]$DiffFrom, [switch]$Planned, [switch]$NoBuild, [switch]$DryRun)
. (Join-Path $PSScriptRoot '_common.ps1')

function Step([string[]]$a) {
    $code = Invoke-Tool $a -DryRun:$DryRun
    if ($code -ne 0) { throw ("실패: tool " + ($a -join ' ')) }
}
if ($Version) {
    Step @('snapshot', '--version', $Version)
    Step @('release-notes')
    if ($DiffFrom) { Step @('diff', '--from', $DiffFrom, '--to', $Version) }
    exit 0
}
if ($Refresh) {
    Step @('snapshot')
    Step @('release-notes')
    Step @('release-map', 'suggest')
}
if (-not $Planned) {
    if (-not $NoBuild) {
        & (Join-Path $PSScriptRoot 'build.ps1') -DryRun:$DryRun
        if ($LASTEXITCODE -ne 0) { throw '빌드 실패' }
    }
    Step @('usage')
    exit (Invoke-Tool @('coverage') -DryRun:$DryRun)
}
exit (Invoke-Tool @('coverage', '--planned', '--check') -DryRun:$DryRun)
