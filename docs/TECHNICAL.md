# How Guidance Rune Fix works

**English** · [Français](TECHNICAL.fr.md)

Everything below was read in the files of Bloodborne 1.09 (CUSA03173), unless marked otherwise: **[seen by the
player]** for what the player saw in game, **[inferred]** for what follows from how the game is written. Item, event
and flag numbers are the game's.

## The bug

The Carrion Crow of the Research Hall (map `m35_00_00_00`, entity 3500781, NpcParam 117351) carries one item lot,
11703510: the Caryll rune Guidance (1) (GemGenParam 104000, effect 1141000), nothing else. The lot is flagged
**53508100**, a map flag (`535xxxxx`): New Game+ clears it, so the crow comes back on every playthrough and drops the
rune again.

- The game's event 13500450, started by m35's event 0 (line 209, slot 3) with the crow and 53508100, keeps the crow
  away once its lot is taken: once 53508100 is on, on the host only, it ends; from the next load on, it disables the
  crow.
- Elsewhere the game turns a rune already obtained into insight. At Ludwig's death (m34 event 13401800, lines 34-37):
  when the global flag 6674 is on, lot 3401802 (a Madman's Knowledge) replaces lot 3401800 (Guidance (2)). The crow's
  lot has neither a lasting flag nor a fallback lot: that is the oversight.

## What the mod changes

Two things, nothing else of the game:

1. **One param row.** `ItemLotParam` 11703510, the crow's loot, gets a flag of its own on the rune and a second item:

   | Field | Game | Mod |
   |---|---|---|
   | `getItemFlagId01` (the rune's flag) | 0 (the lot's, 53508100) | **6730** (P) |
   | `lotItemId02`, `lotItemCategory02` | 0, 0 | 1501, 4: goods, a Great One's Wisdom |
   | `lotItemBasePoint02` (draw weight) | 0 | 1 (the rune keeps 1000) |
   | `lotItemNum02` | 0 | 1 |
   | `getItemFlagId02` (the Wisdom's flag) | 0 | **6731** (Q) |

   The lot's own flag stays 53508100. P and Q are global flags the mod reserves. The engine leaves out of the drop an
   item whose flag is on, and sets the flag of the item it dropped **[seen by the player]**; that it sets it when the
   item is picked up, not when it drops, is **[inferred]**, to be confirmed in game by check 3. P then marks the rune
   as obtained, for every later playthrough.
2. **One event.** m35 event **13509990** (rest 1, as 13500450), started by one line appended to m35's event 0. Before
   the crow dies, it opens one item of the loot and closes the other. It keeps the game's map flag 53508100 as the
   game would, so 13500450 still sends the crow away for the rest of the playthrough:

```
host only (4:3 + 1000:2, the game's host guard)      ; a client neither reads nor writes anything
if 53508100 on: set P, end                           ; bridge: rune taken this playthrough before the mod
if P on: goto WISDOM                                 ; the rune was obtained on an earlier playthrough
set Q                                                ; first copy: the Wisdom closed, only the rune can drop
wait for P or 53508100                               ; the rune picked up: the engine sets one or both
  or for SpEffect 141000 on the player while the crow lives   ; Guidance (1) worn: obtained before the mod
if P or 53508100 on: goto TAKEN                      ; picked up
set P                                                ; worn: the rune closed before the crow's death
WISDOM:
    clear Q                                          ; the Wisdom open, the rune closed by P
    wait for Q or 53508100                           ; the Wisdom dropped and picked up
TAKEN:
    set P, set 53508100, end                         ; the crow leaves, as the game counts it
```

| P | 53508100 | Situation | Result |
|---|---|---|---|
| off | off | first copy | Q set (mod); the rune drops (game); picked up → P (engine) → 53508100 (mod) → no crow after a reload |
| off | off | Guidance (1) worn while the crow lives (taken on an earlier playthrough without the mod) | P set, then Q cleared (mod); on the crow's death, a Great One's Wisdom drops instead of the rune (game); picked up → 53508100 |
| off | on | rune taken this playthrough before the mod | bridge: P set; no crow (game) |
| on | off | later playthrough | Q cleared (mod); on the crow's death, a Great One's Wisdom drops instead of the rune (game); picked up → 53508100 |
| on | on | already handled this playthrough | nothing; no crow |

- **The branch is chosen when the event starts, on P**, never after the crow's death. If the engine set the rune's
  flag when it drops rather than when it is picked up, a test made at the death would read P on from the first
  playthrough. P changes during a session only through the crow's loot, or through the event itself when the rune is
  worn, and the bridge ends the event.
- **One item open at a time**: the event closes the Wisdom (Q) before its first wait, and opens it only once P has
  closed the rune. On pickup, the engine sets the item's flag, the lot's, or both: the event waits for either, then
  sets both.
- **The worn rune**: Guidance (1) puts SpEffect 141000 on the player (GemeffectParam 1141000; Guidance (2) and (3)
  have 141001 and 141002). The game reads a rune's SpEffect on the player with `4:5` within a wait (common event 6815,
  League rune), so the mod reads it there too, not in a test at the event's start, which could run before the
  equipment applies its effects. It counts only while the crow lives: the engine chooses the drop at the death, from
  the items' flags. A rune put on after the kill does not count, so the dropped rune is picked up and no Wisdom comes
  on top of it. Whether a Caryll rune's SpEffect is on the player as an oath rune's is **[inferred]**, to be confirmed
  in game by check 10.
- **The host guard comes first**: `4:3` (the player is of type 0, the host) in condition group 15, then `1000:2` ends
  the event when that group is false. It is the game's own guard, 201 times in its events (common event 7100, lines 8
  and 9). A client's world flags are never read nor written.
- Resting or reloading before the kill, or before picking up what dropped, leaves 53508100 off: the crow stays, or
  comes back, and the event starts over, as in the game.
- The event writes only P, Q and 53508100, and gives no item: the rune and the Wisdom drop from the crow's loot
  (`CrowEventTests`, on a model of the event run line by line, for each way the engine may set its flags on
  pickup). Each instruction copies the layout of an instruction of the game, cited in `Events/EventCode.cs` and
  checked byte for byte by `EventCodeTests`.

### Identifiers

| What | Value |
|---|---|
| bbmod package | `guidance-rune-fix` |
| m35 events | `13509990-13509999` (13509990 used) |
| Flags | `6730-6739` (P = 6730, Q = 6731, the rest reserved) |
| Game flag written | 53508100, only where the game would write it: the rune or the Wisdom picked up |
| Param fields changed | `ItemLotParam` 11703510: `getItemFlagId01`, and item 2 (`lotItemId02`, `lotItemCategory02`, `lotItemBasePoint02`, `lotItemNum02`, `getItemFlagId02`) |
| SpEffect read | 141000 (Guidance (1) worn), read only |

P and Q are free in the game files: no event argument, no event id or slot flag of a `2000:0` and no `*flag*` field of the
params falls in `6730-6739`; in the map files (MSB) of every map, chalice dungeons included, 6730 only appears as the
index of an entry. They lie in the range of the game's global flags 6674 and 6813. New Game+ keeps 6813 **[seen by the
player]**, and P with it **[inferred]**, to be confirmed in game by check 8.

## Safety

- `GameCheck` refuses to build when the game differs from what the mod relies on: lot 11703510 (Guidance (1) alone,
  weight 1000, quantity 1, flag 53508100, no flag of its own on any item), NpcParam 117351 (that lot alone), GemGenParam 104000 (Guidance's effect),
  GemeffectParam 1141000 (SpEffect 141000, the one the event reads), goods 1501, the line of m35's event 0 that starts 13500450 with the crow and 53508100, event 13500450 instruction for
  instruction, no use of `6730-6739` in the events or the params, no event `13509990-13509999` in m35. Another version
  of the game, or a mod that changed these, gets an error and nothing is written.
- The package goes through the bbmod merger. Merged on the game (tests on the dump): the game's m35 events stay byte
  for byte as they were, event 0 gets one line more, and `gameparam` differs only by the six fields of the crow's
  loot.
- Uninstalling restores the game's files. P and Q stay in the save, unused by the game.

## Limits

- **A Guidance (1) taken on an earlier playthrough without the mod is seen only when worn**: owning it is not
  testable (a rune is a generated gem; the game's possession tests know only weapons, armor, accessories and goods).
  Equipped before the crow dies, it gets the Wisdom. Not equipped, the crow drops the rune one last time, then P
  remembers it. One taken in the current playthrough before the mod is caught by the bridge.
- The two files go together. With the `gameparam` of another mod instead (another ready-to-use file that replaces it
  too), the crow's loot is the game's again: the rune drops on every playthrough, the game's bug, without the Wisdom.
  Without the mod's m35 file, both items are open and the rune almost always wins the draw (1000 against 1). The tool
  merges both files together; `status` shows a merge that is no longer current.
- In co-op, the crow's loot goes to the host, as in the game.
- Patch 1.09 only. Seamless co-op: `<game>-mods` files win over the merge, as for every bbmod mod.

## Checked in game **[seen by the player]**

Played under bbport, on copies of saves, the crow brought back by editing the save between two tries. Not yet played
under shadPS4.

| # | Situation | Expected | Seen |
|---|---|---|---|
| 1 | First kill of the crow (P off) | Guidance (1) drops and is picked up, no Wisdom; then the crow is gone after a rest | bbport |
| 2 | Rest or reload before the kill | The crow is still there | — |
| 3 | Kill without picking up, then rest | As in the game: the crow is back and the rune drops again; P stays off | — |
| 4 | Later playthrough (P on) | No rune drops: a Great One's Wisdom drops in its place and is picked up; the crow is gone after a rest | bbport, 2026-12-09: the Wisdom dropped and was picked up; P, Q and 53508100 on in the save |
| 5 | Save from before the mod, crow already killed this playthrough | After visiting the Research Hall, P is on (bridge) | — |
| 6 | Uninstall | The game's behaviour is back, the save stays valid | — |
| 7 | Co-op, as a client | Nothing for the client, as in the game | — |
| 8 | New Game+ with P on | P is still on, then 4 | — |
| 9 | Ludwig | Guidance (2) or Madman's Knowledge: unchanged | — |
| 10 | P off, Guidance (1) equipped (taken on an earlier playthrough), crow alive | As 4: the Wisdom drops, no rune; P on. Equipped only after the kill: the rune drops, no Wisdom | — |

## Command line

Close the game first. For bbport, `install` and `uninstall` refuse to run while a program started from its folder is
running.

```sh
bb-guidance-rune-fix install bbport|shadps4      # build the package from your game and merge it into zz-bbmod
bb-guidance-rune-fix status bbport|shadps4       # what the bbmod merge holds, and whether it is current
bb-guidance-rune-fix uninstall bbport|shadps4    # remove the package and merge the other bbmod mods again
bb-guidance-rune-fix build --game <dump> --out <folder>   # write <folder>\guidance-rune-fix without installing it
```

Options, for `bbport`: `--bbport <folder>` (holds `Bloodborne.exe`), `--game <dump>` (holds `dvdroot_ps4`),
`--mods <folder>`. For `shadps4`: `--game <folder>`, the game folder shadPS4 runs (holds `eboot.bin`).
`bb-guidance-rune-fix --help` lists everything.

Folders come from the command line, then `local.settings.json` (beside the executable, else in the working folder;
see `local.settings.example.json`), then detection:

- **bbport**: its folder is the nearest one above the game of its launcher (`%APPDATA%\bbport-launcher\settings.json`,
  of which only `game_dir` and `mods_dir` are read), else above the tool. Its mods folder is the launcher's
  `mods_dir`, else `<bbport>\mods`.
- **shadPS4**: no detection. Name the game folder with `--game`, or `shadps4GameDir` in `local.settings.json`. It is
  never deduced from `gameDir`: bbport loads `<game>-mods` too.

## Development

Requires the .NET 10 SDK or newer, and the formats submodule: clone with `--recurse-submodules` (or
`git submodule update --init`).

```sh
dotnet build BloodborneGuidanceRuneFix.slnx   # warnings are errors
dotnet test BloodborneGuidanceRuneFix.slnx    # tests on game files are skipped without a dump (BB_GAME_DIR or local.settings.json)
dotnet run --project src/GuidanceRuneFix -- status bbport
```

| Folder | Content |
|---|---|
| `lib/bloodborne-formats` | Submodule ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)): the game's formats (`Bloodborne.Formats`) and the bbmod standard (`Bloodborne.Modding`). |
| `src/GuidanceRuneFix/Events` | The crow event, the game check and the identifiers it relies on. |
| `src/GuidanceRuneFix/Packaging` | The bbmod package (`guidance-rune-fix`). |
| `src/GuidanceRuneFix/Deployment` | Finding bbport, its game and its mods folder. |
| `release/` | Release packaging (`package.ps1`), the files shipped next to the executable, the ready-to-use file (`ready.ps1`, `ready/`) and the Nexus Mods publisher (`nexus/`, Python). |
| `docs/SPEC.md` | The design, in French: facts, options, identifiers, tests and in-game checks. |

`release/package.ps1` builds the self-contained Windows archive into `artifacts/`; CI builds it on every push and
pull request, and publishes it as a GitHub release when the version changes on `main`. The ready-to-use file needs the
game: the maintainer builds it from that release (`release/ready.ps1`) and adds it to the release, and from there to
Nexus Mods. See [CONTRIBUTING.md](../CONTRIBUTING.md#releases) and [docs/nexus/README.md](nexus/README.md).

## Legal

Unofficial fan project, not affiliated with or endorsed by FromSoftware or Sony Interactive Entertainment. Bloodborne
is a trademark of Sony Interactive Entertainment. This repository contains **no game file**: the tool builds the mod
on your machine from your own copy of the game. The files it generates (the `guidance-rune-fix` package, the
`zz-bbmod` merge) and the ready-to-use file (the Research Hall's event file and the game's param file of patch 1.09,
with the mod's changes) contain FromSoftware data: do not redistribute them; link the mod's page instead.

Code under the [MIT license](../LICENSE). The Bloodborne Legendary Run logo belongs to its project and is not covered
by the MIT license (see [docs/images/CREDITS.md](images/CREDITS.md)).
