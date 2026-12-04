<#
.SYNOPSIS
  코드 과제 하나를 실행합니다. 스텁은 구현 전에는 실패하는 것이 정상입니다.
.EXAMPLE
  .\scripts\exercise.ps1 C14-E1
.EXAMPLE
  .\scripts\exercise.ps1 C14-E1 -Solution
.EXAMPLE
  .\scripts\exercise.ps1 -Chapter C14 -List
#>
[CmdletBinding()]
param(
    [Parameter(Position = 0)][string]$Id,
    [switch]$Solution,
    [string]$Chapter,
    [switch]$List,
    [switch]$NoBuild,
    [ValidateSet('Release', 'Debug')][string]$Configuration = 'Release',
    [switch]$DryRun
)
. (Join-Path $PSScriptRoot '_common.ps1')

if ($List) {
    if (-not $Chapter) { throw '-List에는 -Chapter가 필요합니다' }
    $c = Get-Chapter $Chapter
    $rows = @($c.exercises | ForEach-Object { [pscustomobject]@{ ID = $_.id; 유형 = $_.type; 제목 = $_.title } })
    if ($rows.Count -eq 0) { Write-Host "$($c.id)에 등록된 과제가 없습니다"; exit 0 }
    Write-Table $rows @('ID', '유형', '제목')
    exit 0
}
if (-not $Id) { throw '과제 ID가 필요합니다(예: C14-E1)' }
$Id = $Id.ToUpperInvariant()
if ($Id -notmatch '^(C\d{2})-E\d+$') { throw "과제 ID 형식은 Cnn-Ek입니다: $Id" }
$c = Get-Chapter $Matches[1]
$ex = @($c.exercises | Where-Object { $_.id -eq $Id })
if ($ex.Count -eq 0) {
    Write-Host "없는 과제입니다: $Id" -ForegroundColor Red
    Write-Host "목록: .\scripts\exercise.ps1 -Chapter $($c.id) -List"
    exit 1
}
if ($Solution) { $run = $ex[0].solution } else { $run = $ex[0].stub }
$a = @('test', '--project', $run.project, '-c', $Configuration, '--treenode-filter', $run.filter)
if ($NoBuild) { $a += '--no-build' }
$code = Invoke-External 'dotnet' $a -DryRun:$DryRun
if ($code -eq 8) { Write-Host "아직 코드가 없는 과제입니다: $Id" -ForegroundColor Yellow; exit 1 }
if (-not $Solution -and $code -ne 0) { Write-Host '스텁이 실패했습니다. 과제를 구현하기 전에는 정상입니다.' -ForegroundColor Yellow }
exit $code
