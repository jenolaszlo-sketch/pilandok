<#
.SYNOPSIS
  Independent mutation-report reconciliation tool.

  Commission: PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01

  Written from scratch for this commission. It does NOT reuse, import or shell
  out to mutation/Verify-MutationResults.ps1 or any predecessor script.

.DESCRIPTION
  Parses one Stryker.NET mutation-report.json and produces:
    - complete mutation-status inventory (every status, not just the headline)
    - executed population and both candidate denominators
    - the governing DKR (killed / (killed + survived))
    - the engine framework score ((killed + timeout) / (... + survived))
    - a mutant identity index used for cross-platform joins
    - structural validation with explicit errors

  DESIGN DECISIONS THAT ARE THEMSELVES UNDER TEST
    - 'files' is an OBJECT keyed by path, not an array. Keys may use POSIX or
      Windows separators. File attribution uses [IO.Path]::GetFileName so both
      forms attribute identically.
    - Mutant 'id' is unique only WITHIN one file. It is never used as a global
      key. The global identity is
        file | mutator | replacement | start-line:col - end-line:col
    - Timeout is NOT a kill. It is excluded from the governing denominator and
      reported separately. NoCoverage, Ignored, CompileError and RuntimeError
      are reported separately too.
    - An unrecognised status is a hard error, never a silent assumption.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$ReportPath,
    [string]$Platform = 'unspecified',
    [string]$ManifestPath,
    [string]$ExpectedCommit,
    [string]$PopulationNote,
    [switch]$Strict,
    [switch]$AsJson
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Continue'

$KnownStatuses = @('Killed', 'Survived', 'Timeout', 'NoCoverage', 'Ignored', 'CompileError', 'RuntimeError')
$errors = New-Object System.Collections.ArrayList
$notes  = New-Object System.Collections.ArrayList

function Add-Err([string]$m) { [void]$errors.Add($m) }
function Add-Note([string]$m) { [void]$notes.Add($m) }

# ---------------------------------------------------------------- load + shape
if (-not (Test-Path -LiteralPath $ReportPath)) {
    Add-Err "report file not found: $ReportPath"
} else {
    $raw = Get-Content -LiteralPath $ReportPath -Raw
    if ($null -eq $raw -or $raw.Trim().Length -lt 10) {
        Add-Err "report is empty or truncated"
    } else {
        try {
            $report = $raw | ConvertFrom-Json
        } catch {
            Add-Err ("report is not valid JSON: " + $_.Exception.Message)
        }
        if (-not $errors.Contains('report is not valid JSON: ')) {
            if ($null -eq $report) { Add-Err "report parsed to null" }
            else {
                $filesProp = $report.PSObject.Properties['files']
                if ($null -eq $filesProp) { Add-Err "report has no 'files' property" }
                elseif ($filesProp.Value -isnot [System.Management.Automation.PSCustomObject]) {
                    Add-Err "'files' is not an object keyed by path (unexpected schema)"
                }
            }
        }
    }
}

if ($errors.Count -gt 0) {
    # A report that cannot be loaded or parsed is not a finding to report; it is
    # an inability to reconcile. That is always a hard failure, Strict or not.
    $result = [pscustomobject]@{
        platform = $Platform; report = $ReportPath; ok = $false
        loadFailed = $true
        errors = $errors; notes = $notes
    }
    if ($AsJson) { $result | ConvertTo-Json -Depth 6 | Write-Output } else { $result | Format-List | Out-String | Write-Output }
    exit 2
}

# ---------------------------------------------------------------- per-mutant pass
$mutants = New-Object System.Collections.ArrayList
$identityIndex = @{}
$dupes = New-Object System.Collections.ArrayList
$badShapes = New-Object System.Collections.ArrayList
$unknownStatus = New-Object System.Collections.ArrayList
$perFile = @{}
$emptyFiles = New-Object System.Collections.ArrayList

foreach ($f in $report.files.PSObject.Properties) {
    $fileBase = [System.IO.Path]::GetFileName($f.Name)
    if (-not $fileBase) { $fileBase = $f.Name }
    $mutantList = $f.Value.PSObject.Properties['mutants']
    if ($null -eq $mutantList -or $null -eq $mutantList.Value) {
        Add-Err "file entry '$fileBase' has no 'mutants' collection"
        continue
    }
    $n = @($mutantList.Value).Count
    if ($n -eq 0) { [void]$emptyFiles.Add($fileBase) }
    if (-not $perFile.ContainsKey($fileBase)) {
        $perFile[$fileBase] = @{ 'Killed'=0;'Survived'=0;'Timeout'=0;'NoCoverage'=0;'Ignored'=0;'CompileError'=0;'RuntimeError'=0; other=0; total=0 }
    }
    foreach ($m in $mutantList.Value) {
        $mutator = $m.mutatorName
        $replacement = $m.replacement
        $loc = $m.location
        $st = $m.status
        if ($null -eq $mutator -or $null -eq $replacement -or $null -eq $loc) {
            [void]$badShapes.Add("$fileBase : mutant missing mutatorName/replacement/location")
            continue
        }
        $sl = $loc.PSObject.Properties['start']; $el = $loc.PSObject.Properties['end']
        if ($null -eq $sl -or $null -eq $el -or $null -eq $sl.Value.line -or $null -eq $sl.Value.column) {
            [void]$badShapes.Add("$fileBase : mutant missing start/end location")
            continue
        }
        if ($null -eq $st) { [void]$badShapes.Add("$fileBase : mutant with no status"); continue }
        if ($KnownStatuses -notcontains $st) {
            [void]$unknownStatus.Add("$fileBase : unknown status '$st'")
            continue
        }
        $identity = ('{0}|{1}|{2}|{3}:{4}-{5}:{6}' -f $fileBase, $mutator, $replacement, $sl.Value.line, $sl.Value.column, $el.Value.line, $el.Value.column)
        if ($identityIndex.ContainsKey($identity)) {
            [void]$dupes.Add($identity)
        } else {
            $identityIndex[$identity] = $st
        }
        [void]$mutants.Add([pscustomobject]@{
            file = $fileBase; mutator = $mutator; replacement = $replacement; status = $st; identity = $identity
            line = [int]$sl.Value.line; column = [int]$sl.Value.column
        })
        $perFile[$fileBase][$st] = $perFile[$fileBase][$st] + 1
        $perFile[$fileBase]['total'] = $perFile[$fileBase]['total'] + 1
    }
}

foreach ($b in $badShapes)   { Add-Err  "malformed mutant record: $b" }
foreach ($u in $unknownStatus) { Add-Err "unrecognised status: $u" }
foreach ($d in $dupes)       { Add-Err "duplicate mutant identity: $d" }

# ---------------------------------------------------------------- totals
$counts = @{}
foreach ($s in $KnownStatuses) { $counts[$s] = @($mutants | Where-Object { $_.status -eq $s }).Count }

$totalParsed    = $mutants.Count
$killed         = $counts['Killed']
$survived       = $counts['Survived']
$timeout        = $counts['Timeout']
$noCoverage     = $counts['NoCoverage']
$ignored        = $counts['Ignored']
$compileError   = $counts['CompileError']
$runtimeError   = $counts['RuntimeError']

# Governing denominator: killed + survived ONLY.
$executed = $killed + $survived
$governingDkr = if ($executed -gt 0) { [Math]::Round(100.0 * $killed / $executed, 2) } else { $null }

# Engine framework denominator: killed + timeout + survived.
$frameworkExecuted = $killed + $timeout + $survived
$frameworkScore = if ($frameworkExecuted -gt 0) { [Math]::Round(100.0 * ($killed + $timeout) / $frameworkExecuted, 2) } else { $null }

# Sanity: noCoverage must not be silently folded into either denominator.
if ($noCoverage -gt 0) { Add-Note "$noCoverage NoCoverage mutants present; excluded from both denominators." }

# Population reconciliation: parsed == sum of all statuses.
$statusSum = $killed + $survived + $timeout + $noCoverage + $ignored + $compileError + $runtimeError
if ($statusSum -ne $totalParsed) {
    Add-Err "internal inconsistency: parsed $totalParsed but status sum is $statusSum"
}

# ---------------------------------------------------------------- manifest binding
$manifestInfo = $null
if ($ManifestPath) {
    if (-not (Test-Path -LiteralPath $ManifestPath)) {
        Add-Err "manifest not found: $ManifestPath"
    } else {
        try {
            $m = (Get-Content -LiteralPath $ManifestPath -Raw) | ConvertFrom-Json
            $repHash = $null
            foreach ($r in $m.reports) { $repHash = $r.sha256 }
            $actual = (Get-FileHash -LiteralPath $ReportPath -Algorithm SHA256).Hash
            $manifestInfo = [pscustomobject]@{
                manifestHash = $repHash; actualHash = $actual; match = ($repHash -eq $actual)
                manifestCommit = $m.commit
            }
            if (-not $manifestInfo.match) { Add-Err "manifest sha256 does not match the report file" }
            if ($ExpectedCommit -and $m.commit -ne $ExpectedCommit) {
                Add-Err "manifest commit $($m.commit) does not match expected $ExpectedCommit"
            }
        } catch {
            Add-Err ("manifest is not valid JSON: " + $_.Exception.Message)
        }
    }
} elseif ($ExpectedCommit) {
    Add-Err "-ExpectedCommit supplied without -ManifestPath: the commit cannot be bound to the report"
}

# ---------------------------------------------------------------- output
$perFileOut = @()
foreach ($k in ($perFile.Keys | Sort-Object)) {
    $pf = $perFile[$k]
    $pfExec = $pf['Killed'] + $pf['Survived']
    $perFileOut += [pscustomobject]@{
        file = $k; killed = $pf['Killed']; survived = $pf['Survived']; timeout = $pf['Timeout']
        noCoverage = $pf['NoCoverage']; ignored = $pf['Ignored']; compileError = $pf['CompileError']
        runtimeError = $pf['RuntimeError']; totalMutants = $pf['total']
        executed = $pfExec; dkr = if ($pfExec -gt 0) { [Math]::Round(100.0 * $pf['Killed'] / $pfExec, 2) } else { $null }
    }
}

$summary = [pscustomobject]@{
    platform = $Platform
    reportPath = $ReportPath
    ok = ($errors.Count -eq 0)
    totalMutantsParsed = $totalParsed
    statuses = [pscustomobject]@{
        Killed = $killed; Survived = $survived; Timeout = $timeout; NoCoverage = $noCoverage
        Ignored = $ignored; CompileError = $compileError; RuntimeError = $runtimeError
    }
    executed = $executed
    denominators = [pscustomobject]@{
        governing = 'killed + survived'
        framework = 'killed + timeout + survived'
        governingExecuted = $executed
        frameworkExecuted = $frameworkExecuted
    }
    governingDkr = $governingDkr
    frameworkScore = $frameworkScore
    uniqueIdentities = $identityIndex.Count
    duplicateIdentities = $dupes.Count
    malformedRecords = $badShapes.Count
    unrecognisedStatuses = $unknownStatus.Count
    emptyFileEntries = @($emptyFiles)
    populationNote = $PopulationNote
    manifest = $manifestInfo
    perFile = $perFileOut
    errors = @($errors)
    notes = @($notes)
}

if ($AsJson) { $summary | ConvertTo-Json -Depth 7 | Write-Output }
else { $summary | Format-List | Out-String | Write-Output }

if ($Strict -and $errors.Count -gt 0) { exit 1 }
exit 0