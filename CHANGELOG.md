# Changelog

All notable changes to this project. Format: [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versions follow
[Semantic Versioning](https://semver.org/).

## [1.0.0] - 2026-12-09

First public release.

### Fixed

- The Carrion Crow of the Research Hall drops Guidance (1) once per save. On later playthroughs (NG+), it drops a Great
  One's Wisdom in its place, picked up like the rune, the way the game already turns a repeat of Ludwig's Guidance into
  insight. A rune taken in the current playthrough before the mod is remembered. One taken on an earlier playthrough
  before the mod counts when it is equipped before the crow dies: the crow then drops the Wisdom.

### Added

- `bb-guidance-rune-fix` command-line tool: `install`, `uninstall` and `status` for bbport and shadPS4, through the
  bbmod merger, and `build`.
- The game is checked before anything is written: another version, or changed params or events, are refused.
- Self-contained Windows archive with double-click scripts (`install-bbport.cmd`, `install-shadps4.cmd`…).
- Ready-to-use file for patch 1.09 (`bb-guidance-rune-fix-1.0.0-ready-1.09.zip`, no executable): the Research Hall's
  event file and the game's param file, to extract into bbport's `mods` folder or copy into shadPS4's `<game>-mods`,
  on the GitHub release and on Nexus Mods.
