<#
.SYNOPSIS
  장, Part 목록과 장 상태(curriculum status), 프로젝트 경로, 과제 수를 보여 줍니다.
.EXAMPLE
  .\scripts\list.ps1
.EXAMPLE
  .\scripts\list.ps1 -Part P4
.EXAMPLE
  .\scripts\list.ps1 -Chapter C14
#>
[CmdletBinding()]
param([string]$Part, [string]$Chapter)
. (Join-Path $PSScriptRoot '_common.ps1')

if ($Chapter) {
    $c = Get-Chapter $Chapter
    Write-Host "$($c.id) $($c.title) [$($c.status)] 폴더 $($c.dir)"
    $rows = @($c.exercises | ForEach-Object { [pscustomobject]@{ ID = $_.id; 유형 = $_.type; 제목 = $_.title } })
    if ($rows.Count -gt 0) { Write-Table $rows @('ID', '유형', '제목') }
    exit 0
}
if ($Part) { $chs = Get-PartChapters $Part } else { $chs = @((Get-Book).chapters) }
$rows = @($chs | ForEach-Object { [pscustomobject]@{ 장 = $_.id; Part = $_.part; 상태 = $_.status; 제목 = $_.title; 폴더 = $_.dir; 과제 = @($_.exercises).Count } })
Write-Table $rows @('장', 'Part', '상태', '제목', '폴더', '과제')
exit 0
