<#
.SYNOPSIS
    Builds the ready-to-use archive of a released version: the fix merged by that release's own tool into the two
    files of Bloodborne 1.09 it changes (the Research Hall's events and the game's params), alone, zipped as
    artifacts/bb-guidance-rune-fix-<version>-ready-1.09.zip.

.DESCRIPTION
    Runs on the maintainer's PC once CI has published the GitHub release v<version>: CI has no game files, by design.
    The tool is the release asset, checked against its build provenance attestation. The game is only read: the files
    the tool reads are copied into a scratch game folder, where the tool installs the fix for shadPS4 (the bbmod merge
    on the game alone). Neither the dump nor its -mods folder, which bbport loads too, is ever written.

    The tool's game check reads every event file and the params: all event files, gameparam and paramdef are copied.
    The merge's bases (the Research Hall's events, gameparam and paramdef) must be the files of the dump whose SHA-256
    release/ready/sources-1.09.json lists: another patch, or a file already modded, is refused. Its outputs must be the
    two files the fix changes, nothing else. The merge record (bbmod/merge.json) stays out of the archive: it names the
    maintainer's folders, and the tool does not take an install it did not write.

    The archive carries modified FromSoftware files, never in git. It goes to the GitHub release v<version> beside the
    tool (-Upload), and from there, byte for byte the same, to the Nexus Mods page, whose only file it is ("ready" in
    release/nexus.json), since Nexus Mods takes no executable: -Upload starts the workflow nexus.yml, which sends it.
    It is not attested itself: its SHA-256 goes with it. It holds the mod folder as bbport loads it and an English and
    French README. Its two files go together: the README says so.

.PARAMETER Version
    A version already published on GitHub (tag v<version>).

.PARAMETER Game
    The dumped game folder, holding dvdroot_ps4: CUSA03173 at patch 1.09.

.PARAMETER Upload
    Adds the archive and its SHA-256 to the GitHub release v<version>, then starts the workflow nexus.yml on main, which
    sends them to Nexus Mods. A published asset is never replaced: when the release already carries the archive, the
    script stops before building anything.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $Version,
    [Parameter(Mandatory)] [string] $Game,
    [switch] $Upload
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'archive.ps1')

$modFolder = 'GuidanceRuneFix'
$dataFolder = 'dvdroot_ps4'
$toolName = 'bb-guidance-rune-fix'
# The files the fix changes: the archive holds them and nothing else of the game.
$changed = @('event/m35_00_00_00.emevd.dcx', 'param/gameparam/gameparam.parambnd.dcx')

if ($Version -notmatch '^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-[0-9A-Za-z.-]+)?$') {
    throw "Version attendue sous la forme X.Y.Z : $Version."
}
$Game = (Resolve-Path -LiteralPath $Game).Path.TrimEnd('\', '/')
if ((Split-Path -Leaf $Game) -eq $dataFolder) { $Game = Split-Path -Parent $Game }
if (-not (Test-Path -LiteralPath (Join-Path $Game $dataFolder) -PathType Container)) {
    throw "Pas de dossier $dataFolder dans $Game : indiquer le dossier du jeu dumpé."
}
# As the tool reads a game (GameInstall): <game>-UPDATE, else <game>-patch, wins over the base game.
$update = @("$Game-UPDATE", "$Game-patch") | Where-Object { Test-Path -LiteralPath $_ -PathType Container } | Select-Object -First 1
$layers = @($update, $Game) | Where-Object { $_ }

$root = Split-Path -Parent $PSScriptRoot
$sources = (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'ready/sources-1.09.json') -Raw | ConvertFrom-Json).sources
$expected = @{}
foreach ($source in $sources.PSObject.Properties) { $expected[$source.Name] = $source.Value }
$listed = @($expected.Keys | Sort-Object)
$toolArchive = Get-ToolArchiveName -Version $Version
$readyArchive = Get-ReadyArchiveName -Version $Version
$artifacts = Join-Path $root 'artifacts'
$work = Join-Path $artifacts 'ready'
$zip = Join-Path $artifacts $readyArchive

$repo = (& gh repo view --json nameWithOwner --jq .nameWithOwner | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or -not $repo) { throw 'Dépôt GitHub introuvable (gh repo view).' }
if ($Upload) {
    $assets = @(& gh release view "v$Version" --repo $repo --json assets --jq '.assets[].name')
    if ($LASTEXITCODE -ne 0) { throw "Release v$Version introuvable : la CI l'a-t-elle publiée ?" }
    if ($assets -contains $readyArchive) {
        throw "La release v$Version porte déjà $readyArchive : un fichier publié n'est jamais remplacé."
    }
}

if (Test-Path -LiteralPath $work) { Remove-Item -LiteralPath $work -Recurse -Force }
New-Item -ItemType Directory -Path $work | Out-Null
& gh release download "v$Version" --repo $repo --pattern $toolArchive --dir $work
if ($LASTEXITCODE -ne 0) { throw "$toolArchive introuvable dans la release v$Version : la CI l'a-t-elle publiée ?" }
$downloaded = Join-Path $work $toolArchive
& gh attestation verify $downloaded --repo $repo
if ($LASTEXITCODE -ne 0) { throw "Attestation de $toolArchive refusée." }
Expand-Archive -LiteralPath $downloaded -DestinationPath (Join-Path $work 'tool')
$tool = Join-Path $work "tool/$toolName"

# The scratch game: every file the tool reads, the update winning over the base game as the tool reads them.
$read = @($listed) + @($layers | ForEach-Object { Join-Path $_ "$dataFolder/event" } |
        Where-Object { Test-Path -LiteralPath $_ -PathType Container } |
        ForEach-Object { Get-ChildItem -LiteralPath $_ -Filter '*.emevd.dcx' -File } |
        ForEach-Object { "event/$($_.Name)" }) | Sort-Object -Unique
$scratch = Join-Path $work 'game/CUSA03173'
foreach ($path in $read) {
    $relative = Join-Path $dataFolder $path
    $file = $layers | ForEach-Object { Join-Path $_ $relative } |
        Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
    if (-not $file) { throw "$path introuvable dans $Game." }
    if ($expected.ContainsKey($path)) {
        $hash = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($hash -ne $expected[$path]) {
            throw "Source refusée : $file n'est pas le fichier 1.09 attendu (SHA-256 $hash)."
        }
    }
    $copy = Join-Path $scratch $relative
    New-Item -ItemType Directory -Path (Split-Path -Parent $copy) -Force | Out-Null
    Copy-Item -LiteralPath $file -Destination $copy
}

# Run from the tool's folder: no local.settings.json of the repository or of the maintainer applies.
Push-Location -LiteralPath $tool
try {
    & (Join-Path $tool "$toolName.exe") install shadps4 --game $scratch
    if ($LASTEXITCODE -ne 0) { throw "$toolName install shadps4 a échoué (code $LASTEXITCODE)." }
}
finally {
    Pop-Location
}

$merge = "$scratch-mods"
$record = Get-Content -LiteralPath (Join-Path $merge 'bbmod/merge.json') -Raw -Encoding utf8 | ConvertFrom-Json
$bases = @($record.bases | Sort-Object path)
if (Compare-Object $listed @($bases | ForEach-Object { $_.path })) {
    throw "La fusion ne repose pas sur les fichiers de sources-1.09.json : $(@($bases | ForEach-Object { $_.path }) -join ', ')."
}
foreach ($base in $bases) {
    if ($base.sha256 -ne $expected[$base.path]) { throw "Base refusée : $($base.path) (SHA-256 $($base.sha256))." }
}
$outputs = @($record.outputs)
$merged = @(Get-ChildItem -LiteralPath (Join-Path $merge $dataFolder) -Recurse -File |
        ForEach-Object { $_.FullName.Substring((Join-Path $merge $dataFolder).Length + 1).Replace('\', '/') } | Sort-Object)
if (Compare-Object ($changed | Sort-Object) $merged) { throw "Fichiers fusionnés inattendus : $($merged -join ', ')." }
if (Compare-Object ($changed | Sort-Object) @($outputs | ForEach-Object { $_.path } | Sort-Object)) {
    throw "Le relevé de fusion ne porte pas sur les fichiers attendus : $(@($outputs | ForEach-Object { $_.path }) -join ', ')."
}

$stage = Join-Path $work $modFolder
foreach ($output in $outputs) {
    $file = Join-Path $merge "$dataFolder/$($output.path)"
    if ((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash.ToLowerInvariant() -ne $output.sha256) {
        throw "$file ne correspond pas au relevé de fusion."
    }
    $copy = Join-Path $stage "$dataFolder/$($output.path)"
    New-Item -ItemType Directory -Path (Split-Path -Parent $copy) -Force | Out-Null
    Copy-Item -LiteralPath $file -Destination $copy
}
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'ready/README.txt') -Destination $stage

$content = @($changed | ForEach-Object { "$dataFolder/$_" }) + 'README.txt'
$archive = New-ReleaseArchive -Stage $stage -Zip $zip -Expected $content
Remove-Item -LiteralPath $work -Recurse -Force
Write-Output "Archive prête : $archive"
if ($Upload) {
    & gh release upload "v$Version" $archive "$archive.sha256" --repo $repo
    if ($LASTEXITCODE -ne 0) { throw "Envoi de $readyArchive sur la release v$Version refusé (code $LASTEXITCODE)." }
    Write-Output "Release GitHub v$Version : $readyArchive et son SHA-256 ajoutés."
    & gh workflow run nexus.yml --repo $repo --ref main -f "version=$Version"
    if ($LASTEXITCODE -ne 0) { throw "Envoi sur Nexus Mods non lancé : gh workflow run nexus.yml --ref main -f version=$Version." }
    Write-Output "Nexus Mods : envoi lancé (gh run list --repo $repo --workflow nexus.yml)."
}
else {
    Write-Output "Release GitHub : gh release upload v$Version `"$archive`" `"$archive.sha256`" --repo $repo"
    Write-Output "Nexus Mods : une fois l'archive sur la release, gh workflow run nexus.yml --repo $repo --ref main -f version=$Version"
}
