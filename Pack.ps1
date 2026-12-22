$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
dotnet build BRCF.sln -c Release
if ($LASTEXITCODE) {throw 'Build failed'}
dotnet run --project Tests -c Release --no-build
if ($LASTEXITCODE) {throw 'Tests failed'}
Copy-Item Plugin/bin/Release/net48/BusinessRuleConflictFinder.dll . -Force
nuget pack BusinessRuleConflictFinder.nuspec
if ($LASTEXITCODE) {throw 'Packaging failed'}
