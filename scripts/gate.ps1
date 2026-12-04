<#
.SYNOPSIS
  검증 게이트를 실행하고 book/gate-log.jsonl에 기록합니다. 통과하면 장 상태를 승격합니다.
.DESCRIPTION
  검사 목록은 ssot/gates.yaml에서 생성한 scripts/gates.json에서 읽습니다. 모든 단계를 실행한 뒤
  tool gate record가 판정, 기록, 승격(또는 회귀 강등)을 합니다. 하나라도 실패하면 exit 1입니다.
.EXAMPLE
  .\scripts\gate.ps1 -Turn
.EXAMPLE
  .\scripts\gate.ps1 -Chapter C14 -Promote verified
.EXAMPLE
  .\scripts\gate.ps1 -Part P4
.EXAMPLE
  .\scripts\gate.ps1 -Stage 1
#>
[CmdletBinding()]
param(
    [switch]$Turn,
    [string]$Chapter,
    [ValidateSet('verified', 'written')][string]$Promote,
    [string]$Part,
    [ValidateSet('1', '2', '3', '4')][string]$Stage,
    [switch]$DryRun
)
. (Join-Path $PSScriptRoot '_common.ps1')

if ($Turn) { $level = 'turn'; $key = 'turn'; $target = '' }
elseif ($Chapter) { $level = 'chapter'; $key = 'chapter'; $target = (Get-Chapter $Chapter).id }
elseif ($Part) { $level = 'part'; $key = 'part'; $target = $Part.ToUpperInvariant(); Get-PartChapters $target | Out-Null }
elseif ($Stage) { $level = 'stage'; $key = "stage-$Stage"; $target = $Stage }
else { throw '-Turn, -Chapter, -Part, -Stage 중 하나가 필요합니다' }
if ($Promote -and $level -ne 'chapter') { throw '-Promote는 -Chapter와 함께 씁니다' }

Initialize-Tool -DryRun:$DryRun
$gates = Read-JsonFile 'scripts/gates.json'
$def = $gates.levels.PSObject.Properties[$key]
if ($null -eq $def) { throw "gates.json에 수준이 없습니다: $key" }
$results = New-ResultsDir ("gate-$key-$target")

$steps = @()
foreach ($s in $def.Value.steps) {
    if ($s.PSObject.Properties['when'] -and $s.when) {
        $cond = $s.when -split '='
        if ($cond[0] -eq 'promote' -and $Promote -ne $cond[1]) { continue }
    }
    $forEach = $s.PSObject.Properties['forEach'] -and $s.forEach -eq 'each-chapter'
    if ($forEach) {
        foreach ($c in Get-PartChapters $target) {
            $steps += [pscustomobject]@{ id = "$($s.id):$($c.id)"; run = $s.run; args = @($s.args); chapter = $c.id; results = (Join-Path $results $c.id) }
        }
    }
    else { $steps += [pscustomobject]@{ id = $s.id; run = $s.run; args = @($s.args); chapter = ''; results = $results } }
}

$records = @()
foreach ($st in $steps) {
    $argv = @($st.args | ForEach-Object { $_.Replace('{target}', $target).Replace('{chapter}', $st.chapter).Replace('{results}', $st.results).Replace('{promote}', [string]$Promote) })
    Write-Host ''
    Write-Host ("── [$($st.id)] " + ($argv -join ' ')) -ForegroundColor Magenta
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $lines = @()
    $eap = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    if ($st.run -eq 'tool') {
        $toolArgs = @((Get-ToolDll)) + $argv
        Write-Host ('> ' + (Format-Command 'dotnet' $toolArgs)) -ForegroundColor Cyan
        if (-not $DryRun) { & dotnet @toolArgs 2>&1 | ForEach-Object { $t = [string]$_; Write-Host $t; $lines += $t } }
        $code = 0
        if (-not $DryRun) { $code = $LASTEXITCODE }
    }
    else {
        $script = Join-Path $PSScriptRoot $argv[0]
        # 문자열 배열을 그대로 splat하면 '-Tools'가 위치 인자로 바인딩되므로 이름 있는 해시 테이블로 바꿉니다.
        $named = @{}
        $j = 1
        while ($j -lt $argv.Count) {
            if ($argv[$j] -notmatch '^-[A-Za-z]') { throw "gates.json 스크립트 인자 형식 오류: $($argv[$j])" }
            $key = $argv[$j].Substring(1)
            if ($j + 1 -lt $argv.Count -and $argv[$j + 1] -notmatch '^-[A-Za-z]') { $named[$key] = $argv[$j + 1]; $j += 2 }
            else { $named[$key] = $true; $j += 1 }
        }
        if ($DryRun) { $named['DryRun'] = $true }
        Write-Host ('> ' + (Format-Command ('.\scripts\' + $argv[0]) @($named.Keys | ForEach-Object { '-' + $_; if (-not ($named[$_] -is [bool])) { [string]$named[$_] } })))
        $global:LASTEXITCODE = 0
        & $script @named *>&1 | ForEach-Object { $t = [string]$_; Write-Host $t; $lines += $t }
        $code = $LASTEXITCODE
    }
    $ErrorActionPreference = $eap
    $sw.Stop()
    $result = 'PASS'
    if ($code -ne 0) { $result = 'FAIL' }
    $detailLines = @($lines | Select-Object -Last 25)
    $summary = @($lines | Where-Object { $_ -match '^total: \d+ succeeded:' } | Select-Object -Last 1)
    if ($summary.Count -gt 0) { $detailLines += $summary[0] }
    $records += [pscustomobject]@{ id = $st.id; result = $result; ms = [long]$sw.ElapsedMilliseconds; detail = ($detailLines -join "`n") }
}

$rows = @($records | ForEach-Object { [pscustomobject]@{ 단계 = $_.id; 결과 = $_.result; '시간(초)' = [math]::Round($_.ms / 1000.0, 1) } })
Write-Host ''
Write-Table $rows @('단계', '결과', '시간(초)')
if ($DryRun) { Write-Host '(DryRun: 기록하지 않습니다)'; exit 0 }

$jsonPath = Join-Path $results 'steps.json'
$json = ConvertTo-Json -InputObject @($records) -Depth 4
[System.IO.File]::WriteAllText($jsonPath, $json, (New-Object System.Text.UTF8Encoding($false)))
$recordArgs = @('gate', 'record', '--level', $level, '--target', $target, '--results', $jsonPath)
if ($Promote) { $recordArgs += @('--promote', $Promote) }
$code = Invoke-Tool $recordArgs
exit $code
