# Contributing

Issues and pull requests are welcome: bug reports and ideas. Report a bug with the
[report template](https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/issues/new?template=bug_report.yml).

## Ground rules

- **No game files, ever.** Do not commit, attach or paste `.dcx`, `.bnd`, `.emevd`, `.param`, `.fmg` files or what
  the tool generates (the `guidance-rune-fix` package, the `zz-bbmod` merge). The repository contains only code; the
  mod is built on each player's machine from their own dump. The one exception is the ready-to-use file (no
  executable), built by the maintainer outside the repository (`release/ready.ps1`) and published on the GitHub
  release and on Nexus Mods (the only file of its page).
- Tests that need the game read it from `BB_GAME_DIR` or `local.settings.json` and are skipped without it, so CI
  never needs game files.
- The mod changes one param row (`ItemLotParam` 11703510: a flag of its own on the rune, and a Great One's Wisdom as
  a second item) and adds one event, through the
  [bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) merger: it never
  changes an event of the game. Its event writes only its flags 6730 and 6731 and the crow's lot flag 53508100, and
  gives no item: the rune and the Wisdom drop from the crow's loot (`CrowEventTests`). Each instruction it writes
  copies the layout of an instruction of the game (`EventCodeTests`).
- `GameCheck` refuses to build when the game differs from what the mod relies on: change it together with the mod.
- The design lives in [docs/SPEC.md](docs/SPEC.md) (in French): change it before departing from it.
- **Security issues are reported privately**, never in a public issue: see [SECURITY.md](SECURITY.md).

## Build and test

Requires the .NET 10 SDK or newer. The game formats and the bbmod standard are a git submodule
(`lib/bloodborne-formats`, repository [bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)):
clone with `--recurse-submodules`, or run `git submodule update --init` in an existing clone.

```sh
dotnet build BloodborneGuidanceRuneFix.slnx   # warnings are errors
dotnet test BloodborneGuidanceRuneFix.slnx
```

To run the tests against your own dump: `BB_GAME_DIR=<game folder> dotnet test BloodborneGuidanceRuneFix.slnx`.

`release/package.ps1` builds the Windows archive into `artifacts/`, as CI does on every push and pull request.

The Nexus Mods publisher (`release/nexus`) needs Python 3.13 and nothing else:

```sh
python -m unittest discover --start-directory release/tests --top-level-directory .
python -m release.nexus check --version <version>   # offline
```

## Commits

[Conventional Commits](https://www.conventionalcommits.org/): `type(scope): description`, one coherent change per
commit. The history is written in French; English is fine too. The scope names the area touched: `events`
(`src/GuidanceRuneFix/Events`, `ModIds.cs`), `package` (`src/GuidanceRuneFix/Packaging`), `deploy`
(`src/GuidanceRuneFix/Deployment`), `cli` (rest of `src/GuidanceRuneFix`), `release`, `docs`. Tests take the scope of
the code they test; CI and build files take none, and moving the `lib/bloodborne-formats` submodule is `build(deps)`.
Changes to the formats or to the bbmod standard go to the bloodborne-formats repository.

## Releases

Declaring a version publishes it: no tag to push by hand.

1. Set `<Version>` in `Directory.Build.props` and add its `## [<version>] - <date>` section to `CHANGELOG.md`, in the
   same change. CI fails a version without its section (`release/notes.ps1`).
2. Merge to `main`. Once the `CI` workflow has built, tested and packaged that commit, its `release` job tags
   `v<version>` on it and publishes the GitHub release: the zip that run tested, its SHA-256, a signed build provenance
   attestation ([SECURITY.md](SECURITY.md#verify-a-release)) and the CHANGELOG section as notes. A version already
   tagged is skipped, so every other push to `main` publishes nothing. Release tags cannot be moved or deleted. A
   SemVer pre-release version (`1.1.0-beta.1`) is published as a GitHub pre-release.

CI cannot build the file Nexus Mods offers (it has no game files, and the tool is distributed on GitHub only); it runs
`python -m release.nexus check --version <version>` offline on every build. Then:

3. the maintainer builds the mod ready to use for patch 1.09 from that release, on their PC, and adds it to it with
   `release/ready.ps1 -Upload` ([build](docs/nexus/README.md#construire)): the release then has both archives, the
   tool and the ready-to-use file;
4. `ready.ps1 -Upload` starts the `Nexus Mods` workflow (`.github/workflows/nexus.yml`) on `main`, which sends that
   release asset, byte for byte, to the Nexus Mods file of `release/nexus.json`, with the CHANGELOG lines as its
   changelog ([upload](docs/nexus/README.md#versions-suivantes)). `CI` also calls it after every push to `main`: a
   release without its ready-to-use file yet sends nothing, and a version already on Nexus is never sent again.
