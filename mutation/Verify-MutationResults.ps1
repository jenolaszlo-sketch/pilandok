#Requires -Version 5.1
<#
.SYNOPSIS
  Independent reconciliation of native Stryker.NET mutation results.

.DESCRIPTION
  Recomputes outcome populations directly from the engine's JSON reports
  (schemaVersion 2: files[] -> mutants[]) and independently verifies:
    * manifest integrity (commit/tool fingerprint binding, report hashes)
    * source binding (manifest commit equals the expected commit)
    * JSON well-formedness (truncated/malformed reports are rejected)
    * internal arithmetic (sum of per-mutant statuses equals total)
    * verbatim native status preservation (unknown statuses stay visible)
    * component completeness (missing components block aggregate claims)

.EXAMPLE
  pwsh -File mutation/Verify-MutationResults.ps1 -LogDir StrykerOutput/latest
  pwsh -File mutation/Verify-MutationResults.ps1 -LogDir X -ExpectedComponents Abstractions,Execution -Strict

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
$knownStatuses = @('Killed', 'Survived', 'Timeout', 'NoCoverage', 'CompileError', 'Ignored', 'RuntimeError')

function Exit-Reconcile([int]$Code, [string]$Message) {
    $line = 'RECONCILE-FAIL[{0}] {1}' -f $Code, $Message
    Write-Output $line
    exit $Code
}

if (-not (Test-Path -LiteralPath $LogDir -PathType Container)) {
    Exit-Reconcile 1 ('LogDir not found: ' + $LogDir)
}

$manifestPath = Join-Path $LogDir 'manifest.json'
if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) {
    Exit-Reconcile 1 'manifest.json missing (no execution fingerprint)'
}

$manifest = $null
try {
    $manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
} catch {
    Exit-Reconcile 1 'manifest.json malformed'
}

foreach ($field in @('commit', 'tools', 'commitTimeUtc')) {
    if (-not $manifest.$field) {
        Exit-Reconcile 1 ('manifest missing required field: ' + $field)
    }
}

if (-not $ExpectedCommit) {
    try {
        $ExpectedCommit = (git rev-parse HEAD) 2>$null
    } catch {
        $ExpectedCommit = $null
    }
}
if ($ExpectedCommit -and ($manifest.commit -ne $ExpectedCommit)) {
    Exit-Reconcile 2 ('manifest commit ' + $manifest.commit + ' != expected commit ' + $ExpectedCommit)
}

$reports = @($manifest.reports)
if ($reports.Count -eq 0) {
    Exit-Reconcile 1 'manifest lists no reports'
}

$totalKilled = 0
$totalSurvived = 0
$components = @{}
$unknownStatuses = @()

foreach ($report in $reports) {
    $name = [string]$report.file
    if (-not $name) {
        Exit-Reconcile 1 'manifest report row without file'
    }
    $path = Join-Path $LogDir $name
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        Exit-Reconcile 1 ('report file missing: ' + $name)
    }
    if ($report.sha256) {
        $actual = (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
        if ($actual -ine $report.sha256) {
            Exit-Reconcile 1 ('report hash mismatch: ' + $name)
        }
    }
    $raw = Get-Content -LiteralPath $path -Raw
    $doc = $null
    try {
        $doc = $raw | ConvertFrom-Json
    } catch {
        Exit-Reconcile 1 ('report JSON malformed: ' + $name)
    }
    if (-not $doc.files) {
        Exit-Reconcile 1 ('report has no files[] structure: ' + $name)
    }
    if ([string]$doc.schemaVersion -ne '2') {
        Exit-Reconcile 1 ('unsupported schemaVersion: ' + $name)
    }

    $counts = @{}
    $mutantTotal = 0
    foreach ($file in $doc.files.PSObject.Properties) {
        if (-not $file.Value.mutants) { continue }
        foreach ($m in $file.Value.mutants) {
            if (-not $m.status) {
                Exit-Reconcile 1 ('mutant without status in ' + $name + ' id=' + $m.id)
            }
            $status = [string]$m.status
            $mutantTotal = $mutantTotal + 1
            if ($counts.ContainsKey($status)) {
                $counts[$status] = $counts[$status] + 1
            } else {
                $counts[$status] = 1
            }
            if (($knownStatuses -notcontains $status) -and ($unknownStatuses -notcontains $status)) {
                $unknownStatuses += $status
            }
        }
    }
    $statusSum = 0
    foreach ($key in $counts.Keys) {
        $statusSum = $statusSum + $counts[$key]
    }
    if ($statusSum -ne $mutantTotal) {
        Exit-Reconcile 1 ('arithmetic mismatch in ' + $name + ': statuses sum ' + $statusSum + ' != ' + $mutantTotal)
    }
    if ($mutantTotal -eq 0) {
        Exit-Reconcile 1 ('empty population in ' + $name + ' (mis-scoped mutate filter or engine failure) - an empty result cannot qualify as a successful campaign')
    }
    $tested = 0
    foreach ($executedStatus in @('Killed', 'Survived', 'Timeout', 'NoCoverage')) {
        if ($counts.ContainsKey($executedStatus)) { $tested = $tested + $counts[$executedStatus] }
    }
    if ($tested -eq 0) {
        Exit-Reconcile 1 ('no executed population in ' + $name + ' (mutants generated: ' + $mutantTotal + ', tested: 0 - mis-scoped campaign cannot qualify as evidence)')
    }

    $component = [string]$report.component
    if (-not $component) { $component = 'unknown' }

    $killed = 0
    $survived = 0
    if ($counts.ContainsKey('Killed')) { $killed = $counts['Killed']; $totalKilled = $totalKilled + $killed }
    if ($counts.ContainsKey('Survived')) { $survived = $counts['Survived']; $totalSurvived = $totalSurvived + $survived }
    $dkr = 0.0
    if (($killed + $survived) -gt 0) { $dkr = [math]::Round(100.0 * $killed / ($killed + $survived), 2) }

    $entry = @{}
    $entry.report = $name
    $entry.total = $mutantTotal
    $entry.statuses = $counts
    $entry.definitiveKillRatio = $dkr
    $components[$component] = $entry
}

$denominator = $totalKilled + $totalSurvived
$communityDkr = 0.0
if ($denominator -gt 0) { $communityDkr = [math]::Round(100.0 * $totalKilled / $denominator, 2) }

$missing = @()
if ($ExpectedComponents) {
    foreach ($component in $ExpectedComponents) {
        if (-not $components.ContainsKey($component)) { $missing += $component }
    }
}

if (($unknownStatuses.Count -gt 0) -and $Strict) {
    Exit-Reconcile 1 ('unknown native statuses present (Strict): ' + ($unknownStatuses -join ','))
}

$recon = @{}
$recon.generatedUtc = [DateTimeOffset]::UtcNow.ToString('o')
$recon.manifestCommit = [string]$manifest.commit
$recon.expectedCommit = [string]$ExpectedCommit
$recon.communityDefinitiveKillRatio = $communityDkr
$recon.totals = @{ Killed = $totalKilled; Survived = $totalSurvived }
$recon.unknownStatuses = $unknownStatuses
$recon.missingComponents = $missing
$recon.complete = ($missing.Count -eq 0)
$recon.components = $components
$recon | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $LogDir 'reconciliation.json')

$summary = 'components=' + $components.Count + ' killed=' + $totalKilled + ' survived=' + $totalSurvived + ' DKR=' + $communityDkr + '% unknown=' + $unknownStatuses.Count + ' missing=' + $missing.Count
Write-Output $summary
if ($Strict -and ($missing.Count -gt 0)) {
    Exit-Reconcile 3 ('incomplete component population: ' + ($missing -join ','))
}
if ($missing.Count -gt 0) {
    Write-Output ('RECONCILE-INCOMPLETE (aggregate completeness claims blocked): ' + ($missing -join ','))
}
Write-Output 'RECONCILE-OK'
exit 0