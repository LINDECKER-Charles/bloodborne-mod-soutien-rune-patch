<#
.SYNOPSIS
    Renders every illustration of docs/images/src (*.html, 1920x1080) to docs/images/<name>.png with headless Edge or
    Chrome. Works offline: fonts and ornaments are in src/vendor. The game captures are not versioned: put them in
    src/captures first (list and sources in docs/images/CREDITS.md).
#>
[CmdletBinding()]
param(
    [string[]] $Name
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$browser = @(
    "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe",
    "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe",
    "$env:ProgramFiles\Google\Chrome\Application\chrome.exe"
) | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $browser) { throw 'Edge ou Chrome introuvable.' }

# powershell -File passes "a,b" as one string.
$Name = @($Name | ForEach-Object { $_ -split ',' } | Where-Object { $_ })
$source = Join-Path $PSScriptRoot 'src'
$captures = Join-Path $source 'captures'
if (-not (Get-ChildItem -LiteralPath $captures -File -Recurse -ErrorAction SilentlyContinue)) {
    throw "Captures du jeu absentes de $captures : voir docs/images/CREDITS.md."
}
$profile = Join-Path ([IO.Path]::GetTempPath()) "bb-guidance-rune-fix-render-$PID"
try {
    $pages = Get-ChildItem -LiteralPath $source -Filter '*.html' |
        Where-Object { $Name.Count -eq 0 -or $Name -contains $_.BaseName }
    # A missing capture renders as a blank area without any error: check every one a page or a style sheet names first.
    $missing = foreach ($file in @($pages) + @(Get-ChildItem -LiteralPath $source -Filter '*.css')) {
        [regex]::Matches((Get-Content -LiteralPath $file.FullName -Raw), 'captures/[^"'')\s]+') |
            ForEach-Object { $_.Value } | Sort-Object -Unique |
            Where-Object { -not (Test-Path -LiteralPath (Join-Path $source $_)) } |
            ForEach-Object { "$($file.Name): $_" }
    }
    if ($missing) { throw "Captures manquantes (voir docs/images/CREDITS.md) :`n$($missing -join "`n")" }

    # Headless Edge sometimes paints only the top of the page: the rest keeps the bare page colour (--night, #131718),
    # which the vignette never leaves in the bottom-left corner of a finished plate.
    Add-Type -AssemblyName System.Drawing
    function Test-Painted([string] $Png) {
        $bitmap = [Drawing.Bitmap]::FromFile($Png)
        try { $c = $bitmap.GetPixel(4, $bitmap.Height - 4); -not ($c.R -eq 0x13 -and $c.G -eq 0x17 -and $c.B -eq 0x18) }
        finally { $bitmap.Dispose() }
    }

    foreach ($page in $pages) {
        $png = Join-Path $PSScriptRoot "$($page.BaseName).png"
        $uri = ([Uri] $page.FullName).AbsoluteUri
        $arguments = @(
            '--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', '--force-device-scale-factor=1',
            "--user-data-dir=$profile", '--window-size=1920,1080', '--virtual-time-budget=15000', '--allow-file-access-from-files',
            "--screenshot=$png", $uri
        )
        $attempt = 0
        do {
            $attempt++
            $process = Start-Process -FilePath $browser -ArgumentList $arguments -Wait -PassThru -WindowStyle Hidden
            if ($process.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $png)) { throw "Rendu de $($page.Name) échoué." }
        } until ((Test-Painted $png) -or $attempt -ge 3)
        if (-not (Test-Painted $png)) { throw "Rendu de $($page.Name) incomplet après $attempt essais." }
        Write-Output $png
    }
}
finally {
    if (Test-Path -LiteralPath $profile) { Remove-Item -LiteralPath $profile -Recurse -Force -ErrorAction SilentlyContinue }
}
