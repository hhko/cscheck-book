<#
.SYNOPSIS
  테스트를 실행합니다. 기본은 전체를 돌리고 [Explicit](과제 스텁, Slow)는 뺍니다.
.DESCRIPTION
  장의 실행 대상과 필터는 scripts/chapters.json(생성물)에서 읽습니다. 실행할 dotnet 명령을 먼저 출력합니다.
  결과는 TRX로 남기고 합계를 "total/succeeded/failed/skipped" 한 줄로 출력합니다.
  대상이 하나일 때 필터에 맞는 테스트가 없으면(MTP 종료 코드 8) 오류로 끝납니다.
.EXAMPLE
  .\scripts\test.ps1 -Chapter C14
.EXAMPLE
  .\scripts\test.ps1 -Chapter C14 -Kind Examples
.EXAMPLE
  .\scripts\test.ps1 -Part P6
.EXAMPLE
  .\scripts\test.ps1 -Slow
.EXAMPLE
  .\scripts\test.ps1 -Capstone
#>
[CmdletBinding()]
param(
    [string]$Chapter,
    [string]$Part,
    [ValidateSet('Examples', 'Facts', 'Specs', 'Solutions', 'Exercises')][string]$Kind,
    [switch]$Slow,
    [switch]$Capstone,
    [switch]$Tools,
    [switch]$Coverage,
    [switch]$List,
    [string]$Filter,
    [switch]$NoBuild,
    [string]$ResultsDir,
    [ValidateSet('Release', 'Debug')][string]$Configuration = 'Release',
    [switch]$DryRun
)
. (Join-Path $PSScriptRoot '_common.ps1')

$book = Get-Book

function Get-Targets($c, [bool]$many) {
    $out = @()
    if ($Kind) {
        $k = $c.kinds.PSObject.Properties[$Kind]
        if ($null -eq $k) { throw "$($c.id)에는 $Kind 종류가 없습니다" }
        $out += [pscustomobject]@{ name = "$($c.id) $Kind"; project = $k.Value.project; filter = $k.Value.filter; allowEmpty = $many }
    }
    elseif ($Slow) {
        $k = $c.kinds.Slow
        $out += [pscustomobject]@{ name = "$($c.id) Slow"; project = $k.project; filter = $k.filter; allowEmpty = $true }
    }
    else {
        foreach ($r in $c.runs) {
            $f = $null
            if ($r.PSObject.Properties['filter']) { $f = $r.filter }
            $out += [pscustomobject]@{ name = $c.id; project = $r.project; filter = $f; allowEmpty = ($many -or [bool]$r.allowEmpty) }
        }
    }
    return $out
}

$targets = @()
if ($Tools) {
    $targets += [pscustomobject]@{ name = 'tools'; project = $book.tools.tests; filter = $null; allowEmpty = $false; solution = $false }
}
elseif ($Capstone) {
    # 실무 예제 전체(OrderFlow.Tests, OrderFlow.Learning)를 솔루션 한 번으로 돌립니다. 장별 실행은 -Chapter C30~C34입니다.
    # lab 폴더 종류(-Kind)는 실무 예제에 없습니다. 시간을 재는 테스트는 전체 실행 때처럼 따로, 하나씩 돌립니다(D-023).
    if ($Kind) { throw '-Capstone에는 -Kind를 쓸 수 없습니다(장별 -Chapter C3x를 씁니다)' }
    if ($Slow) {
        $targets += [pscustomobject]@{ name = 'capstone Slow'; project = $book.capstone.solution; filter = '/*/*/*/*[Category=Slow]'; allowEmpty = $true; solution = $true }
    }
    else {
        $targets += [pscustomobject]@{ name = 'capstone'; project = $book.capstone.solution; filter = '/*/*/*/*[Category!=Timing]'; allowEmpty = $false; solution = $true }
        $targets += [pscustomobject]@{ name = 'capstone Timing'; project = $book.capstone.solution; filter = '/*/*/*/*[Category=Timing]'; allowEmpty = $true; solution = $true; serial = $true }
    }
}
elseif ($Chapter) {
    $targets += Get-Targets (Get-Chapter $Chapter) $false
}
elseif ($Part) {
    foreach ($c in Get-PartChapters $Part) { $targets += Get-Targets $c $true }
}
elseif ($Slow -and -not $Kind) {
    # 전체 Slow는 솔루션 한 번 실행으로 고릅니다(장마다 프로세스를 띄우지 않음).
    $targets += [pscustomobject]@{ name = 'all Slow'; project = $book.solution; filter = '/*/*/*/*[Category=Slow]'; allowEmpty = $true; solution = $true }
}
elseif ($Kind) {
    foreach ($c in $book.chapters) { $targets += Get-Targets $c $true }
}
elseif ($Filter) {
    $targets += [pscustomobject]@{ name = 'all'; project = $book.solution; filter = $null; allowEmpty = $false; solution = $true }
}
else {
    # 시간을 재는 테스트([Category("Timing")])는 다른 lab과 동시에 돌면 CPU 경합이 측정에 섞이므로(D-023),
    # 나머지를 먼저 병렬로 돌리고 측정 테스트는 모듈 하나, 테스트 하나씩 따로 돌립니다.
    $targets += [pscustomobject]@{ name = 'all'; project = $book.solution; filter = '/*/*/*/*[Category!=Timing]'; allowEmpty = $false; solution = $true }
    $targets += [pscustomobject]@{ name = 'all Timing'; project = $book.solution; filter = '/*/*/*/*[Category=Timing]'; allowEmpty = $true; solution = $true; serial = $true }
}
if ($Filter) { foreach ($t in $targets) { $t.filter = $Filter } }

if (-not $ResultsDir) { $ResultsDir = New-ResultsDir 'test' }
elseif (-not (Test-Path $ResultsDir)) { New-Item -ItemType Directory -Force -Path $ResultsDir | Out-Null }
$ResultsDir = (Resolve-Path $ResultsDir).Path

$rows = @()
$failed = 0
$i = 0
$seen = @{}
foreach ($t in $targets) {
    $i++
    $isSolution = $t.PSObject.Properties['solution'] -and $t.solution
    if ($isSolution) { $a = @('test', '--solution', $t.project) } else { $a = @('test', '--project', $t.project) }
    $a += @('-c', $Configuration)
    $key = $t.project
    if ($NoBuild -or $seen.ContainsKey($key)) { $a += '--no-build' }
    $seen[$key] = $true
    $sub = Join-Path $ResultsDir ('{0:00}-{1}' -f $i, ($t.name -replace '[^A-Za-z0-9-]', '_'))
    $a += @('--report-trx', '--results-directory', $sub)
    if ($t.filter) { $a += @('--treenode-filter', $t.filter) }
    if ($t.PSObject.Properties['serial'] -and $t.serial) { $a += @('--max-parallel-test-modules', '1', '--maximum-parallel-tests', '1') }
    if ($t.allowEmpty) { $a += @('--ignore-exit-code', '8') }
    if ($Coverage) { $a += '--coverage' }
    if ($List) { $a += '--list-tests' }
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $code = Invoke-External 'dotnet' $a -DryRun:$DryRun
    $sw.Stop()
    $counts = Read-TrxCounts $sub
    $result = 'PASS'
    if ($code -eq 8) { $result = '테스트 없음'; Write-Host "필터에 맞는 테스트가 없습니다: $($t.name) $($t.filter)" -ForegroundColor Yellow }
    if ($code -ne 0) { $failed++; if ($code -ne 8) { $result = "FAIL($code)" } }
    $rows += [pscustomobject]@{ 대상 = $t.name; 결과 = $result; 합계 = $counts.total; 통과 = $counts.passed; 실패 = $counts.failed; 건너뜀 = $counts.skipped; '시간(초)' = [math]::Round($sw.Elapsed.TotalSeconds, 1) }
}
if ($targets.Count -gt 1) { Write-Table $rows @('대상', '결과', '합계', '통과', '실패', '건너뜀', '시간(초)') }
$all = Read-TrxCounts $ResultsDir
Write-Host ('결과 폴더: ' + $ResultsDir)
Write-Host (Format-Counts $all)
if ($failed -gt 0) { exit 1 }
exit 0
