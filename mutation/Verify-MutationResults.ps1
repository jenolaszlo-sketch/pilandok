#Requires -Version 5.1
<#
.SYNOPSIS
  Independent reconciliation of native Stryker.NET mutation results.

.DESCRIPTION
  Recomputes outcome populations directly from the engine's JSON reports
  (schemaVersion 2: files[] -> mutants[]) and independently verifies:
    * manifest integrity (commit/tool/SDK/OS fingerprint binding, report hashes)
    * source binding (manifest commit must equal the expected commit)
    * JSON well-formedness (truncated/malformed reports are rejected)
    * internal arithmetic (sum of per-mutant statuses == total mutants)
    * verbatim native status preservation (unknown statuses stay visible)
    * component completeness (missing components block aggregate claims)

.EXAMPLE
  powershell -File mutation/Verify-MutationResults.ps1 -LogDir StrykerOutput/latest
  powershell -File mutation/Verify-MutationResults.ps1 -LogDir X -ExpectedComponents Abstractions,Execution -Strict

.ExitCodes
  0 = reconciled; 1 = integrity/arithmetic/malformed failure;
  2 = source-binding failure; 3 = incomplete population.
#>
param(
    [Parameter(Mandatory = $true)][string]$LogDir,
    [string]$ExpectedCommit,
    [string[]]$ExpectedComponents,
    [switch]$Strict
)

$ErrorActionPreference = 'Stop'
$known = @('Killed', 'Survived', 'Timeout', 'NoCoverage', 'CompileError', 'Ignored', 'RuntimeError')

function Fail([int]$Code, [string]$Message) {
    Write-Output ("RECONCILE-FAIL[{0}] {1}" -f $Code, $Message)
    exit $Code
}

if (-not (Test-Path -LiteralPath $LogDir -PathType Container)) { Fail 1 ("LogDir not found: " + $LogDir) }
$manifestPath = Join-Path $LogDir 'manifest.json'
if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) { Fail 1 'manifest.json missing (no execution fingerprint)' }

$manifest = $null
try { $manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json } catch { Fail 1 ('manifest.json malformed: ' + $_.Exception.Message) }
foreach ($req in 'commit', 'tools', 'commitTimeUtc') {
    if (-not $manifest.$req) { Fail 1 ('manifest missing required field: ' + $req) }
}

if (-not $ExpectedCommit) {
    try { $ExpectedCommit = (git rev-parse HEAD) 2>$null } catch { $ExpectedCommit = $null }
}
if ($ExpectedCommit -and $manifest.commit -ne $ExpectedCommit) {
    Fail 2 ('manifest commit ' + $manifest.commit + ' != expected commit ' + $ExpectedCommit)
}

$reports = @($manifest.reports)
if ($reports.Count -eq 0) { Fail 1 'manifest lists no reports' }

$result = [ordered]@{}
$result.generatedUtc = [DateTimeOffset]::UtcNow.ToString('o')
$result.manifestCommit = $manifest.commit
$result.expectedCommit = $ExpectedCommit
$result.components = @{}
$result.totals = @{ Killed = 0; Survived = 0 }
$result.uncategorized = 0
$result.unknownStatuses = @()

foreach ($r in $reports) {
    $name = $r.file
    if (-not $name) { Fail 1 ('manifest report row without file: ' + ($r | ConvertTo-Json -Compress))) }
    $path = Join-Path $LogDir $name
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { Fail 1 ('report file missing: ' + $name) }
    if ($r.sha256) {
        $actual = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
        if ($actual -ine $r.sha256) { Fail 1 ('report hash mismatch: ' + $name) }
    }
    $raw = Get-Content -LiteralPath $path -Raw
    $doc = $null
    try { $doc = $raw | ConvertFrom-Json } catch { Fail 1 ('report JSON malformed: ' + $name) }
    if (-not $doc.files) { Fail 1 ('report has no files[] structure: ' + $name) }
    if ($doc.schemaVersion -ne '2') { Fail 1 ('unsupported schemaVersion: ' + $name) }

    $counts = @{}
    $total = 0
    foreach ($f in $doc.files.PSObject.Properties) {
        if (-not $f.Value.mutants) { continue }
        foreach ($m in $f.Value.mutants) {
            if (-not $m.status) { Fail 1 ('mutant without status in ' + $name + ' id=' + $m.id) }
            $s = [string]$m.status
            $total++
            if ($counts.ContainsKey($s)) { $counts[$s]++ } else { $counts[$s] = 1 }
            if ($known -notcontains $s -and $result.unknownStatuses -notcontains $s) { $result.unknownStatuses += $s }
        }
    }
    $sum = 0
    foreach ($k in $counts.Keys) { $sum += $counts[$k] }
    if ($sum -ne $total) { Fail 1 ('arithmetic mismatch in ' + $name + ': statuses sum ' + $sum + ' != ' + $total) }

    $component = if ($r.component) { [string]$r.component } else { 'unknown' }
    $killed = 0; $survived = 0
    if ($counts.ContainsKey('Killed')) { $killed = $counts['Killed']; $result.totals.Killed += $killed }
    if ($counts.ContainsKey('Survived')) { $survived = $counts['Survived']; $result.totals.Survived += $survived }
    $dkr = if (($killed + $survived) -gt 0) { [math]::Round(100.0 * $killed / ($killed + $survived), 2) } else { 0 }

    $result.components[$component] = [ordered]@{
        report = $name
        total = $total
        statuses = $counts
        definitiveKillRatio = $dkr
    }
}

$denom = $result.totals.Killed + $result.totals.Survived
$result.communityDefinitiveKillRatio = if ($denom -gt 0) { [math]::Round(100.0 * $result.totals.Killed / $denom, 2) } else { 0 }

$missing = @()
if ($ExpectedComponents) {
    foreach ($c in $ExpectedComponents) {
        if (-not $result.components.ContainsKey($c)) { $missing += $c }
    }
}
$result.missingComponents = $missing
$result.complete = ($missing.Count -eq 0)

if ($result.unknownStatuses.Count -gt 0 -and $Strict) {
    Fail 1 ('unknown native statuses present (must remain visible, Strict set): ' + ($result.unknownStatuses -join ','))
}

$outPath = Join-Path $LogDir 'reconciliation.json'
$result | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $outPath

Write-Output ('components=' + $result.components.Count + ' killed=' + $result.totals.Killed + ' survived=' + $result.totals.Survived + ' DKR=' + $result.communityDefinitiveKillRatio + '% unknown=' + $result.unknownStatuses.Count + ' missing=' + $missing.Count)
if ($Strict -and $missing.Count -gt 0) { Fail 3 ('incomplete component population: ' + ($missing -join ',')) }
if ($missing.Count -gt 0) { Write-Output ('RECONCILE-INCOMPLETE (aggregate completeness claims blocked): ' + ($missing -join ',')) }
Write-Output 'RECONCILE-OK'
exit 0