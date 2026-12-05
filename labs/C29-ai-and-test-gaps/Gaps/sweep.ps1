<#
.SYNOPSIS
  C29 테스트 갭 스윕: upstream finding-test-gaps 스킬의 uncovered.cs, candidates.cs, mutants.cs를 실제로 실행합니다.
.DESCRIPTION
  mutants.cs는 테스트가 참조하는 라이브러리만 바꿉니다. lab은 SUT와 테스트가 한 어셈블리이고, lab 프로젝트 참조는
  scaffold --verify가 금지하므로(CLAUDE.md 6.2), 저장소 밖 작업 폴더에 SUT 라이브러리(GapLib)와 테스트 프로젝트(GapLib.Tests)를
  만들어 Sut/GapTarget.cs와 Examples/GapSuites.cs를 복사합니다. 스크립트도 reference/ 밖으로 복사해 저장소의 빌드 설정을 피합니다.
  기존 예제 묶음(ExampleSuite)과 갭을 메우는 속성 묶음(PropertySuite)을 각각 필터로 스윕하고, 결과를 Gaps/results.json에 기록합니다.
  NuGet 접근이 필요하고 2~3분 걸립니다. 게이트는 이 스크립트를 실행하지 않고, 기록을 Examples/RecordedSweepExamples.cs가 확인합니다.
.EXAMPLE
  .\labs\C29-ai-and-test-gaps\Gaps\sweep.ps1
.EXAMPLE
  .\labs\C29-ai-and-test-gaps\Gaps\sweep.ps1 -DryRun
#>
[CmdletBinding()]
param(
    [string]$Work = (Join-Path ([IO.Path]::GetTempPath()) 'cscheck-book-C29-gaps'),
    [switch]$DryRun
)
$ErrorActionPreference = 'Stop'
$gaps = $PSScriptRoot
$lab = Split-Path $gaps -Parent
$repo = Split-Path (Split-Path $lab -Parent) -Parent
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
    New-Item -ItemType Directory -Force (Join-Path $Work 'GapLib'), (Join-Path $Work 'GapLib.Tests'), (Join-Path $Work 'scripts') | Out-Null
    Copy-Item (Join-Path $repo 'global.json') $Work
    Copy-Item (Join-Path $skill '*.cs') (Join-Path $Work 'scripts')
    Copy-Item (Join-Path $lab 'Sut\GapTarget.cs') (Join-Path $Work 'GapLib')
    Copy-Item (Join-Path $lab 'Examples\GapSuites.cs') (Join-Path $Work 'GapLib.Tests')
    Write-Text (Join-Path $Work 'GapLib\GapLib.csproj') @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
'@
    Write-Text (Join-Path $Work 'GapLib.Tests\GapLib.Tests.csproj') @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <OutputType>Exe</OutputType>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="TUnit" Version="1.90.3" />
    <PackageReference Include="CsCheck" Version="5.0.2" />
    <ProjectReference Include="..\GapLib\GapLib.csproj" />
  </ItemGroup>
</Project>
'@
    Write-Text (Join-Path $Work 'GapLib.Tests\SuiteTests.cs') @'
using CsCheckBook.C29.Examples;
using CsCheckBook.C29.Sut;

namespace GapLib.Tests;

public class ExampleSuite
{
    [Test]
    public void Examples() => GapSuites.Examples(new GapTarget());
}

public class PropertySuite
{
    [Test]
    public void Properties() => GapSuites.Properties(new GapTarget());
}
'@
}

Push-Location $Work
try {
    # 1. 커버리지: 어떤 테스트도 실행하지 않는 줄
    Invoke-Step 'coverage.log' @('run', '-c', 'Release', '--project', 'GapLib.Tests', '--', '--coverage', '--coverage-output-format', 'cobertura', '--results-directory', 'cov')
    Invoke-Step 'uncovered.log' @('run', '--file', 'scripts\uncovered.cs', '--', 'cov', 'GapTarget.cs')
    # 2. 후보: Stryker.NET식 뮤턴트 목록(id가 실행마다 같음)
    Invoke-Step 'candidates.log' @('run', '--file', 'scripts\candidates.cs', '--', 'GapLib\GapTarget.cs', '--members', 'GapTarget.IsWeekend,GapTarget.AddBusinessDays,GapTarget.CountBusinessDays', '--coverage', 'cov', '--out', 'gap.candidates.json')
    # 3. 스윕: 후보와 손으로 쓴 뮤턴트를 묶음마다 실행
    $suites = [ordered]@{ examples = '/*/*/ExampleSuite/*'; properties = '/*/*/PropertySuite/*' }
    $spec = [IO.File]::ReadAllText((Join-Path $gaps 'mutants.json'))
    $result = [ordered]@{}
    foreach ($name in $suites.Keys) {
        if (-not $DryRun) { Write-Text (Join-Path $Work "$name.json") $spec.Replace('{{filter}}', $suites[$name]) }
        Invoke-Step "$name.log" @('run', '--file', 'scripts\mutants.cs', '--', "$name.json")
        if ($DryRun) { continue }
        $rows = @(Get-Content "$name.log" | Where-Object { $_ -match '^(KILLED|SURVIVED|CRASHED|TIMEOUT)\s+(\S+):' } | ForEach-Object {
            $null = $_ -match '^(KILLED|SURVIVED|CRASHED|TIMEOUT)\s+(\S+):(.*)$'
            [pscustomobject]@{ Id = $Matches[2]; Status = $Matches[1]; Outside = $Matches[3].Contains('outside the filter') }
        })
        [string[]]$survivors = @($rows | Where-Object { $_.Status -eq 'SURVIVED' -or $_.Outside } | ForEach-Object { $_.Id })
        [Array]::Sort($survivors, [StringComparer]::Ordinal)
        $quoted = @($survivors | ForEach-Object { '      "' + $_ + '"' })
        $result[$name] = '  "' + $name + '": {' + "`n" +
            '    "filter": "' + $suites[$name] + '",' + "`n" +
            '    "mutants": ' + $rows.Count + ',' + "`n" +
            '    "detected": ' + ($rows.Count - $survivors.Count) + ',' + "`n" +
            '    "survivors": [' + $(if ($quoted.Count -gt 0) { "`n" + ($quoted -join ",`n") + "`n    " } else { '' }) + ']' + "`n" +
            '  }'
        Write-Host ("{0}: 뮤턴트 {1}개, 살아남음 {2}개" -f $name, $rows.Count, $survivors.Count)
    }
    if (-not $DryRun) {
        # ConvertTo-Json은 PowerShell 버전마다 들여쓰기가 달라 직접 씁니다. 같은 결과면 같은 파일입니다.
        $json = "{`n" + (@($result.Values) -join ",`n") + "`n}`n"
        Write-Text (Join-Path $gaps 'results.json') $json
        Write-Host "기록: $(Join-Path $gaps 'results.json')"
    }
}
finally {
    Pop-Location
}
