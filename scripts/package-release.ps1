# Builds the release zip, dist\EmilyIsAwayHub.zip (no test tools in it):
#   BepInEx/plugins/EmilyIsAwayHub/...                  goes into every Emily is Away game
#   EmilyOnline/BepInEx/plugins/EmilyIsAwayHub/...      the same, for Emily Online (inside Emily is Away Too)
#   For Emily is Away only/BepInEx/config/BepInEx.cfg   the BepInEx setting the first game needs to load mods
#   EmilyIsAwayHub-README.md, EmilyIsAwayHub-CHANGELOG.md
# Usage (from the repo root):
#   powershell -ExecutionPolicy Bypass -File scripts\package-release.ps1
# Each game part compiles against its own game's files: by default the copies in
# ..\EmilyIsAwayHub_TestGames (tools\setup-test-games.ps1); point at other folders with
#   -TestGames "C:\Program Files (x86)\Steam\steamapps\common"
# The hub and the Emily is Away part also need lib\unity-4.6 (see DEVELOPING.md).
param(
    [string]$TestGames
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$out = Join-Path $root "bin\EmilyIsAwayHub"
if (Test-Path $out) { Remove-Item $out -Recurse -Force }

$props = @("-p:DevTools=false")
if ($TestGames) { $props += "-p:TestGames=$TestGames" }
dotnet build EmilyIsAwayHub.sln -c Release @props
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

$expected = @(
    "EmilyIsAwayHub.dll",
    "prism.dll",
    "Prism\LICENSE",
    "Prism\NOTICE",
    "Games\EmilyIsAwayHub.EmilyIsAway.dll",
    "Games\EmilyIsAwayHub.EmilyIsAwayToo.dll",
    "Games\EmilyIsAwayHub.EmilyOnline.dll",
    "Games\EmilyIsAwayHub.EmilyIsAway3.dll"
)
foreach ($file in $expected) {
    if (-not (Test-Path (Join-Path $out $file))) { throw "Missing release file: $file" }
}

$dist = Join-Path $root "dist"
New-Item -ItemType Directory -Path $dist -Force | Out-Null
$zip = Join-Path $dist "EmilyIsAwayHub.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }

# Entries use forward slashes (Windows PowerShell's ZipFile writes backslashes).
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::Open($zip, [System.IO.Compression.ZipArchiveMode]::Create)
function Add-Entry([string]$file, [string]$name) {
    [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $file, $name) | Out-Null
}
try {
    $files = Get-ChildItem $out -Recurse -File | Where-Object { $_.Extension -ne ".pdb" -and $_.Name -notlike "*.deps.json" }
    foreach ($prefix in "BepInEx/plugins/EmilyIsAwayHub/", "EmilyOnline/BepInEx/plugins/EmilyIsAwayHub/") {
        foreach ($f in $files) { Add-Entry $f.FullName ($prefix + $f.FullName.Substring($out.Length + 1).Replace([char]92, [char]47)) }
    }
    Add-Entry (Join-Path $root "game\BepInEx.cfg") "For Emily is Away only/BepInEx/config/BepInEx.cfg"
    Add-Entry (Join-Path $root "README.md") "EmilyIsAwayHub-README.md"
    Add-Entry (Join-Path $root "CHANGELOG.md") "EmilyIsAwayHub-CHANGELOG.md"
} finally {
    $archive.Dispose()
}
Write-Host "Built: $zip"
