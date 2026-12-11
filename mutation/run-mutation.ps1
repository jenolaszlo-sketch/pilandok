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
    [Parameter(Mandatory = $true)][ValidateSet('smoke','security-codex','security-authorization','project-execution','project-execution-abstractions','project-planning','full')]
    [string]$Mode,
    [string]$Since
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$scratch = if ($env:PILANDOK_MUTATION_TMP) { $env:PILANDOK_MUTATION_TMP } else { Join-Path ([IO.Path]::GetTempPath()) 'pilandok-mutation-tmp' }
New-Item -ItemType Directory -Force -Path $scratch | Out-Null
$env:TEMP = $scratch; $env:TMP = $scratch
Set-Location $repo
$logDir = Join-Path $repo 'release/IDENTITY-01/logs/mutation'
New-Item -ItemType Directory -Force -Path $logDir | Out-Null
$log = Join-Path $logDir ("stryker-" + $Mode + '-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '.log')
"mode=$Mode since=$Since started=$(Get-Date -Format o)" | Tee-Object -FilePath $log
dotnet tool restore 2>&1 | Tee-Object -FilePath $log -Append
$config = switch ($Mode) {
    'smoke' { 'mutation/stryker.smoke.json' }
    'security-codex' { 'mutation/stryker.security-codex.json' }
    'security-authorization' { 'mutation/stryker.security-authorization.json' }
    'project-execution' { 'mutation/stryker.project-execution.json' }
    'project-execution-abstractions' { 'mutation/stryker.project-execution-abstractions.json' }
    'project-planning' { 'mutation/stryker.project-planning.json' }
    'full' { 'mutation/stryker.full.json' }
}
$args = @('dotnet-stryker', '-s', 'Pilandok.slnx', '-f', $config)
if ($Since) { $args += "--since:$Since" }
dotnet @args 2>&1 | Tee-Object -FilePath $log -Append
"exit=$LASTEXITCODE" | Tee-Object -FilePath $log -Append
# Retain and hash the newest report set
$out = Join-Path $repo 'StrykerOutput'
if (Test-Path $out) {
    $latest = Get-ChildItem $out | Sort-Object Name -Descending | Select-Object -First 1
    $dest = Join-Path $logDir ("reports-" + $Mode)
    Copy-Item $latest.FullName $dest -Recurse -Force
    Get-ChildItem $dest -Recurse -File | Sort-Object FullName | ForEach-Object {
        "{0} {1}" -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash, $_.FullName.Substring($dest.Length + 1)
    } | Tee-Object -FilePath $log -Append
}
