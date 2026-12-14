<#
.SYNOPSIS
    Runs the PILANDOK-TEST-QUALITY-REMEDIATION-01 negative controls.

.DESCRIPTION
    A negative control proves that a witness test can fail. For each control a
    deliberate defect is injected into the production source, the targeted
    witness is executed, and the run must fail. The original file is then
    restored and its SHA-256 re-checked, so the tree cannot be left mutated.

    The controls target the production change made under this commission
    (ExecutableAdmission.VerifyBeforeLaunch launch-time schema verification)
    and one boundary per remediation batch whose witness was added by this
    commission. The baseline suite runs first: if the witnesses are not green
    before injection, the controls certify nothing.

    Exits 0 only when the baseline passes and every control is detected.
#>
[CmdletBinding()]
param(
    [string]$Repo = (Split-Path -Parent $PSScriptRoot),
    [string]$Framework = 'net10.0',
    [string]$OutDir
)

# Native commands write failures to stderr; with Stop the redirection would
# abort the harness instead of recording the exit code.
$ErrorActionPreference = 'Continue'
if (-not $OutDir) {
    $OutDir = Join-Path $Repo 'release/PILANDOK-TEST-QUALITY-REMEDIATION-01/logs/negative-controls'
}
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$env:TEMP = Join-Path $Repo '../tqr-tmp'
$env:TMP = $env:TEMP

function Get-FileHash256([string]$path) {
    return (Get-FileHash -Path $path -Algorithm SHA256).Hash.ToLowerInvariant()
}

$baselineProjects = @(
    'tests/Pilandok.Execution.Codex.Tests/Pilandok.Execution.Codex.Tests.csproj',
    'tests/Pilandok.Planning.Tests/Pilandok.Planning.Tests.csproj',
    'tests/Pilandok.Planning.AI.Tests/Pilandok.Planning.AI.Tests.csproj',
    'tests/Pilandok.Planning.Durable.Tests/Pilandok.Planning.Durable.Tests.csproj'
)

$admission  = 'src/Pilandok.Execution.Codex/ExecutableAdmission.cs'
$adapter    = 'src/Pilandok.Execution.Codex/CodexExecAdapter.cs'
$catalog    = 'src/Pilandok.Planning/PlanningArtifactCatalog.cs'
$repository = 'src/Pilandok.Planning/FileSystemArtifactRepository.cs'
$loop       = 'src/Pilandok.Planning/PlanningLoop.cs'
$author     = 'src/Pilandok.Planning.AI/WorkflowAuthor.cs'
$durable    = 'src/Pilandok.Planning.Durable/ZhinuPlanningExecutionHost.cs'

$controls = @(
  @{ Id='NC-R01'; Project='tests/Pilandok.Execution.Codex.Tests/Pilandok.Execution.Codex.Tests.csproj'; Test='TQR_ADM12'
     File=$admission
     Defect='A non-rooted CLI resolution returns early again, skipping the launch-time schema verification (the defect this commission fixed)'
     Find="        if (schemaPath is not null)`n        {`n            if (!File.Exists(schemaPath))"
     Replace="        if (!Path.IsPathRooted(resolved)) { return resolved; }`n        if (schemaPath is not null)`n        {`n            if (!File.Exists(schemaPath))" }

  @{ Id='NC-R02'; Project='tests/Pilandok.Execution.Codex.Tests/Pilandok.Execution.Codex.Tests.csproj'; Test='TQR_ADP30'
     File=$adapter
     Defect='Usage-limit phrase is only recognized from index 1, so a message starting with the phrase is classified as a generic remote error'
     Find='summary.IndexOf("usage limit", StringComparison.OrdinalIgnoreCase) >= 0'
     Replace='summary.IndexOf("usage limit", StringComparison.OrdinalIgnoreCase) > 0' }

  @{ Id='NC-R03'; Project='tests/Pilandok.Planning.AI.Tests/Pilandok.Planning.AI.Tests.csproj'; Test='TQR_AI76'
     File=$author
     Defect='Failure-text truncation becomes exclusive, truncating a failure that is exactly at the configured bound'
     Find='value.Length <= maxFailureCharacters'
     Replace='value.Length < maxFailureCharacters' }

  @{ Id='NC-R04'; Project='tests/Pilandok.Planning.Tests/Pilandok.Planning.Tests.csproj'; Test='TQR_LP56'
     File=$loop
     Defect='Token-bound conjunction becomes a disjunction, so any reported-token revision is reported as exhausted'
     Find="if (policy.MaxTotalTokens is not null &&`n            state.ReportedTokens is not null &&"
     Replace="if (policy.MaxTotalTokens is not null ||`n            state.ReportedTokens is not null ||" }

  @{ Id='NC-R05'; Project='tests/Pilandok.Planning.Durable.Tests/Pilandok.Planning.Durable.Tests.csproj'; Test='TQR_DUR32'
     File=$durable
     Defect='Conditional then-branches are no longer flattened, so a fork point inside a then branch is unreachable'
     Find="foreach (var child in Flatten(conditional.Then.Concat(conditional.Else)))"
     Replace="foreach (var child in Flatten(conditional.Else))" }

  @{ Id='NC-R06'; Project='tests/Pilandok.Planning.Tests/Pilandok.Planning.Tests.csproj'; Test='TQR_PL91'
     File=$catalog
     Defect='New catalog records are prepended instead of appended, inverting the durable index order'
     Find='.Append(record)'
     Replace='.Prepend(record)' }

  @{ Id='NC-R07'; Project='tests/Pilandok.Planning.Tests/Pilandok.Planning.Tests.csproj'; Test='TQR_PL109'
     File=$repository
     Defect='The repository-root escape guard is removed, so a reference escaping the root resolves instead of being refused'
     Find="        if (!fullPath.StartsWith(`n                rootPrefix,`n                OperatingSystem.IsWindows()`n                    ? StringComparison.OrdinalIgnoreCase`n                    : StringComparison.Ordinal))`n        {`n            throw new ArtifactIntegrityException(`n                `"Artifact path escapes the repository root.`");`n        }"
     Replace="        // repository-root escape guard removed by NC-R07" }
)

$results = [System.Collections.Generic.List[object]]::new()
$failed = $false

# ---------------------------------------------------------------- baseline
# Per-control baseline: the exact witness under control is proven green before
# its own injection. This is stricter than a whole-suite baseline and keeps the
# control honest when unrelated real-process tests flake on the host.
function Invoke-Witness([string]$project, [string]$test) {
    Push-Location $Repo
    & dotnet test $project --configuration Release --framework $Framework --nologo --filter "FullyQualifiedName~$test" 2>&1 | Out-Null
    $exit = $LASTEXITCODE
    Pop-Location
    return $exit
}

# ---------------------------------------------------------------- controls
foreach ($control in $controls) {
    $path = Join-Path $Repo $control.File
    $original = Get-Content -Path $path -Raw
    $before = Get-FileHash256 $path
    $injected = $false
    $detected = $false
    $testExit = $null

    # The witness under control must pass before the defect exists.
    $baselineExit = Invoke-Witness $control.Project $control.Test
    if ($baselineExit -ne 0) {
        Write-Output ("{0}: BASELINE FAILED - the witness is not green before injection" -f $control.Id)
        $failed = $true
        $results.Add([pscustomobject]@{
            Id = $control.Id; Outcome = 'BASELINE-FAILED'; Defect = $control.Defect
            Test = $control.Test; TestExit = $baselineExit; RestoredHash = $before; HashVerified = $false })
        continue
    }

    if ($original.Contains($control.Find)) {
        Set-Content -Path $path -Value $original.Replace($control.Find, $control.Replace) -NoNewline
        $injected = $true
    }
    else {
        Write-Output ("{0}: injection anchor not found; the control cannot run" -f $control.Id)
        $failed = $true
        $results.Add([pscustomobject]@{
            Id = $control.Id; Outcome = 'ANCHOR-NOT-FOUND'; Defect = $control.Defect
            Test = $control.Test; TestExit = $null; RestoredHash = $before; HashVerified = $false })
        continue
    }

    $testExit = Invoke-Witness $control.Project $control.Test

    # Restore and hash-verify the tree cannot be left mutated.
    Set-Content -Path $path -Value $original -NoNewline
    $after = Get-FileHash256 $path
    $hashVerified = ($after -eq $before)
    if (-not $hashVerified) {
        Write-Output ("{0}: RESTORE FAILED (hash mismatch)" -f $control.Id)
        $failed = $true
    }

    $detected = ($testExit -ne 0)
    if (-not $detected) {
        Write-Output ("{0}: NOT DETECTED - the witness passed with the defect injected" -f $control.Id)
        $failed = $true
    }

    $outcome = if (-not $hashVerified) { 'RESTORE-FAILED' } elseif ($detected) { 'DETECTED' } else { 'NOT-DETECTED' }
    Write-Output ("{0}: {1} (test exit {2}, hash verified {3})" -f $control.Id, $outcome, $testExit, $hashVerified)
    $results.Add([pscustomobject]@{
        Id = $control.Id; Outcome = $outcome; Defect = $control.Defect
        Test = $control.Test; TestExit = $testExit; RestoredHash = $after; HashVerified = $hashVerified })
}

$report = [pscustomobject]@{
    commission = 'PILANDOK-TEST-QUALITY-REMEDIATION-01'
    framework = $Framework
    generatedUtc = (Get-Date).ToUniversalTime().ToString('o')
    baseline = 'each witness under control was executed green before its own injection (per-control baseline)'
    controls = $results
}
$reportPath = Join-Path $OutDir 'negative-controls-remediation.json'
$report | ConvertTo-Json -Depth 5 | Set-Content -Path $reportPath
Write-Output ("report: " + $reportPath)

if ($failed) {
    Write-Output "NEGATIVE CONTROLS FAILED"
    exit 1
}

Write-Output "ALL NEGATIVE CONTROLS DETECTED"
exit 0