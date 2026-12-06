<#
.SYNOPSIS
    Builds the release archive: bb-guidance-rune-fix as a self-contained Windows executable and its double-click
    scripts, zipped as artifacts/bb-guidance-rune-fix-<version>-win-x64.zip.

.DESCRIPTION
    The archive holds the tool only. It refuses to package any game file: the mod is built on the player's machine,
    from their own dump.
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'archive.ps1')

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'src/GuidanceRuneFix/GuidanceRuneFix.csproj'
$runtime = 'win-x64'

$version = (& dotnet msbuild $project -getProperty:Version -nologo | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or -not $version) { throw "Version introuvable dans $project." }

$artifacts = Join-Path $root 'artifacts'
$stage = Join-Path $artifacts 'bb-guidance-rune-fix'
$zip = Join-Path $artifacts (Get-ToolArchiveName -Version $version)
foreach ($path in $stage, $zip) {
    if (Test-Path $path) { Remove-Item -LiteralPath $path -Recurse -Force }
}

& dotnet publish $project -c Release -r $runtime --self-contained -nologo `
    -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o $stage
if ($LASTEXITCODE -ne 0) { throw "dotnet publish a échoué (code $LASTEXITCODE)." }

Copy-Item -LiteralPath (Join-Path $root 'local.settings.example.json'), (Join-Path $root 'LICENSE') -Destination $stage
Copy-Item -Path (Join-Path $PSScriptRoot 'files/*') -Destination $stage

$expected = @(
    'bb-guidance-rune-fix.exe', 'local.settings.example.json', 'LICENSE', 'README.txt',
    'install-bbport.cmd', 'status-bbport.cmd', 'uninstall-bbport.cmd',
    'install-shadps4.cmd', 'status-shadps4.cmd', 'uninstall-shadps4.cmd'
)
New-ReleaseArchive -Stage $stage -Zip $zip -Expected $expected
