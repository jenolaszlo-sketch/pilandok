<#
.SYNOPSIS
    Runs the Authorization negative controls for PILANDOK-TEST-QUALITY-01.

.DESCRIPTION
    A negative control proves that a witness test can fail. For each control a
    deliberate defect is injected into the production source, the targeted test
    is executed, and the run must fail. The original file is then restored and
    its SHA-256 re-checked, so the tree cannot be left mutated.

    Every control is recorded with the injected defect, the test, the exit code
    and the restored-file hash. The baseline suite is executed first: if the
    witnesses are not green before injection, the controls certify nothing.

    Exits 0 only when the baseline passes and every control is detected.

.EXAMPLE
    pwsh -File mutation/Invoke-NegativeControls.ps1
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
    $OutDir = Join-Path $Repo 'release/PILANDOK-TEST-QUALITY-01/logs/negative-controls'
}
$testProject = Join-Path $Repo 'tests/Pilandok.Execution.Authorization.Tests/Pilandok.Execution.Authorization.Tests.csproj'
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$authorizer = 'src/Pilandok.Execution.Authorization/HufuProviderStartAuthorizer.cs'
$preflight  = 'src/Pilandok.Execution.Authorization/HufuDelegationAuthorityPreflight.cs'
$attachment = 'src/Pilandok.Execution.Authorization/HufuExecutionAttachment.cs'

$controls = @(
  @{ Id='NC-01'; File=$authorizer; Test='TQ_A3'
     Defect='Cancellation check removed from AuthorizeAsync'
     Find="        cancellationToken.ThrowIfCancellationRequested();`n        if (context is null || !context.Valid)"
     Replace="        if (context is null || !context.Valid)" }
  @{ Id='NC-02'; File=$authorizer; Test='TQ_R2'
     Defect='Binding-failure reason token replaced by the generic unavailable token'
     Find='"qingniao.start-binding-unavailable"'
     Replace='"qingniao.start-unavailable"' }
  @{ Id='NC-03'; File=$authorizer; Test='TQ_R4'
     Defect='Authority-failure reason token replaced by the generic unavailable token'
     Find='"qingniao.start-authority-unavailable"'
     Replace='"qingniao.start-unavailable"' }
  @{ Id='NC-04'; File=$authorizer; Test='TQ_R3'
     Defect='Request-invalid reason token replaced by the generic deny token'
     Find='"qingniao.start-request-invalid"'
     Replace='"qingniao.start-denied"' }
  @{ Id='NC-05'; File=$preflight; Test='TQ_R1'
     Defect='Action mapping made case-insensitive (Enum.TryParse ignoreCase: true)'
     Find='ignoreCase: false,'
     Replace='ignoreCase: true,' }
  @{ Id='NC-06'; File=$authorizer; Test='TQ_R12'
     Defect='Blank tenant identity silently substituted instead of refused'
     Find='        if (string.IsNullOrWhiteSpace(tenantId)) throw new ArgumentException("A tenant identity is required.", nameof(tenantId));'
     Replace='        if (string.IsNullOrWhiteSpace(tenantId)) tenantId = "tenant";' }
  @{ Id='NC-07'; File=$attachment; Test='TQ_A13'
     Defect='TryResolve context-validity check inverted, so an invalid context resolves as valid'
     Find="            if (!AuthorityValidation.ValidContext(resolved))`n            {`n                return false;`n            }"
     Replace="            if (AuthorityValidation.ValidContext(resolved))`n            {`n                return false;`n            }" }
  @{ Id='NC-08'; File=$attachment; Test='TQ_R8'
     Defect='Delegation/generation binding comparison removed from Decode'
     Find="        if (!string.Equals(delegationId, expectedDelegation, StringComparison.Ordinal)`n            || !string.Equals(generation, expectedGenerationValue, StringComparison.Ordinal))`n        {"
     Replace="        if (delegationId.Length < 0)`n        {" }
  @{ Id='NC-09'; File=$attachment; Test='TQ_A14'
     Defect='Empty context-field guard removed from Field'
     Find="        if (string.IsNullOrEmpty(value))`n        {`n            throw new ArgumentException(`"An authority context field is required.`", nameof(value));`n        }"
     Replace='        // guard removed by NC-09' }
  @{ Id='NC-10'; File=$preflight; Test='TQ_R5'
     Defect='Malformed-command diagnostic no longer names the cause with its stable token'
     Find='$"The derivation command is malformed: {exception.Message}"'
     Replace='$"The derivation command is invalid: {exception.Message}"' }
  @{ Id='NC-11'; File=$preflight; Test='TQ_A6'
     Defect='Null-context guard removed from PreflightAsync'
     Find="        ArgumentNullException.ThrowIfNull(context);`n`n        Penghou.Hufu.RequestedAuthority requested;"
     Replace="        Penghou.Hufu.RequestedAuthority requested;" }
  @{ Id='NC-12'; File=$authorizer; Test='TQ_R3'
     Defect='Provider canonicalization removed, so a non-canonical provider is authorized'
     Find="            var provider = AuthorityValidation.NormalizePath(context.Provider);`n            if (provider != context.Provider)"
     Replace="            var provider = context.Provider;`n            if (provider.Length < 0)" }
  @{ Id='NC-13'; File=$attachment; Test='TQ_R9'
     Defect='Binding guard removed from Binding()'
     Find="        if (string.IsNullOrWhiteSpace(value) || value.Any(char.IsControl))`n        {`n            throw new ArgumentException(`"A delegation binding is required.`", parameterName);`n        }"
     Replace='        // guard removed by NC-13' }
  @{ Id='NC-14'; File=$attachment; Test='TQ_R7'
     Defect='Encoding-version and arity check weakened to a no-op'
     Find="        if (parts.Length != 8 || !string.Equals(parts[0], EncodingVersion, StringComparison.Ordinal))"
     Replace='        if (parts.Length < 0)' }
)

function Get-Sha([string]$text) {
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try {
        return ([BitConverter]::ToString($sha.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($text)))).Replace('-', '').ToLowerInvariant()
    }
    finally { $sha.Dispose() }
}

$baseline = & dotnet test $testProject -f $Framework --nologo 2>&1
$baselineExit = $LASTEXITCODE
$baseline | Out-File -Encoding utf8 (Join-Path $OutDir 'baseline-tests.log')
$baselineLine = ($baseline | Select-String -Pattern '^(Passed!|Failed!)' | Select-Object -Last 1).Line
Write-Output ('baseline-exit=' + $baselineExit + ' ' + $baselineLine)

$results = @()
foreach ($c in $controls) {
    $path = Join-Path $Repo $c.File
    $original = [System.IO.File]::ReadAllText($path)
    $originalSha = Get-Sha $original
    $first = $original.IndexOf($c.Find, [System.StringComparison]::Ordinal)
    $last = $original.LastIndexOf($c.Find, [System.StringComparison]::Ordinal)
    if ($first -lt 0 -or $first -ne $last) {
        $results += [pscustomobject]@{ id = $c.Id; test = $c.Test; file = $c.File; defect = $c.Defect;
            mutated = $false; detected = $false; exitCode = $null
            note = 'find-string not unique: ' + $first + '/' + $last }
        Write-Output ($c.Id + ' ABORTED (find-string not unique)')
        continue
    }

    $mutated = $original.Substring(0, $first) + $c.Replace + $original.Substring($first + $c.Find.Length)
    $exit = $null
    $note = ''
    try {
        [System.IO.File]::WriteAllText($path, $mutated)
        $log = & dotnet test $testProject -f $Framework --nologo --filter ('FullyQualifiedName~' + $c.Test) 2>&1
        $exit = $LASTEXITCODE
        $log | Out-File -Encoding utf8 (Join-Path $OutDir ($c.Id.ToLowerInvariant() + '-' + $c.Test + '.log'))
        $note = ($log | Select-String -Pattern '^(Passed!|Failed!)' | Select-Object -Last 1).Line
    }
    catch {
        $note = 'harness-error: ' + $_.Exception.Message
    }
    finally {
        [System.IO.File]::WriteAllText($path, $original)
    }

    $restoredSha = Get-Sha ([System.IO.File]::ReadAllText($path))
    if ($restoredSha -ne $originalSha) { throw ('restore failure for ' + $c.Id) }
    $detected = ($null -ne $exit -and $exit -ne 0)
    $results += [pscustomobject]@{ id = $c.Id; test = $c.Test; file = $c.File; defect = $c.Defect;
        mutated = $true; detected = $detected; exitCode = $exit; note = $note; sha256 = $originalSha }
    Write-Output ($c.Id + ' ' + $c.Test + ' exit=' + $exit + ' detected=' + $detected)
}

$results | ConvertTo-Json -Depth 4 | Out-File -Encoding utf8 (Join-Path $OutDir 'negative-controls.json')
$detectedCount = @($results | Where-Object { $_.detected }).Count
$md = @(
    '# Negative controls (raw run)',
    '',
    ('- Framework: ' + $Framework),
    ('- Baseline suite exit: ' + $baselineExit + ' (' + $baselineLine + ')'),
    '',
    '| Control | Test | Defect injected | Test exit | Detected |',
    '|---|---|---|---:|---|'
)
foreach ($r in $results) {
    $verdict = if ($r.detected) { 'yes' } else { 'NO' }
    $md += ('| ' + $r.id + ' | `' + $r.test + '` | ' + $r.defect + ' | ' + $r.exitCode + ' | ' + $verdict + ' |')
}
$md | Out-File -Encoding utf8 (Join-Path $OutDir 'negative-controls.md')

Write-Output ('summary: ' + $detectedCount + '/' + $results.Count + ' detected')
$failed = ($baselineExit -ne 0) -or ($detectedCount -ne $results.Count)
if ($failed) { Write-Output 'NEGATIVE-CONTROLS-FAILED'; exit 1 }
Write-Output 'NEGATIVE-CONTROLS-OK'
exit 0
