<#
.SYNOPSIS
  upstream CsCheck 원본(reference/)을 새 릴리스로 갱신합니다.
.DESCRIPTION
  NuGet nuspec에서 그 버전을 빌드한 커밋을 찾아, 그 커밋의 소스로 reference/CsCheck-master를 다시 만듭니다.
  ssot/sources.yaml의 upstream과 Directory.Packages.props의 CsCheckVersion도 함께 바꿉니다.
  그다음 ssot validate와 sources drift로 바뀐 인용 출처를 보여 주고 멈춥니다.
  sources rehash는 하지 않습니다. 바뀐 출처를 사람이 열어 줄 범위와 본문을 고친 뒤에 돌립니다(D-037).
.EXAMPLE
  .\scripts\upstream.ps1 -Version 5.0.3
.EXAMPLE
  .\scripts\upstream.ps1 -Version 5.0.3 -DryRun
#>
[CmdletBinding()]
param([Parameter(Mandatory = $true)][string]$Version, [switch]$DryRun)
. (Join-Path $PSScriptRoot '_common.ps1')

$code = Invoke-Tool @('upstream', 'fetch', '--version', $Version) -DryRun:$DryRun
if ($code -ne 0) { throw ('실패: tool upstream fetch --version ' + $Version) }
$validate = Invoke-Tool @('ssot', 'validate') -DryRun:$DryRun
$drift = Invoke-Tool @('sources', 'drift') -DryRun:$DryRun

Write-Host ''
Write-Host '다음 단계는 사람이 합니다.' -ForegroundColor Yellow
Write-Host '  1. sources drift가 보고한 출처를 열어 줄 범위(lines)와 본문 인용을 고친 뒤 .\scripts\tool.ps1 sources rehash'
Write-Host '  2. .\scripts\api.ps1 -Version <새 버전> -DiffFrom <이전 버전>으로 공개 API 차이를 확인'
Write-Host '  3. 결정(D-###)에 바뀐 점과 fetch가 출력한 "- reference-sha256: ..." 줄을 기록'
Write-Host '  4. .\scripts\build.ps1, .\scripts\test.ps1, .\scripts\gate.ps1 -Turn'
if ($validate -ne 0 -or $drift -ne 0) { exit 1 }
exit 0
