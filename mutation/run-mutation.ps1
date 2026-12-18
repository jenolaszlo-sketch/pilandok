#Requires -Version 5.1
<#
.SYNOPSIS
  Reproducible Stryker.NET runner for PILANDOK-IDENTITY-01 mutation modes.
.USAGE
  powershell -File mutation/run-mutation.ps1 -Mode smoke|security-codex|security-authorization|project-execution|project-execution-abstractions|project-planning|full [-Since <committish>]
  Sets TEMP/TMP to a scratch dir, runs dotnet tool restore, executes the
  matching config, then hashes every report under StrykerOutput into the log.
#>
param(
    [Parameter(Mandatory = $true)][ValidateSet('smoke','security-codex','security-authorization','project-execution','project-execution-abstractions','project-planning','project-planning-ai','project-planning-durable','full')]
    [string]$Mode,
    [string]$Since,
    [string]$Commission = 'IDENTITY-01'
)
$ErrorActionPreference = 'Continue'
# NOTE: 'Continue' is deliberate. With 'Stop', a native command that writes to
# stderr (Stryker does this when the score falls below the configured break
# threshold) aborts the script before the reports are retained, which is how
# the first Windows campaign lost its report. The engine exit code is captured
# explicitly and propagated at the end, so a failing campaign still fails CI.
$scriptStart = [DateTimeOffset]::UtcNow
$engineExit = 0
$repo = Split-Path -Parent $PSScriptRoot
$scratch = if ($env:PILANDOK_MUTATION_TMP) { $env:PILANDOK_MUTATION_TMP } else { Join-Path ([IO.Path]::GetTempPath()) 'pilandok-mutation-tmp' }
New-Item -ItemType Directory -Force -Path $scratch | Out-Null
$env:TEMP = $scratch; $env:TMP = $scratch
Set-Location $repo
$logDir = Join-Path $repo "release/$Commission/logs/mutation"
New-Item -ItemType Directory -Force -Path $logDir | Out-Null
$log = Join-Path $logDir ("stryker-" + $Mode + '-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '.log')
"mode=$Mode since=$Since started=$(Get-Date -Format o)" | Tee-Object -FilePath $log
dotnet tool restore 2>&1 | Tee-Object -FilePath $log -Append
# Capture SDK version for toolchain provenance (F-09)
$dotnetVersion = dotnet --version 2>&1 | Select-Object -First 1
"dotnet --version=$dotnetVersion" | Tee-Object -FilePath $log -Append
$config = switch ($Mode) {
    'smoke' { 'mutation/stryker.smoke.json' }
    'security-codex' { 'mutation/stryker.security-codex.json' }
    'security-authorization' { 'mutation/stryker.security-authorization.json' }
    'project-execution' { 'mutation/stryker.project-execution.json' }
    'project-execution-abstractions' { 'mutation/stryker.project-execution-abstractions.json' }
    'project-planning' { 'mutation/stryker.project-planning.json' }
    'project-planning-ai' { 'mutation/stryker.project-planning-ai.json' }
    'project-planning-durable' { 'mutation/stryker.project-planning-durable.json' }
    'full' { 'mutation/stryker.full.json' }
}
$args = @('dotnet-stryker', '-s', 'Pilandok.slnx', '-f', $config)
if ($Since) { $args += "--since:$Since" }
function Invoke-Engine {
    # Runs the engine with Start-Process + file redirection and BOUNDED POLLING
    # instead of -Wait. This prevents the hang caused by test-host grandchildren
    # inheriting the redirected stdout/stderr handles (observed in
    # PILANDOK-TEST-QUALITY-01 Windows run 49152301586 and
    # PILANDOK-CODEX-DETERMINISM-AND-BEHAVIOURAL-CLOSURE-01 run 50097967154:
    # engine finished but -Wait blocked on inherited handles for hours).
    #
    # Strategy: Start-Process -PassThru (no -Wait), then bounded polling with
    # Wait-Process -Timeout. On timeout, dump process tree for diagnosis,
    # then force-kill and return a distinct exit code.
    param([string[]]$EngineArgs)
    $out = $log + '.engine.out'
    $err = $log + '.engine.out.err'
    if (Test-Path $out) { Remove-Item $out -Force }
    if (Test-Path $err) { Remove-Item $err -Force }

    $proc = Start-Process -FilePath 'dotnet' -ArgumentList $EngineArgs -NoNewWindow `
        -RedirectStandardOutput $out -RedirectStandardError $err -PassThru

    $engineStart = [DateTimeOffset]::UtcNow
    $timeoutMinutes = 300  # 5 hours max for the engine itself
    $pollIntervalSeconds = 30
    $engineExit = $null

    try {
        while ($true) {
            # Check if process has exited using HasExited (more reliable than Wait-Process)
            $proc.Refresh()
            if ($proc.HasExited) {
                $engineExit = $proc.ExitCode
                break
            }
            # Wait with timeout, but also check HasExited after wait returns
            $waited = Wait-Process -Id $proc.Id -Timeout ($pollIntervalSeconds * 1000) -ErrorAction SilentlyContinue
            $proc.Refresh()
            if ($proc.HasExited) {
                $engineExit = $proc.ExitCode
                break
            }
            $elapsed = ([DateTimeOffset]::UtcNow - $engineStart).TotalMinutes
            if ($elapsed -ge $timeoutMinutes) {
                # TIMEOUT: dump process tree for diagnosis, then force-kill
                "ENGINE TIMEOUT at $elapsed minutes - dumping process tree" | Tee-Object -FilePath $log -Append
                try {
                    Get-CimInstance Win32_Process | Where-Object { $_.ParentProcessId -eq $proc.Id } | ForEach-Object {
                        "  CHILD PID=$($_.ProcessId) CMD=$($_.CommandLine)" | Tee-Object -FilePath $log -Append
                    }
                    Get-CimInstance Win32_Process | Where-Object { $_.ProcessId -eq $proc.Id } | ForEach-Object {
                        "  ENGINE PID=$($_.ProcessId) CMD=$($_.CommandLine)" | Tee-Object -FilePath $log -Append
                    }
                } catch {
                    "  (process tree dump failed: $($_.Message))" | Tee-Object -FilePath $log -Append
                }
                try { Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue } catch {}
                $engineExit = 999  # distinct timeout exit code
                break
            }
            # Progress heartbeat
            "engine running... elapsed=$([math]::Round($elapsed,1)) min" | Tee-Object -FilePath $log -Append
        }
    } finally {
        # Ensure output files are always read and appended to the log
        Get-Content $out -ErrorAction SilentlyContinue | Tee-Object -FilePath $log -Append
        Get-Content $err -ErrorAction SilentlyContinue | Tee-Object -FilePath $log -Append
    }
    return $engineExit
}
function Retention-Step {
    param([string]$Which, [string]$DestName)
    $out = Join-Path $repo 'StrykerOutput'
    if (-not (Test-Path $out)) { return }
    $latest = Get-ChildItem $out | Sort-Object Name -Descending | Select-Object -First 1
    if (-not $latest) { return }
    $dest = Join-Path $logDir $DestName
    Copy-Item $latest.FullName $dest -Recurse -Force
    Get-ChildItem $dest -Recurse -File | Sort-Object FullName | ForEach-Object {
        "{0} {1}" -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash, $_.FullName.Substring($dest.Length + 1)
    } | Tee-Object -FilePath $log -Append
}

if ($Mode -eq 'full') {
    # M4 full = the seven component configs executed sequentially, one retained
    # report set each. (Solution-wide "mutate: src/**/*.cs" produced an EMPTY
    # population under Stryker.NET 5.2.0 - infrastructure finding recorded in
    # D-TQ07/D-TQ10; verifier now rejects empty populations.)
    $componentModes = @('security-codex', 'security-authorization', 'project-execution', 'project-execution-abstractions', 'project-planning', 'project-planning-ai', 'project-planning-durable')
    foreach ($cm in $componentModes) {
        $cconfig = 'mutation/' + $cm + '.json'
        if (-not (Test-Path (Join-Path $repo $cconfig))) { $cconfig = 'mutation/stryker.' + $cm + '.json' }
        "full-part=$cm started=$(Get-Date -Format o)" | Tee-Object -FilePath $log -Append
        $partExit = Invoke-Engine -EngineArgs @('dotnet-stryker', '-s', 'Pilandok.slnx', '-f', $cconfig)
        "full-part=$cm exit=$partExit" | Tee-Object -FilePath $log -Append
        if ($partExit -ne 0) { $engineExit = $partExit }
        Retention-Step -Which $cm -DestName ("reports-" + $cm)
    }
    "exit=$engineExit" | Tee-Object -FilePath $log -Append
} else {
    $engineExit = Invoke-Engine -EngineArgs $args
    "exit=$engineExit" | Tee-Object -FilePath $log -Append
    Retention-Step -Which $Mode -DestName ("reports-" + $Mode)
}
# Machine-readable execution fingerprint (PILANDOK-TEST-QUALITY-01):
# commit + tool + SDK + OS binding for every retained report (all reports-* dirs).
if (Test-Path $logDir) {
    $reports = @()
    foreach ($d in (Get-ChildItem $logDir -Directory | Where-Object { $_.Name -like 'reports-*' })) {
        $folderComponent = $d.Name -replace '^reports-', ''
        foreach ($f in (Get-ChildItem $d.FullName -Filter '*.json' -Recurse -File | Where-Object { $_.Name -match '^mutation-report.*\.json$' })) {
            $component = if ($f.Name -match '^mutation-report-(.+)\.json$') { $matches[1] } else { $folderComponent }
            $reports += [PSCustomObject]@{
                file = $f.FullName.Substring($logDir.Length + 1).Replace('\', '/')
                component = $component
                sha256 = (Get-FileHash $f.FullName -Algorithm SHA256).Hash
            }
        }
    }
    $tools = @()
    foreach ($t in (Get-Content (Join-Path $repo '.config/dotnet-tools.json') | ConvertFrom-Json).tools.PSObject.Properties) {
        $tools += ($t.Name + ' ' + $t.Value.version)
    }
    $sdk = (dotnet --version 2>&1 | Select-Object -First 1)
    $manifest = [PSCustomObject]@{
        commission = $Commission
        mode = $Mode
        commit = (git rev-parse HEAD)
        commitTimeUtc = [DateTimeOffset]::UtcNow.ToString('o')
        startedUtc = $scriptStart.ToString('o')
        tools = $tools
        sdk = $sdk
        os = [System.Runtime.InteropServices.RuntimeInformation]::OSDescription
        config = "mutation/$((Split-Path -Leaf $config))"
        reports = $reports
    }
    $manifest | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $logDir 'manifest.json')
}
"runner-exit=$engineExit" | Tee-Object -FilePath $log -Append
exit $engineExit
