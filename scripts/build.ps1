<#
.SYNOPSIS
  솔루션, 장, Part, 실무 예제, 도구를 빌드합니다(기본 Release).
.DESCRIPTION
  인자가 없으면 CsCheckBook.slnx 전체를 빌드합니다. 실행할 dotnet 명령을 먼저 출력합니다.
.EXAMPLE
  .\scripts\build.ps1
.EXAMPLE
  .\scripts\build.ps1 -Chapter C14
.EXAMPLE
  .\scripts\build.ps1 -Part P4 -DryRun
#>
[CmdletBinding()]
param(
    [string]$Chapter,
    [string]$Part,
    [switch]$Capstone,
    [switch]$Tools,
    [ValidateSet('Release', 'Debug')][string]$Configuration = 'Release',
    [switch]$DryRun
)
. (Join-Path $PSScriptRoot '_common.ps1')

$book = Get-Book
$projects = @()
if ($Chapter) {
    $c = Get-Chapter $Chapter
    if ($c.kind -eq 'capstone') { $projects += $book.capstone.solution } else { $projects += $c.project }
}
elseif ($Part) {
    foreach ($c in Get-PartChapters $Part) {
        if ($c.kind -eq 'capstone') { $p = $book.capstone.solution } else { $p = $c.project }
        if ($projects -notcontains $p) { $projects += $p }
    }
}
elseif ($Capstone) { $projects += $book.capstone.solution }
elseif ($Tools) {
    $projects += $book.tools.project
    if (Test-Path (Get-RepoPath $book.tools.tests)) { $projects += $book.tools.tests }
}
else { $projects += $book.solution }

$rows = @()
$failed = 0
foreach ($p in $projects) {
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $code = Invoke-External 'dotnet' @('build', $p, '-c', $Configuration, '-nologo') -DryRun:$DryRun
    $sw.Stop()
    if ($code -ne 0) { $failed++ }
    $result = 'PASS'
    if ($code -ne 0) { $result = "FAIL($code)" }
    $rows += [pscustomobject]@{ 대상 = $p; 결과 = $result; '시간(초)' = [math]::Round($sw.Elapsed.TotalSeconds, 1) }
}
if ($projects.Count -gt 1) { Write-Table $rows @('대상', '결과', '시간(초)') }
if ($failed -gt 0) { exit 1 }
exit 0
