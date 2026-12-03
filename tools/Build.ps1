[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue

if (!$dotnet) {
    # SDK installed per-user by the project setup.
    $localDotnet = Join-Path $env:USERPROFILE '.dotnet\dotnet.exe'
    if (!(Test-Path -LiteralPath $localDotnet)) {
        throw 'The .NET SDK was not found. Install .NET 8 and try again.'
    }
    $dotnet = Get-Item -LiteralPath $localDotnet
}

& $dotnet.Source build (Join-Path $root 'src\TinyNiceVikings\TinyNiceVikings.csproj') -c $Configuration
exit $LASTEXITCODE
