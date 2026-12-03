[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$content = Join-Path $root 'extracted\assets\Content'

if (!(Test-Path -LiteralPath $content)) {
    & (Join-Path $PSScriptRoot 'Prepare-Content.ps1')
}

& (Join-Path $PSScriptRoot 'Build.ps1') -Configuration $Configuration
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$exe = Join-Path $root "src\TinyNiceVikings\bin\$Configuration\net8.0\TinyNiceVikings.exe"
if (!(Test-Path -LiteralPath $exe)) {
    throw "Game executable not found at $exe"
}

Push-Location (Split-Path -Parent $exe)
try {
    & $exe
}
finally {
    Pop-Location
}
