<#
.SYNOPSIS
    Writes the CHANGELOG.md section of a version (its body, without the heading) to a file: the notes of its GitHub
    release.

.DESCRIPTION
    Fails when CHANGELOG.md has no section for the version, or an empty one: no version is published without notes.
    CI runs it on every build, so a pull request that sets a new <Version> without its section fails before main.

.PARAMETER Version
    The version, as in Directory.Build.props.

.PARAMETER Path
    The file to write.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Version,
    [Parameter(Mandatory)] [string] $Path
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$changelog = Get-Content -LiteralPath (Join-Path (Split-Path -Parent $PSScriptRoot) 'CHANGELOG.md') -Raw -Encoding utf8
$section = [regex]::Match($changelog, "(?ms)^## \[$([regex]::Escape($Version))\][^\n]*\n(.*?)(?=^## |\z)")
$notes = if ($section.Success) { $section.Groups[1].Value.Trim() } else { '' }
if (-not $notes) {
    throw "CHANGELOG.md n'a pas de section [$Version] : l'ajouter avant de publier cette version."
}

Set-Content -LiteralPath $Path -Value $notes -Encoding utf8
Write-Output $Path
