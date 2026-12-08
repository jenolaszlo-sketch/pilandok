<#
.SYNOPSIS
  PILANDOK-SECURITY-01 negative control: runs the identical substitution
  harness against the rejected pre-remediation baseline (git archive of the
  given commit) and against the working tree, then diffs the JSONL outputs.

.PARAMETER BaselineCommit
  Commit whose sources are used as the rejected baseline (default eb04cd9).

.PARAMETER WorkDir
  Disposable directory for the archived baseline tree and logs.
#>
[CmdletBinding()]
param(
    [string]$BaselineCommit = 'eb04cd9',
    [string]$WorkDir = "$env:TEMP\pilandok-nc-run"
)

$ErrorActionPreference = 'Stop'
$repo = (Get-Item $PSScriptRoot).Parent.Parent.FullName
$harness = Join-Path $PSScriptRoot 'Pilandok.Security.NegativeControl'
$baseline = Join-Path $WorkDir 'baseline'
$logs = Join-Path $WorkDir 'logs'
New-Item -ItemType Directory -Force -Path $logs | Out-Null

Write-Output "repo      : $repo"
Write-Output "baseline  : $BaselineCommit"
Write-Output "workdir   : $WorkDir"

# Materialize the baseline sources without touching the working tree.
if (Test-Path $baseline) { Remove-Item -Recurse -Force $baseline }
New-Item -ItemType Directory -Force -Path $baseline | Out-Null
$archive = Join-Path $WorkDir 'baseline.tar'
& git -C $repo archive --format=tar -o $archive $BaselineCommit
if ($LASTEXITCODE -ne 0) { throw "git archive of $BaselineCommit failed" }
& tar -xf $archive -C $baseline
if ($LASTEXITCODE -ne 0) { throw "tar extraction of $archive failed" }

# Drop the same harness into the baseline tree so the relative project
# reference resolves against the baseline src/.
$baselineHarness = Join-Path $baseline 'experiments\security-01\Pilandok.Security.NegativeControl'
New-Item -ItemType Directory -Force -Path $baselineHarness | Out-Null
Copy-Item -Path (Join-Path $harness '*.cs') -Destination $baselineHarness
Copy-Item -Path (Join-Path $harness '*.csproj') -Destination $baselineHarness

Write-Output '--- building baseline harness ---'
& dotnet run --project $baselineHarness -c Release 2>&1 |
    Tee-Object -FilePath (Join-Path $logs 'baseline.jsonl') | Out-Host

Write-Output '--- building candidate harness ---'
& dotnet run --project $harness -c Release 2>&1 |
    Tee-Object -FilePath (Join-Path $logs 'candidate.jsonl') | Out-Host

Write-Output '--- comparison ---'
$base = Get-Content (Join-Path $logs 'baseline.jsonl') |
    Where-Object { $_ -match '^\{' } |
    ConvertFrom-Json
$cand = Get-Content (Join-Path $logs 'candidate.jsonl') |
    Where-Object { $_ -match '^\{' } |
    ConvertFrom-Json

$rows = foreach ($b in $base) {
    $c = $cand | Where-Object { $_.id -eq $b.id }
    [pscustomobject]@{
        id       = $b.id
        class    = $b.class
        expected = $b.expected
        baseline = "$($b.actual) (spawns=$($b.spawns))"
        candidate= "$($c.actual) (spawns=$($c.spawns))"
        baselineMatch  = $b.match
        candidateMatch = $c.match
    }
}
$rows | Format-Table -AutoSize | Out-String | Write-Output
$rows | ConvertTo-Json | Set-Content -Encoding UTF8 (Join-Path $logs 'comparison.json')
Write-Output "logs: $logs"
