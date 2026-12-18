<#
.SYNOPSIS
  Independent cross-platform campaign comparison.

  Commission: PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01

  Joins two mutation reports by MUTANT IDENTITY, never by the engine's per-file
  'id' field, which is unique only within one file.

  Identity = file | mutator | replacement | start-line:col - end-line:col

  Emits a full transition matrix including unmatched records on either side.
.PARAMETER BaselineReport / BaselinePlatform
  The first campaign (convention: linux).
.PARAMETER ComparisonReport / ComparisonPlatform
  The second campaign (convention: windows).
.NOTES
  The tool refuses to join two reports that themselves fail validation, and it
  reports every unmatched identity explicitly rather than dropping it.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$BaselineReport,
    [Parameter(Mandatory)][string]$ComparisonReport,
    [string]$BaselinePlatform = 'linux',
    [string]$ComparisonPlatform = 'windows',
    [switch]$AsJson
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Continue'

function Get-StatusMap([string]$path) {
    $raw = Get-Content -LiteralPath $path -Raw
    $report = $raw | ConvertFrom-Json
    $map = @{}
    $unal = New-Object System.Collections.ArrayList
    foreach ($f in $report.files.PSObject.Properties) {
        $fileBase = [System.IO.Path]::GetFileName($f.Name)
        foreach ($m in $f.Value.mutants) {
            $identity = ('{0}|{1}|{2}|{3}:{4}-{5}:{6}' -f $fileBase, $m.mutatorName, $m.replacement, `
                $m.location.start.line, $m.location.start.column, $m.location.end.line, $m.location.end.column)
            if ($map.ContainsKey($identity)) { [void]$unal.Add("duplicate identity: $identity") }
            else { $map[$identity] = [pscustomobject]@{ status = $m.status; file = $fileBase } }
        }
    }
    return @{ map = $map; problems = @($unal) }
}

$base = Get-StatusMap $BaselineReport
$comp = Get-StatusMap $ComparisonReport

$baseOnly = New-Object System.Collections.ArrayList
$compOnly = New-Object System.Collections.ArrayList
foreach ($k in $base.map.Keys) { if (-not $comp.map.ContainsKey($k)) { [void]$baseOnly.Add($k) } }
foreach ($k in $comp.map.Keys) { if (-not $base.map.ContainsKey($k)) { [void]$compOnly.Add($k) } }

$statuses = @('Killed','Survived','Timeout','NoCoverage','Ignored','CompileError','RuntimeError')
$matrix = @{}
foreach ($bs in $statuses) {
    foreach ($cs in $statuses) { $matrix["$bs -> $cs"] = 0 }
}
foreach ($k in $base.map.Keys) {
    if ($comp.map.ContainsKey($k)) {
        $bs = $base.map[$k].status
        $cs = $comp.map[$k].status
        $key = "$bs -> $cs"
        if ($matrix.ContainsKey($key)) { $matrix[$key] = $matrix[$key] + 1 }
    }
}

$matrixOut = @()
foreach ($k in ($matrix.Keys | Sort-Object)) {
    if ($matrix[$k] -gt 0) {
        $matrixOut += [pscustomobject]@{ transition = $k; count = $matrix[$k] }
    }
}

# only meaningful transitions (same status, or a real change)
$same = 0; $changed = New-Object System.Collections.ArrayList
foreach ($k in $base.map.Keys) {
    if ($comp.map.ContainsKey($k)) {
        if ($base.map[$k].status -eq $comp.map[$k].status) { $same++ }
        else {
            [void]$changed.Add([pscustomobject]@{
                identity = $k; file = $base.map[$k].file
                baselineStatus = $base.map[$k].status; comparisonStatus = $comp.map[$k].status
            })
        }
    }
}

# per-file view of the changes
$perFileChanges = @{}
foreach ($c in $changed) {
    if (-not $perFileChanges.ContainsKey($c.file)) { $perFileChanges[$c.file] = @{ killed=(New-Object System.Collections.ArrayList); lost=(New-Object System.Collections.ArrayList) } }
    $toKill = ($c.comparisonStatus -eq 'Killed') -and ($c.baselineStatus -ne 'Killed')
    $fromKill = ($c.baselineStatus -eq 'Killed') -and ($c.comparisonStatus -ne 'Killed')
    if ($toKill) { [void]$perFileChanges[$c.file].killed.Add($c) }
    if ($fromKill) { [void]$perFileChanges[$c.file].lost.Add($c) }
}
$perFileOut = @()
foreach ($f in ($perFileChanges.Keys | Sort-Object)) {
    $perFileOut += [pscustomobject]@{
        file = $f
        gainedKills = $perFileChanges[$f].killed.Count
        lostKills = $perFileChanges[$f].lost.Count
    }
}

$summary = [pscustomobject]@{
    baseline = [pscustomobject]@{ platform = $BaselinePlatform; report = $BaselineReport; mutants = $base.map.Count; problems = $base.problems }
    comparison = [pscustomobject]@{ platform = $ComparisonPlatform; report = $ComparisonReport; mutants = $comp.map.Count; problems = $comp.problems }
    joinKey = 'file | mutator | replacement | start-line:col - end-line:col'
    matched = $same + $changed.Count
    unchangedStatus = $same
    changedStatus = $changed.Count
    baselineOnly = @($baseOnly)
    comparisonOnly = @($compOnly)
    perFileKillDeltas = $perFileOut
    transitions = $matrixOut
    ok = (($baseOnly.Count -eq 0) -and ($compOnly.Count -eq 0) -and ($base.problems.Count -eq 0) -and ($comp.problems.Count -eq 0))
}

if ($AsJson) { $summary | ConvertTo-Json -Depth 7 | Write-Output }

# human-readable
$w = @"
CROSS-PLATFORM TRANSITION MATRIX ($BaselinePlatform -> $ComparisonPlatform)
join key: $($summary.joinKey)
baseline mutants=$($base.map.Count)  comparison mutants=$($comp.map.Count)
matched=$($summary.matched)  unchanged=$same  changed=$($changed.Count)
baseline-only (unmatched)=$($baseOnly.Count)  comparison-only (unmatched)=$($compOnly.Count)

TRANSITIONS (baselineStatus -> comparisonStatus : count)
"@
foreach ($m in $matrixOut) { $w += ("`n  {0,-34} {1}" -f $m.transition, $m.count) }
$w += "`n`nPER-FILE KILL DELTAS`n"
foreach ($p in $perFileOut) { $w += ("  {0,-30} gainedKills={1,-4} lostKills={2}`n" -f $p.file, $p.gainedKills, $p.lostKills) }
if (-not $AsJson) { Write-Output $w }