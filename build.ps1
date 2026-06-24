# build.ps1 - Build and deploy LongerDays mod for Wylde Flowers
param(
    [string]$GamePath = "F:\SteamLibrary\steamapps\common\Wylde Flowers",
    [string]$Configuration = "Release"
)

Write-Host "=== LongerDays Mod Build ===" -ForegroundColor Cyan
Write-Host "Game Path : $GamePath"
Write-Host "Config    : $Configuration"
Write-Host ""

# Validate game path
if (-not (Test-Path $GamePath)) {
    Write-Error "Game path not found: $GamePath"
    exit 1
}

# Build
Write-Host "Building..." -ForegroundColor Yellow
dotnet build "$PSScriptRoot\LongerDays.csproj" `
    -c $Configuration `
    /p:GamePath="$GamePath" `
    --nologo

if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed!"
    exit 1
}

Write-Host ""
Write-Host "Build successful!" -ForegroundColor Green
Write-Host "DLL deployed to: $GamePath\Mods\LongerDays.dll"
Write-Host ""
Write-Host "Edit day length in:"
Write-Host "  $GamePath\UserData\MelonPreferences.cfg"
Write-Host "  [LongerDays] -> DayLengthMultiplier"
