$ErrorActionPreference = "Stop"
$coreDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $coreDir
$unityPlugins = Join-Path $repoRoot "unity\Assets\Plugins\ThimbleAcres"

Write-Host "Building core (netstandard2.1, Release)..."
dotnet publish (Join-Path $coreDir "ThimbleAcres.City\ThimbleAcres.City.csproj") -f netstandard2.1 -c Release --nologo

$pubDir = Join-Path $coreDir "ThimbleAcres.City\bin\Release\netstandard2.1\publish"
New-Item -ItemType Directory -Force -Path $unityPlugins | Out-Null
Get-ChildItem $unityPlugins -Filter "*.dll" | Remove-Item -Force
Copy-Item (Join-Path $pubDir "*.dll") $unityPlugins -Force
Remove-Item (Join-Path $unityPlugins ".gitkeep") -ErrorAction SilentlyContinue

Write-Host "Synced DLLs to ${unityPlugins}:"
Get-ChildItem $unityPlugins -Filter "*.dll" | Select-Object Name, Length | Format-Table -AutoSize
