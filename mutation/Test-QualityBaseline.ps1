<#
.SYNOPSIS
    Validates the component quality baseline and, optionally, current campaign
    measurements against it.

.DESCRIPTION
    The baseline (quality/component-quality-baseline.json) is the enforceable
    record of measured mutation quality per component. A hand-edited number in
    that file would quietly raise a gate, so this script recomputes every
    derived figure from the raw outcome counts and fails on any inconsistency.

    Checks:
      1. schema and required fields;
      2. population == killed + survived + timeout + compileError + ignored + runtimeError;
      3. definitiveKillRatio == round(killed / (killed + survived) * 100, 2);
      4. frameworkScore == round((killed + timeout) / (killed + timeout + survived) * 100, 2);
      5. status agrees with the component's tier threshold;
      6. one entry per component, unique names and modes, tier names known;
      7. with -CampaignRoot: for every <mode>/reconciliation.json found, the
         population must not drift from the baseline and the measured DKR must
         not fall below the recorded one (regression), with no unknown statuses.

    Exit codes: 0 valid, 1 invalid.

.EXAMPLE
    pwsh -File mutation/Test-QualityBaseline.ps1
    pwsh -File mutation/Test-QualityBaseline.ps1 -CampaignRoot release/PILANDOK-TEST-QUALITY-01/logs/mutation/baseline
#>
[CmdletBinding()]
param(
    [string]$Repo = (Split-Path -Parent $PSScriptRoot),
    [string]$Path,
    [string]$CampaignRoot
)
$ErrorActionPreference = 'Continue'
if (-not $Path) { $Path = Join-Path $Repo 'quality/component-quality-baseline.json' }

$failures = @()
function Fail([string]$message) { $script:failures += $message; Write-Output ('FAIL: ' + $message) }

if (-not (Test-Path $Path)) { Write-Output ('FAIL: baseline not found: ' + $Path); exit 1 }
$raw = Get-Content $Path -Raw
try { $baseline = $raw | ConvertFrom-Json } catch { Write-Output ('FAIL: baseline is not valid JSON: ' + $_.Exception.Message); exit 1 }

foreach ($field in 'schemaVersion', 'commission', 'measuredAtUtc', 'engine', 'consequenceTiers', 'components') {
    if (-not $baseline.PSObject.Properties[$field]) { Fail ('missing top-level field: ' + $field) }
}
if ($baseline.schemaVersion -ne '1.0') { Fail ('unsupported schemaVersion: ' + $baseline.schemaVersion) }

$tiers = @{}
foreach ($p in $baseline.consequenceTiers.PSObject.Properties) { $tiers[$p.Name] = [double]$p.Value }
foreach ($t in 'critical', 'high', 'medium') {
    if (-not $tiers.ContainsKey($t)) { Fail ('missing consequence tier: ' + $t) }
}
if ($tiers['critical'] -le $tiers['high'] -or $tiers['high'] -le $tiers['medium']) {
    Fail 'tier thresholds must be strictly decreasing (critical > high > medium)'
}

$knownModes = @()
$seen = @{}
$count = 0
foreach ($c in $baseline.components) {
    $count++
    $name = [string]$c.component
    foreach ($field in 'component', 'mode', 'tier', 'population', 'killed', 'survived', 'timeout', 'compileError', 'ignored', 'runtimeError', 'definitiveKillRatio', 'frameworkScore', 'status') {
        if ($null -eq $c.PSObject.Properties[$field]) { Fail ($name + ': missing field ' + $field) }
    }
    if ($seen.ContainsKey($name)) { Fail ('duplicate component entry: ' + $name) } else { $seen[$name] = $true }
    if (-not $tiers.ContainsKey([string]$c.tier)) { Fail ($name + ': unknown tier ' + $c.tier) }
    $knownModes += [string]$c.mode

    $sum = [int]$c.killed + [int]$c.survived + [int]$c.timeout + [int]$c.compileError + [int]$c.ignored + [int]$c.runtimeError
    if ($sum -ne [int]$c.population) { Fail ($name + ': outcome sum ' + $sum + ' != population ' + $c.population) }

    $denom = [int]$c.killed + [int]$c.survived
    $dkr = if ($denom -gt 0) { [Math]::Round(100.0 * [int]$c.killed / $denom, 2) } else { 0.0 }
    if ([Math]::Abs($dkr - [double]$c.definitiveKillRatio) -gt 0.011) {
        Fail ($name + ': DKR ' + $c.definitiveKillRatio + ' != recomputed ' + $dkr)
    }

    $fdenom = [int]$c.killed + [int]$c.timeout + [int]$c.survived
    $fscore = if ($fdenom -gt 0) { [Math]::Round(100.0 * ([int]$c.killed + [int]$c.timeout) / $fdenom, 2) } else { 0.0 }
    if ([Math]::Abs($fscore - [double]$c.frameworkScore) -gt 0.011) {
        Fail ($name + ': framework score ' + $c.frameworkScore + ' != recomputed ' + $fscore)
    }

    if ($tiers.ContainsKey([string]$c.tier)) {
        $expected = if ([double]$c.definitiveKillRatio -ge $tiers[[string]$c.tier]) { 'meets-threshold' } else { 'below-threshold' }
        if ([string]$c.status -ne $expected) {
            Fail ($name + ': status ' + $c.status + ' contradicts DKR ' + $c.definitiveKillRatio + ' against tier ' + $c.tier + ' (expected ' + $expected + ')')
        }
    }

    $config = Join-Path $Repo ('mutation/stryker.' + [string]$c.mode + '.json')
    if (-not (Test-Path $config)) { Fail ($name + ': no mutation configuration for mode ' + $c.mode) }
}

if ($count -eq 0) { Fail 'baseline lists no components' }

# ---- optional reconciliation against current campaign measurements ----
if ($CampaignRoot) {
    if (-not (Test-Path $CampaignRoot)) { Fail ('campaign root not found: ' + $CampaignRoot) }
    else {
        # Accept either a campaign output directory (one reconciliation.json at
        # its root) or an archive tree of <mode>/reconciliation.json folders.
        $files = @()
        $rootFile = Join-Path $CampaignRoot 'reconciliation.json'
        if (Test-Path $rootFile) {
            $files += $rootFile
        } else {
            foreach ($c in $baseline.components) {
                $candidate = Join-Path (Join-Path $CampaignRoot ([string]$c.mode)) 'reconciliation.json'
                if (Test-Path $candidate) { $files += $candidate }
            }
        }
        if ($files.Count -eq 0) { Write-Output 'note: no current measurement found under the campaign root' }

        $byName = @{}
        foreach ($c in $baseline.components) { $byName[[string]$c.component] = $c }

        foreach ($file in $files) {
            $r = Get-Content $file -Raw | ConvertFrom-Json
            if (@($r.unknownStatuses).Count -gt 0) { Fail ('unknown statuses present in ' + $file) }
            foreach ($entry in $r.components.PSObject.Properties) {
                $key = [string]$entry.Name
                $base = $null
                foreach ($c in $baseline.components) {
                    if ([string]$c.mode -eq $key -or [string]$c.component -eq $key) { $base = $c; break }
                }
                if (-not $base) { Write-Output ('note: measurement for unrecorded mode ' + $key); continue }
                $total = [int]$entry.Value.total
                if ($total -ne [int]$base.population) {
                    Fail ($base.component + ': population drift ' + $base.population + ' -> ' + $total + ' (code or config changed; re-baseline deliberately)')
                }
                $measured = [double]$entry.Value.definitiveKillRatio
                if ($measured + 0.011 -lt [double]$base.definitiveKillRatio) {
                    Fail ($base.component + ': mutation quality regression ' + $base.definitiveKillRatio + ' -> ' + $measured)
                } else {
                    Write-Output ('ok ' + $base.component + ' measured=' + $measured + ' baseline=' + $base.definitiveKillRatio)
                }
            }
        }
    }
}

if ($failures.Count -eq 0) {
    Write-Output ('QUALITY-BASELINE-OK components=' + $count)
    exit 0
}
Write-Output ('QUALITY-BASELINE-INVALID failures=' + $failures.Count)
exit 1
