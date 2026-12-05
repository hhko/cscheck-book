<#
.SYNOPSIS
  OrderFlow 뮤턴트 스윕(C34): upstream finding-test-gaps 스킬의 candidates.cs, mutants.cs로 도메인 테스트(C31)의 강도를 잽니다.
.DESCRIPTION
  capstone은 SUT(OrderFlow.Domain)와 테스트(OrderFlow.Tests)가 다른 프로젝트라 mutants.cs가 그대로 동작합니다.
  스크립트는 reference/ 밖 작업 폴더로 복사해 저장소의 빌드 설정(C# 15 고정 검사)을 물려받지 않게 하고, 저장소는 --root로 넘깁니다.
  커버리지 → 후보(Pricing.cs, Selection.cs) → mutation/mutants.json의 뮤턴트를 C31 테스트만, 회고 테스트까지 두 묶음으로 실행 → mutation/results.<묶음>.json에 기록합니다.
  NuGet 접근이 필요하고 몇 분 걸립니다. 게이트는 실행하지 않고, 기록을 Regression/MutationReportTests가 확인합니다.
.EXAMPLE
  .\capstone\OrderFlow\mutation\sweep.ps1
.EXAMPLE
  .\capstone\OrderFlow\mutation\sweep.ps1 -Suite domain -Parallel 2
.EXAMPLE
  .\capstone\OrderFlow\mutation\sweep.ps1 -DryRun
.NOTES
  묶음마다 mutation/results.<묶음>.json에 기록합니다. -Parallel(기본 2)은 동시에 돌리는 뮤턴트 수이며, 메모리가 부족하면 낮춥니다.
#>
[CmdletBinding()]
param(
    [string]$Work = (Join-Path ([IO.Path]::GetTempPath()) 'cscheck-book-orderflow-mutants'),
    [ValidateSet('domain', 'closed', 'all')][string]$Suite = 'all',
    [ValidateRange(1, 16)][int]$Parallel = 2,
    [switch]$DryRun
)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$repo = Split-Path (Split-Path (Split-Path $here -Parent) -Parent) -Parent
$skill = Join-Path $repo 'reference\CsCheck-master\plugins\cscheck\skills\finding-test-gaps\scripts'
$utf8 = New-Object System.Text.UTF8Encoding $false

function Write-Text([string]$Path, [string]$Text) {
    [IO.File]::WriteAllText($Path, $Text.Replace("`r`n", "`n"), $utf8)
}

function Invoke-Step([string]$Log, [string[]]$Arguments) {
    Write-Host ('> dotnet ' + ($Arguments -join ' '))
    if ($DryRun) { return }
    # Windows PowerShell 5.1은 Stop일 때 외부 명령의 stderr 한 줄도 오류로 끝내므로, 실행하는 동안만 Continue로 둡니다.
    $ErrorActionPreference = 'Continue'
    & dotnet @Arguments *> $Log
    $ErrorActionPreference = 'Stop'
    if ($LASTEXITCODE -ne 0) { Get-Content $Log -Tail 20 | Write-Host; throw "dotnet 실패: $Log" }
}

Write-Host "작업 폴더: $Work"
if (-not $DryRun) {
    if (Test-Path $Work) { Remove-Item -Recurse -Force $Work }
    Get-ChildItem $here -Filter 'results.json' | Remove-Item
    New-Item -ItemType Directory -Force (Join-Path $Work 'scripts') | Out-Null
    Copy-Item (Join-Path $skill '*.cs') (Join-Path $Work 'scripts')
    Copy-Item (Join-Path $here 'mutants.json') $Work
}

$tests = Join-Path $repo 'capstone\OrderFlow\tests\OrderFlow.Tests'
$cov = Join-Path $Work 'cov'
$filter = '/*/OrderFlow.Tests.Domain/*/*'
Push-Location $Work
try {
    Invoke-Step 'coverage.log' @('run', '-c', 'Release', '--project', $tests, '--', '--treenode-filter', $filter, '--coverage', '--coverage-output-format', 'cobertura', '--results-directory', $cov)
    Invoke-Step 'candidates.log' @('run', '--file', 'scripts\candidates.cs', '--', 'capstone\OrderFlow\src\OrderFlow.Domain\Pricing.cs', 'capstone\OrderFlow\src\OrderFlow.Domain\Selection.cs', '--root', $repo, '--coverage', $cov, '--out', 'pricing.candidates.json')
    # 두 묶음: C31 도메인 테스트만, 그리고 회고에서 더한 PricingGapTests까지(같은 Domain 네임스페이스).
    $suites = [ordered]@{ domain = '/*/*/*/*[Chapter=C31]'; closed = '/*/OrderFlow.Tests.Domain/*/*' }
    # 뮤턴트는 candidates.cs가 추천해 나열한 후보 전부입니다(로그의 '  <id>  <줄>  <설명>' 줄). 코드가 바뀌어 ID가 달라져도 따라갑니다.
    $listed = @()
    if (-not $DryRun) {
        $listed = @(Get-Content 'candidates.log' | Where-Object { $_ -match '^\s{2}(\w+\.[a-z]+\d+)\s+\d+\s' } | ForEach-Object { $null = $_ -match '^\s{2}(\w+\.[a-z]+\d+)\s'; '{ "id": "' + $Matches[1] + '" }' })
        Write-Host "추천 후보 $($listed.Count)개"
    }
    $spec = [IO.File]::ReadAllText((Join-Path $here 'mutants.json')).Replace('"{{listed}}"', '[' + ($listed -join ', ') + ']')
    foreach ($name in @($suites.Keys)) {
        if ($Suite -ne 'all' -and $Suite -ne $name) { continue }
        if (-not $DryRun) { Write-Text (Join-Path $Work "$name.json") $spec.Replace('{{filter}}', $suites[$name]) }
        Invoke-Step "$name.log" @('run', '--file', 'scripts\mutants.cs', '--', "$name.json", '--root', $repo, '--parallel', "$Parallel")
        if ($DryRun) { continue }
        $rows = @(Get-Content "$name.log" | Where-Object { $_ -match '^(KILLED|SURVIVED|CRASHED|TIMEOUT|NO_COMPILE)\s+(\S+):' } | ForEach-Object {
            $null = $_ -match '^(KILLED|SURVIVED|CRASHED|TIMEOUT|NO_COMPILE)\s+(\S+):(.*)$'
            [pscustomobject]@{ Id = $Matches[2]; Status = $Matches[1]; Outside = $Matches[3].Contains('outside the filter') }
        })
        $compiled = @($rows | Where-Object { $_.Status -ne 'NO_COMPILE' })
        [string[]]$survivors = @($compiled | Where-Object { $_.Status -eq 'SURVIVED' -or $_.Outside } | ForEach-Object { $_.Id })
        [Array]::Sort($survivors, [StringComparer]::Ordinal)
        $quoted = @($survivors | ForEach-Object { '    "' + $_ + '"' })
        # ConvertTo-Json은 PowerShell 버전마다 들여쓰기가 달라 직접 씁니다. 같은 결과면 같은 파일입니다.
        $json = '{' + "`n" +
            '  "filter": "' + $suites[$name] + '",' + "`n" +
            '  "mutants": ' + $compiled.Count + ',' + "`n" +
            '  "noCompile": ' + ($rows.Count - $compiled.Count) + ',' + "`n" +
            '  "detected": ' + ($compiled.Count - $survivors.Count) + ',' + "`n" +
            '  "survivors": [' + $(if ($quoted.Count -gt 0) { "`n" + ($quoted -join ",`n") + "`n  " } else { '' }) + ']' + "`n" +
            '}' + "`n"
        Write-Text (Join-Path $here "results.$name.json") $json
        Write-Host ("{0}: 뮤턴트 {1}개, 살아남음 {2}개. 기록: results.{0}.json" -f $name, $compiled.Count, $survivors.Count)
    }
}
finally {
    Pop-Location
}
