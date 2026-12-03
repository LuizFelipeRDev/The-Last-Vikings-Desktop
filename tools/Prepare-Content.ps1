[CmdletBinding()]
param(
    [string]$ApkPath = (Join-Path $PSScriptRoot '..\The+Last+Vikings_1.4.0_APKPure.apk'),
    [string]$Destination = (Join-Path $PSScriptRoot '..\extracted')
)

$ErrorActionPreference = 'Stop'

$apk = (Resolve-Path -LiteralPath $ApkPath).Path
$dest = [IO.Path]::GetFullPath($Destination)
$content = Join-Path $dest 'assets\Content'

if (!(Test-Path -LiteralPath $content)) {
    Write-Host "Extracting assets/Content from $apk ..."
    Add-Type -AssemblyName System.IO.Compression.FileSystem

    $zip = [IO.Compression.ZipFile]::OpenRead($apk)
    try {
        foreach ($entry in $zip.Entries) {
            if (!$entry.FullName.StartsWith('assets/Content/')) { continue }
            if ([string]::IsNullOrEmpty($entry.Name)) { continue }

            $target = Join-Path $dest ($entry.FullName -replace '/', '\')
            New-Item -ItemType Directory -Force -Path (Split-Path -Parent $target) | Out-Null
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $target, $true)
        }
    }
    finally {
        $zip.Dispose()
    }
}
else {
    Write-Host "Content already extracted at $content"
}

# MonoGame DesktopGL's Song implementation only streams Ogg Vorbis.
# The Android APK ships MP3 tracks, so generate .ogg siblings for the port.
$music = Join-Path $content 'Music'
$ffmpeg = Get-Command ffmpeg -ErrorAction SilentlyContinue

if ($ffmpeg) {
    Get-ChildItem -LiteralPath $music -Filter '*.mp3' -File | ForEach-Object {
        $ogg = [IO.Path]::ChangeExtension($_.FullName, '.ogg')
        $needsConversion =
            !(Test-Path -LiteralPath $ogg) -or
            ((Get-Item -LiteralPath $ogg).LastWriteTimeUtc -lt $_.LastWriteTimeUtc)

        if ($needsConversion) {
            Write-Host "Converting $($_.Name) -> OGG"
            & $ffmpeg.Source -hide_banner -loglevel error -y `
                -i $_.FullName -c:a libvorbis -q:a 5 $ogg
            if ($LASTEXITCODE -ne 0) {
                throw "ffmpeg failed while converting $($_.Name)"
            }
        }
    }
}
else {
    Write-Warning 'ffmpeg was not found. Music will be silent until ffmpeg is installed and this script is rerun.'
}

Write-Host "Content ready at $content"
