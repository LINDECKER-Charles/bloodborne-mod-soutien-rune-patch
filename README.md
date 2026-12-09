<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Guidance Rune Fix</h1>

<p align="center">
  <i>A Bloodborne mod for <b>bbport</b> and <b>shadPS4</b> — by <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><b>English</b> · <a href="README.fr.md">Français</a></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest"><img src="https://img.shields.io/github/v/release/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch?color=8a0303&labelColor=131718" alt="Latest release"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/runs%20on-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Runs on bbport and shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-dbd9d5?labelColor=131718" alt="License: MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Guidance Rune Fix — the Carrion Crow of the Research Hall drops Guidance (1) once per save" width="100%"></p>

<p align="center">
  The Carrion Crow of the Research Hall drops Guidance (1) once per save.<br>
  <b>On later playthroughs, a Great One's Wisdom instead.</b>
</p>

<p align="center"><img src="docs/images/how-it-works.png" alt="New Game: the crow drops Guidance (1); New Game+ without the mod: the same rune again; New Game+ with the mod: a Great One's Wisdom" width="100%"></p>

In the game, the Carrion Crow of the Research Hall drops the Caryll rune Guidance (1) on every playthrough, even when
you already got it: its loot is tied to a flag that New Game+ clears. Elsewhere the game turns a rune already obtained
into insight (Ludwig's Guidance (2) becomes a Madman's Knowledge). With the mod, the crow drops Guidance (1) **the first
time** you kill it in a save, as in the game; on **every later playthrough** it drops **a Great One's Wisdom** in its
place, picked up like the rune. Already got the rune before installing the mod? **Equip it** before killing the crow:
it drops the Wisdom right away.

It changes one row of the game's params (the crow's loot, which gains the Wisdom) and adds one event to the Research
Hall, so it stays active online under bbport. The tool ships it as a
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) package: merged with
your other bbmod mods into `zz-bbmod`, on top of the files the game loads, instead of replacing them.

> Seen in game under bbport: the rune on the first kill, the Wisdom on a later playthrough. The other in-game checks
> are listed in the [technical sheet](docs/TECHNICAL.md#checked-in-game-seen-by-the-player).

## Install

<p align="center"><img src="docs/images/install.png" alt="Two ways to install: ready to use from GitHub or Nexus Mods, or with the tool from GitHub" width="100%"></p>

Requires **bbport** or **shadPS4** and Bloodborne PS4 (CUSA03173, patch 1.09). Pick **one target per game**: bbport
also loads shadPS4's `<game>-mods` folder. Two ways:

### 1. Ready to use, from GitHub or Nexus Mods

The mod already built for patch 1.09: `bb-guidance-rune-fix-<version>-ready-1.09.zip` from the
[latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest), or the same
file on Nexus Mods. It is a plain archive, no executable: the Research Hall's event file and the game's param file,
with the mod's changes. **The two files go together.**

- **bbport**: extract it into bbport's `mods` folder so that you get `mods\GuidanceRuneFix\dvdroot_ps4`, then restart
  the game: bbport enables the new folder by itself.
- **shadPS4**: copy `GuidanceRuneFix\dvdroot_ps4` into `<game>-mods` so that you get `<game>-mods\dvdroot_ps4`, the
  folder next to the game folder (for `D:\Games\CUSA03173`: `D:\Games\CUSA03173-mods`), then restart the game.

It replaces the game's whole param file: another ready-to-use mod that replaces `gameparam.parambnd.dcx` too (or the
Research Hall's events) overrides it, or is overridden. With such mods, take the tool.

### 2. With the tool, from GitHub

The tool builds the mod from **your own dump** and merges it with your other
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) mods into
`zz-bbmod`, on top of the files the game loads. Windows only.

1. **Extract** `bb-guidance-rune-fix-<version>-win-x64.zip` from the
   [latest release](https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest) anywhere —
   **not** into bbport's `mods` folder.
2. **Close the game**, then **double-click** the script for your target; it shows the folders it uses.
   - **bbport**: `install-bbport.cmd`. It finds bbport above the game its launcher plays; otherwise, drop your bbport
     folder (the one holding `Bloodborne.exe`) onto the script.
   - **shadPS4**: drop the game folder shadPS4 runs (the one holding `eboot.bin`) onto `install-shadps4.cmd`.
3. **Start the game.** Under bbport, keep `zz-bbmod` last in "Mods & patches".

The tool refuses to install over the ready-to-use file: remove that one first. See the
[command line](docs/TECHNICAL.md#command-line) for every option.

> Windows may warn about an unknown publisher: the executable is not code-signed. It is built from this repository by
> GitHub Actions and never connects to the internet. Other systems:
> [build from source](docs/TECHNICAL.md#development). To check the download:
> [verify a release](SECURITY.md#verify-a-release).

## Uninstall

- **Ready to use**: delete `mods\GuidanceRuneFix` (bbport), or the two files you copied into `<game>-mods\dvdroot_ps4`
  (shadPS4), then restart the game.
- **With the tool**: close the game, then double-click `uninstall-bbport.cmd` or `uninstall-shadps4.cmd` (or run
  `bb-guidance-rune-fix uninstall bbport|shadps4`): the mod is removed and your other bbmod mods merged again.
  `status-bbport.cmd` / `status-shadps4.cmd` show what the merge holds.

The game's behaviour comes back and your save stays valid.

## Good to know

<table>
  <tr>
    <td width="50%" valign="top"><b>An earlier playthrough</b><br>A Guidance (1) taken on an earlier playthrough
    without the mod leaves no trace the mod can read, unless you wear it: equipped before you kill the crow, it gets you
    the Wisdom. Not equipped, the crow drops the rune one last time, then the mod remembers it. One taken in the
    current playthrough before the mod is remembered.</td>
    <td width="50%" valign="top"><b>Online</b><br>Only local game files change, nothing is sent to the server. No
    executable patch. In co-op, the crow's loot goes to the host, as in the game.</td>
  </tr>
  <tr>
    <td valign="top"><b>Other mods</b><br>With the tool, bbmod mods are merged together into <code>zz-bbmod</code>.
    A mod that replaces the same files outside bbmod can override it: keep <code>zz-bbmod</code> last.</td>
    <td valign="top"><b>Game files</b><br>None in this repository: the tool builds the mod from your own dump, and
    refuses to write anything if your game differs from what it expects. The ready-to-use file is built the same way,
    from patch 1.09.</td>
  </tr>
</table>

## Technical sheet

How it works, its safety checks and limits, the in-game checks, the command line and development:
**[docs/TECHNICAL.md](docs/TECHNICAL.md)**.

---

<sub>Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment.
Bloodborne is a trademark of Sony Interactive Entertainment. Code under the [MIT license](LICENSE). The illustrations
show game imagery © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, and the Bloodborne
Legendary Run logo belongs to its project: neither is covered by the MIT license
([credits](docs/images/CREDITS.md)).</sub>
