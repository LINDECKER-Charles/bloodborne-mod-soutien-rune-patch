<#
.SYNOPSIS
    New-ReleaseArchive: zips a staged folder, once it holds exactly the expected files, and writes its SHA-256 next to
    the zip. Get-ToolArchiveName and Get-ReadyArchiveName: the names of the two assets of a GitHub release, the tool
    (built by CI) and the mod ready to use (built by ready.ps1, also the "ready" file of release/nexus.json).
    Dot-sourced by package.ps1 and ready.ps1.
#>

function Get-ToolArchiveName {
    param([Parameter(Mandatory)] [string] $Version)
    "bb-guidance-rune-fix-$Version-win-x64.zip"
}

function Get-ReadyArchiveName {
    param([Parameter(Mandatory)] [string] $Version)
    $declaration = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'nexus.json') -Raw | ConvertFrom-Json
    $declaration.files.ready.archiveName.Replace('{version}', $Version)
}

function New-ReleaseArchive {
    [CmdletBinding()]
    param(
        # Full path of the staged folder: it becomes the archive's top folder.
        [Parameter(Mandatory)] [string] $Stage,
        [Parameter(Mandatory)] [string] $Zip,
        # Every file the archive must hold, relative to the stage, with '/' separators.
        [Parameter(Mandatory)] [string[]] $Expected
    )

    $actual = Get-ChildItem -LiteralPath $Stage -Recurse -File |
        ForEach-Object { $_.FullName.Substring($Stage.Length + 1).Replace('\', '/') } |
        Sort-Object
    $unexpected = @($actual | Where-Object { $Expected -notcontains $_ })
    $missing = @($Expected | Where-Object { $actual -notcontains $_ })
    if ($unexpected.Count -gt 0 -or $missing.Count -gt 0) {
        throw "Contenu de release inattendu. En trop : $($unexpected -join ', '). Manquant : $($missing -join ', ')."
    }

    if (Test-Path -LiteralPath $Zip) { Remove-Item -LiteralPath $Zip -Force }
    # Entries named by hand, with '/': under Windows PowerShell 5.1 (.NET Framework), Compress-Archive and
    # ZipFile.CreateFromDirectory write '\' separators, which other unzippers mishandle and Nexus Mods cannot preview.
    Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
    $top = Split-Path -Leaf $Stage
    $archive = [System.IO.Compression.ZipFile]::Open($Zip, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($relative in $actual) {
            [void][System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
                $archive, (Join-Path $Stage $relative), "$top/$relative", [System.IO.Compression.CompressionLevel]::Optimal)
        }
    }
    finally {
        $archive.Dispose()
    }

    $hash = (Get-FileHash -LiteralPath $Zip -Algorithm SHA256).Hash.ToLowerInvariant()
    # LF, as sha256sum writes it: with Set-Content's CRLF, `sha256sum -c` looks for a file name ending in CR.
    [System.IO.File]::WriteAllText("$Zip.sha256", "$hash  $(Split-Path -Leaf $Zip)`n", [System.Text.Encoding]::ASCII)
    $Zip
}
