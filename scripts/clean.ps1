<#
.SYNOPSIS
  bin, obj, TestResults를 지웁니다(reference/는 건드리지 않음).
.EXAMPLE
  .\scripts\clean.ps1 -Chapter C14
.EXAMPLE
  .\scripts\clean.ps1 -DryRun
#>
[CmdletBinding()]
param([string]$Chapter, [switch]$DryRun)
. (Join-Path $PSScriptRoot '_common.ps1')

if ($Chapter) { $roots = @(Get-RepoPath (Get-Chapter $Chapter).dir) }
else { $roots = @('labs', 'capstone', 'tools') | ForEach-Object { Get-RepoPath $_ } }
$targets = @()
foreach ($r in $roots) {
    $targets += @(Get-ChildItem -Path $r -Recurse -Directory -Force | Where-Object { $_.Name -in @('bin', 'obj', 'TestResults') -and $_.FullName -notmatch '\\(bin|obj)\\.+\\(bin|obj)$' })
}
if (-not $Chapter) { $tr = Get-RepoPath 'TestResults'; if (Test-Path $tr) { $targets += Get-Item $tr } }
foreach ($t in $targets) {
    Write-Host ($(if ($DryRun) { '지울 폴더: ' } else { '삭제: ' }) + $t.FullName)
    if (-not $DryRun) { Remove-Item -LiteralPath $t.FullName -Recurse -Force }
}
if ($DryRun) { Write-Host ("DryRun: {0}개 폴더를 지우지 않았습니다" -f $targets.Count) }
else { Write-Host ("{0}개 폴더를 지웠습니다" -f $targets.Count) }
exit 0
