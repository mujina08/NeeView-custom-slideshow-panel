[CmdletBinding()]
param(
    [string]$OutputDir = (Join-Path $PSScriptRoot "artifacts\NeeView-custom-slideshow-panel"),
    [switch]$FrameworkDependent,
    [switch]$Zip
)

$ErrorActionPreference = "Stop"

function Invoke-DotNet {
    param([string[]]$Arguments)

    Write-Host "> dotnet $($Arguments -join ' ')" -ForegroundColor Cyan
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet command failed with exit code $LASTEXITCODE."
    }
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw ".NET 10 SDK was not found. Install the .NET 10 SDK or Visual Studio 2026 with the .NET desktop development workload."
}

$outputFullPath = [System.IO.Path]::GetFullPath($OutputDir)
$artifactsRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot "artifacts"))

if (Test-Path -LiteralPath $outputFullPath) {
    if (-not $outputFullPath.StartsWith($artifactsRoot + [System.IO.Path]::DirectorySeparatorChar, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "Output directory already exists outside the artifacts folder: $outputFullPath"
    }

    Remove-Item -LiteralPath $outputFullPath -Recurse -Force
}

New-Item -ItemType Directory -Path $outputFullPath -Force | Out-Null

$mainProject = Join-Path $PSScriptRoot "NeeView\NeeView.csproj"
$mainArguments = @(
    "publish", $mainProject,
    "-c", "Release",
    "-p:PublishProfile=FolderProfile-x64.pubxml",
    "-o", $outputFullPath
)
if (-not $FrameworkDependent) {
    $mainArguments += "-p:SelfContained=true"
}
Invoke-DotNet $mainArguments

$susieProject = Join-Path $PSScriptRoot "NeeView.Susie.Server\NeeView.Susie.Server.csproj"
$susieOutput = Join-Path $outputFullPath "Libraries\Susie"
Invoke-DotNet @(
    "publish", $susieProject,
    "-c", "Release",
    "-p:PublishProfile=FolderProfile-x86.pubxml",
    "-o", $susieOutput
)

$settingsPath = Join-Path $outputFullPath "NeeView.settings.json"
$settings = Get-Content -LiteralPath $settingsPath -Raw -Encoding UTF8 | ConvertFrom-Json
$settings.PackageType = "Zip"
$settings.Revision = "custom-slideshow-panel"
$settings.SelfContained = -not $FrameworkDependent
$settings.UseLocalApplicationData = $false
$settings.Watermark = $false
$settings | ConvertTo-Json | Set-Content -LiteralPath $settingsPath -Encoding UTF8

$customReadme = Join-Path $PSScriptRoot "CUSTOM_SLIDESHOW_PANEL.md"
if (Test-Path -LiteralPath $customReadme) {
    Copy-Item -LiteralPath $customReadme -Destination $outputFullPath
}

Write-Host ""
Write-Host "Custom NeeView was created:" -ForegroundColor Green
Write-Host $outputFullPath

if ($Zip) {
    $zipPath = "$outputFullPath.zip"
    if (Test-Path -LiteralPath $zipPath) {
        Remove-Item -LiteralPath $zipPath -Force
    }
    Compress-Archive -Path (Join-Path $outputFullPath "*") -DestinationPath $zipPath
    Write-Host "ZIP package:" -ForegroundColor Green
    Write-Host $zipPath
}
