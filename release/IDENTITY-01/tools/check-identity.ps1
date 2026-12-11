#Requires -Version 5.1
<#
.SYNOPSIS
  PILANDOK-IDENTITY-01 automated identity-consistency checker (D-ID115).
  Verifies that the migrated trees carry no residual old-identity tokens
  (Penghou.Qingniao*/Penghou.Guihua*, components/guihua) and that every
  normative Pilandok.* project exists with the expected PackageId.
  Exits 0 on PASS, 1 on any residual.
#>
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))  # release/IDENTITY-01/tools -> repo root
Set-Location $repo

# Normative mapping: directory -> expected PackageId
$expect = @(
  @('src/Pilandok.Execution.Abstractions', 'Pilandok.Execution.Abstractions'),
  @('src/Pilandok.Execution',               'Pilandok.Execution'),
  @('src/Pilandok.Execution.Codex',         'Pilandok.Execution.Codex'),
  @('src/Pilandok.Execution.Authorization', 'Pilandok.Execution.Authorization'),
  @('src/Pilandok.Planning',                'Pilandok.Planning'),
  @('src/Pilandok.Planning.AI',             'Pilandok.Planning.AI'),
  @('src/Pilandok.Planning.Durable',        'Pilandok.Planning.Durable'),
  @('tests/Pilandok.Execution.Tests',               'Pilandok.Execution.Tests'),
  @('tests/Pilandok.Execution.Codex.Tests',         'Pilandok.Execution.Codex.Tests'),
  @('tests/Pilandok.Execution.Authorization.Tests', 'Pilandok.Execution.Authorization.Tests'),
  @('tests/Pilandok.Planning.Tests',                'Pilandok.Planning.Tests'),
  @('tests/Pilandok.Planning.AI.Tests',             'Pilandok.Planning.AI.Tests'),
  @('tests/Pilandok.Planning.Durable.Tests',        'Pilandok.Planning.Durable.Tests'),
  @('samples/Pilandok.Execution.Sample',    'Pilandok.Execution.Sample'),
  @('samples/Pilandok.Planning.Sample',     'Pilandok.Planning.Sample')
)

$fail = 0

Write-Output '== positive identity: project dirs + PackageId =='
foreach ($e in $expect) {
  $dir = $e[0]; $id = $e[1]
  $csproj = Join-Path $dir "$id.csproj"
  if (-not (Test-Path $csproj)) { Write-Output "FAIL missing project: $csproj"; $fail++; continue }
  $xml = [xml](Get-Content $csproj)
  $pkg = $xml.Project.PropertyGroup.PackageId
  $packable = $xml.Project.PropertyGroup.IsPackable
  if ($packable -eq 'true') {
    if ($pkg -ne $id) { Write-Output "FAIL PackageId '$pkg' != '$id' in $csproj"; $fail++ }
    else { Write-Output "ok $id (PackageId=$pkg, packable)" }
  } else {
    Write-Output "ok $id (not packable; AssemblyName defaults to project file name)"
  }
}

Write-Output '== negative identity: residual old-identity tokens in migrated scope =='
$roots = @('src', 'tests', 'samples', 'experiments', 'mutation', '.github', '.config')
$files = @()
foreach ($r in $roots) { $files += Get-ChildItem -Recurse -File -Force -Path $r | Where-Object { $_.FullName -notmatch '\\obj\\|\\bin\\' } }
foreach ($f in @('AGENTS.md', 'Pilandok.slnx', 'Directory.Build.props')) { $files += Get-Item -Force $f }
$files = @($files | Group-Object -Property FullName | ForEach-Object { $_.Group | Select-Object -First 1 })
$pattern = 'Penghou\.(Qingniao|Guihua)|penghou\.(qingniao|guihua)|components[\\/]guihua'
$residual = @()
foreach ($f in $files) {
  if (([IO.File]::ReadAllText($f.FullName)) -match $pattern) { $residual += $f.FullName.Substring($PWD.Path.Length + 1) }
}
Write-Output ("scanned files: " + $files.Count)
Write-Output ("residual old-identity files: " + $residual.Count)
foreach ($r in $residual) { Write-Output ("RESIDUAL: " + $r); $fail++ }

Write-Output '== path check: no old-identity directories anywhere in tracked scope =='
$badPaths = @()
Get-ChildItem -Recurse -Force | Where-Object { $_.FullName -match '\\obj\\|\\bin\\|\\\.git\\|\\release\\|\\docs\\|\\integration\\|\\architecture\\|\\security\\' } | Out-Null
$all = Get-ChildItem -Recurse -Force -Directory | Where-Object { $_.FullName -notmatch '\\\.git\\|\\obj\\|\\bin\\|\\release\\|\\docs\\|\\integration\\|\\architecture\\|\\security\\' }
foreach ($d in $all) {
  if ($d.Name -match 'Penghou\.(Qingniao|Guihua)|^guihua$') { $badPaths += $d.FullName.Substring($PWD.Path.Length + 1) }
}
Write-Output ("old-identity directories: " + $badPaths.Count)
foreach ($p in $badPaths) { Write-Output ("BADDIR: " + $p); $fail++ }

if ($fail -eq 0) { Write-Output 'RESULT: PASS' } else { Write-Output ("RESULT: FAIL ($fail)") }
exit $(if ($fail -eq 0) { 0 } else { 1 })
