<#
.SYNOPSIS
  Qualification controls for the independent reconciliation tooling.

  Commission: PILANDOK-CODEX-BEHAVIOURAL-QUALITY-INDEPENDENT-ASSURANCE-01

  Each control builds a synthetic mutation report, injects ONE deliberate
  defect, and asserts that the reconciliation tool DETECTS it. A tool that
  silently produces plausible figures from corrupt input is a rejected tool.

  All fixtures are generated in a temp directory; nothing is written into the
  repository except this script.
#>
[CmdletBinding()]
param(
    [string]$WorkDir = (Join-Path $env:TEMP 'apa-tool-qualification')
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Continue'

$tool = Join-Path $PSScriptRoot 'Reconcile-MutationReport.ps1'
$compare = Join-Path $PSScriptRoot 'Compare-MutationCampaigns.ps1'
if (-not (Test-Path $tool)) { throw "reconciliation tool not found next to this script" }

$pass = 0; $fail = New-Object System.Collections.ArrayList
function Check([string]$id, [string]$what, [bool]$condition, [string]$evidence) {
    if ($condition) { $script:pass++; Write-Output ("  PASS  {0}  {1}" -f $id, $what) }
    else { [void]$script:fail.Add(("$id $what :: $evidence")); Write-Output ("  FAIL  {0}  {1} :: {2}" -f $id, $what, $evidence) }
}

if (Test-Path $WorkDir) { Remove-Item $WorkDir -Recurse -Force -ErrorAction SilentlyContinue }
New-Item -ItemType Directory -Force -Path $WorkDir | Out-Null

# ------------------------------------------------------------------ fixture
# 6 mutants across 2 files. statuses: 3 Killed, 2 Survived, 1 Timeout.
# executed = 5, governing DKR = 60.00, framework score = (3+1)/6 = 66.67
function New-Fixture {
    $mut = @(
        [pscustomobject]@{ id='1'; mutatorName='Statement mutation'; replacement=''; status='Killed';
            location=@{ start=@{line=10;column=5}; end=@{line=10;column=9} } }
        [pscustomobject]@{ id='2'; mutatorName='Equality mutation'; replacement='!='; status='Killed';
            location=@{ start=@{line=20;column=7}; end=@{line=20;column=9} } }
        [pscustomobject]@{ id='3'; mutatorName='String mutation'; replacement='""'; status='Killed';
            location=@{ start=@{line=30;column=13}; end=@{line=30;column=20} } }
        [pscustomobject]@{ id='4'; mutatorName='Boolean mutation'; replacement='false'; status='Survived';
            location=@{ start=@{line=40;column=3}; end=@{line=40;column=8} } }
        [pscustomobject]@{ id='5'; mutatorName='Conditional (false) mutation'; replacement='false'; status='Survived';
            location=@{ start=@{line=50;column=9}; end=@{line=50;column=14} } }
        [pscustomobject]@{ id='6'; mutatorName='Block removal mutation'; replacement=''; status='Timeout';
            location=@{ start=@{line=60;column=2}; end=@{line=60;column=6} } }
    )
    $files = @{
        'Alpha.cs' = @{ mutants = @($mut[0..2]) }
        'Beta.cs'  = @{ mutants = @($mut[3..5]) }
    }
    return [pscustomobject]@{ schemaVersion='1'; files=$files; thresholds=@{ high=90; low=85; break=85 } }
}

function Save-Fixture([string]$path, $obj) {
    $obj | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $path -Encoding utf8
}

$truth = Join-Path $WorkDir 'truth.json'
Save-Fixture $truth (New-Fixture)

# T0 baseline: the tool must compute the known-correct figures.
Write-Output '== T0 baseline accuracy =='
$r0 = & $tool -ReportPath $truth -Platform 'test' -AsJson | ConvertFrom-Json
Check 'T0.1' 'killed=3'        ($r0.statuses.Killed   -eq 3) "got $($r0.statuses.Killed)"
Check 'T0.2' 'survived=2'      ($r0.statuses.Survived -eq 2) "got $($r0.statuses.Survived)"
Check 'T0.3' 'timeout=1'       ($r0.statuses.Timeout  -eq 1) "got $($r0.statuses.Timeout)"
Check 'T0.4' 'executed=5'      ($r0.executed -eq 5) "got $($r0.executed)"
Check 'T0.5' 'governing DKR=60.00' ($r0.governingDkr -eq 60.0) "got $($r0.governingDkr)"
Check 'T0.6' 'framework score=66.67 (timeout IS a framework kill)' ($r0.frameworkScore -eq 66.67) "got $($r0.frameworkScore)"
Check 'T0.7' 'identical identities, 0 duplicates' (($r0.duplicateIdentities -eq 0) -and ($r0.ok)) "dupes=$($r0.duplicateIdentities)"

# T1 duplicate mutant identity WITHIN the same file
# NOTE: identity includes the file name, so a duplicate must be inside one
# file to be a genuine duplicate. (The first draft of this control appended to a
# different file and therefore was not a duplicate at all - the control itself
# was wrong, which is why qualification must be run against the tool.)
Write-Output '== T1 duplicate identity within one file =='
$f1 = New-Fixture
$clone = [pscustomobject]@{ id='99'; mutatorName='Statement mutation'; replacement=''; status='Survived'
    location=@{ start=@{line=10;column=5}; end=@{line=10;column=9} } }
$f1.files.'Alpha.cs'.mutants += $clone
$p1 = Join-Path $WorkDir 'dup.json'; Save-Fixture $p1 $f1
$r1 = & $tool -ReportPath $p1 -Platform 'test' -Strict -AsJson 2>$null | ConvertFrom-Json
Check 'T1.1' 'duplicate reported' ($r1.duplicateIdentities -ge 1) "dupes=$($r1.duplicateIdentities)"
Check 'T1.2' 'Strict exits 1'     ($LASTEXITCODE -eq 1) "exit=$LASTEXITCODE"

# T2 missing report file
Write-Output '== T2 missing file =='
& $tool -ReportPath (Join-Path $WorkDir 'nope.json') -Platform 'test' 2>&1 | Out-Null
Check 'T2.1' 'exit 2 for missing file (hard, not Strict-dependent)' ($LASTEXITCODE -eq 2) "exit=$LASTEXITCODE"

# T3 truncated / malformed JSON
Write-Output '== T3 malformed report =='
$p3 = Join-Path $WorkDir 'truncated.json'
Set-Content -LiteralPath $p3 -Value '{"files": {"Alpha.cs": {"mutants": [' -Encoding utf8
& $tool -ReportPath $p3 -Platform 'test' -Strict 2>&1 | Out-Null
Check 'T3.1' 'exit non-zero on malformed JSON' ($LASTEXITCODE -ne 0) "exit=$LASTEXITCODE"

# T4 unrecognised status
Write-Output '== T4 unknown status =='
$f4 = New-Fixture
$f4.files.'Alpha.cs'.mutants[0].status = 'BogusStatus'
$p4 = Join-Path $WorkDir 'badstatus.json'; Save-Fixture $p4 $f4
$r4 = & $tool -ReportPath $p4 -Platform 'test' -Strict -AsJson 2>$null | ConvertFrom-Json
Check 'T4.1' 'unknown status counted as error' ($r4.unrecognisedStatuses -ge 1) "got $($r4.unrecognisedStatuses)"
Check 'T4.2' 'not silently folded into survived' ($r4.statuses.Survived -eq 2) "survived=$($r4.statuses.Survived)"

# T5 denominator discipline
Write-Output '== T5 denominator discipline =='
$f5 = New-Fixture
$f5.files.'Alpha.cs'.mutants[0].status = 'Survived'   # 2K/3S/1TO -> executed 5, DKR 40
$p5 = Join-Path $WorkDir 'denom.json'; Save-Fixture $p5 $f5
$r5 = & $tool -ReportPath $p5 -Platform 'test' -AsJson | ConvertFrom-Json
Check 'T5.1' 'governing DKR 40.00 (timeout excluded)' ($r5.governingDkr -eq 40.0) "got $($r5.governingDkr)"
Check 'T5.2' 'framework score 50.00 (timeout included)' ($r5.frameworkScore -eq 50.0) "got $($r5.frameworkScore)"
Check 'T5.3' 'framework denominator differs from governing' ($r5.denominators.frameworkExecuted -ne $r5.denominators.governingExecuted) "same"

# T6 platform misclassification: labels are explicit; swapping must swap attribution
Write-Output '== T6 platform attribution =='
$p6b = Join-Path $WorkDir 'b.json'; $p6c = Join-Path $WorkDir 'c.json'
Save-Fixture $p6b (New-Fixture)
$f6 = New-Fixture; $f6.files.'Alpha.cs'.mutants[1].status = 'Survived'
Save-Fixture $p6c $f6
$out = & $compare -BaselineReport $p6b -BaselinePlatform 'linux' -ComparisonReport $p6c -ComparisonPlatform 'windows' -AsJson | ConvertFrom-Json
$sw  = & $compare -BaselineReport $p6c -BaselinePlatform 'windows' -ComparisonReport $p6b -ComparisonPlatform 'linux' -AsJson | ConvertFrom-Json
Check 'T6.1' 'baseline label honoured' ($out.baseline.platform -eq 'linux') "got $($out.baseline.platform)"
Check 'T6.2' 'swapping labels swaps direction' ($out.changedStatus -eq $sw.changedStatus) "out=$($out.changedStatus) sw=$($sw.changedStatus)"
Check 'T6.3' 'transition direction recorded as linux->windows' (($out.transitions | Where-Object { $_.transition -eq 'Killed -> Survived' }).count -ge 1) "missing"

# T7 POSIX vs Windows path keys
# NOTE: the fixture stores 'files' as a hashtable, so its keys are enumerated
# via .Keys, not .PSObject.Properties (which on a hashtable yields Count/Keys/
# SyncRoot/Values metadata). The engine report itself is a JSON object, which
# ConvertFrom-Json turns into a PSCustomObject - a different shape.
Write-Output '== T7 path separator equivalence =='
$f7 = New-Fixture
$newFiles = @{}
foreach ($k in $f7.files.Keys) {
    $newFiles[('src/out/' + $k)] = $f7.files[$k]
}
$f7posix = [pscustomobject]@{ schemaVersion='1'; files=$newFiles }
$p7 = Join-Path $WorkDir 'posix.json'; Save-Fixture $p7 $f7posix
$r7 = & $tool -ReportPath $p7 -Platform 'test' -AsJson | ConvertFrom-Json
$baseFiles = @($r0.perFile | ForEach-Object { $_.file })
$posixFiles = @($r7.perFile | ForEach-Object { $_.file })
Check 'T7.1' 'POSIX keys attribute to the same file names' ((Compare-Object $baseFiles $posixFiles | Measure-Object).Count -eq 0) "base=$($baseFiles -join ',') posix=$($posixFiles -join ',')"
Check 'T7.2' 'identical totals through POSIX keys' ($r7.governingDkr -eq $r0.governingDkr) "got $($r7.governingDkr)"

# T8 incorrect join: change one mutant so inventories no longer match
Write-Output '== T8 join mismatch detection =='
$f8 = New-Fixture
$f8.files.'Alpha.cs'.mutants[1].replacement = 'DIFFERENT'
$p8 = Join-Path $WorkDir 'mismatch.json'; Save-Fixture $p8 $f8
$j8 = & $compare -BaselineReport $truth -ComparisonReport $p8 -AsJson | ConvertFrom-Json
Check 'T8.1' 'one unmatched baseline identity' ($j8.baselineOnly.Count -eq 1) "got $($j8.baselineOnly.Count)"
Check 'T8.2' 'one unmatched comparison identity' ($j8.comparisonOnly.Count -eq 1) "got $($j8.comparisonOnly.Count)"
Check 'T8.3' 'join flagged not-ok' (-not $j8.ok) "ok was true"

# T9 missing records / incomplete report
Write-Output '== T9 missing records =='
$f9 = New-Fixture
$f9files = @{}
$f9files['Alpha.cs'] = $f9.files.'Alpha.cs'    # Beta.cs deliberately dropped
$f9x = [pscustomobject]@{ schemaVersion='1'; files=$f9files }
$p9 = Join-Path $WorkDir 'partial.json'; Save-Fixture $p9 $f9x
$r9 = & $tool -ReportPath $p9 -Platform 'test' -AsJson | ConvertFrom-Json
Check 'T9.1' 'reports only the present files' ($r9.perFile.Count -eq 1) "files=$($r9.perFile.Count)"
Check 'T9.2' 'population correctly reflects the truncation' ($r9.totalMutantsParsed -eq 3) "got $($r9.totalMutantsParsed)"

# T10 'files' schema violation
Write-Output '== T10 schema violation =='
$p10 = Join-Path $WorkDir 'array.json'
Set-Content -LiteralPath $p10 -Value '{"files": [1,2,3]}' -Encoding utf8
& $tool -ReportPath $p10 -Platform 'test' -Strict 2>&1 | Out-Null
Check 'T10.1' 'array-valued files rejected' ($LASTEXITCODE -ne 0) "exit=$LASTEXITCODE"

Write-Output ''
Write-Output '=========================================='
Write-Output ("QUALIFICATION RESULT: {0} passed, {1} failed" -f $pass, $fail.Count)
if ($fail.Count -gt 0) {
    Write-Output 'Failures:'
    $fail | ForEach-Object { Write-Output ('  ' + $_) }
    exit 1
}
Write-Output 'ALL CONTROLS PASSED'
exit 0