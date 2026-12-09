# Bloodborne — Guidance Rune Fix (correctif de la rune Soutien)

Mod Bloodborne (PS4 1.09, bbport en ligne et shadPS4).

- **Le bug** : le Corbeau charognard des Laboratoires (m35, entité 3500781, NpcParam 117351, lot 11703510) redonne la
  rune Soutien (1) à chaque NG+. Son drapeau de lot (53508100) est un drapeau de carte, remis à zéro au NG+.
- **Le mod** : la première fois, la rune ; aux cycles suivants, une Sagesse du Grand (objet 1501). C'est la convention
  que le jeu applique à la rune Soutien (2) de Ludwig (m34 13401800).
- **Livraison** : standard bbmod, paquet `guidance-rune-fix` fusionné dans `zz-bbmod`, généré par un outil C#
  (`bb-guidance-rune-fix`) depuis les fichiers que le jeu charge.

**État : 1.0.0 publiée le 2026-12-09 sur GitHub et Nexus, option C (la Sagesse tombe au sol, `docs/SPEC.md`
§ 3.8).** La référence est `docs/SPEC.md` : faits, conception, identifiants, tests, recette, structure, workflow. La
modifier avant de dévier. Une `<Version>` nouvelle arrivée sur `main` publie la release.

## Invariants

- **Le paquet ne modifie du jeu qu'une ligne de param** : `ItemLotParam` 11703510, six champs (`getItemFlagId01` = P ;
  emplacement 2 = Sagesse du Grand, poids 1, drapeau Q ; `docs/SPEC.md` § 3.8). `getItemFlagId` reste 53508100. Il
  ajoute l'événement m35 13509990, lancé par une ligne ajoutée à l'événement 0 de m35. Il ne modifie jamais un événement du
  jeu : bbmod l'interdit.
- **L'événement n'écrit que P, Q et 53508100, et ne donne rien** : la rune et la Sagesse tombent du lot, un seul
  emplacement ouvert à la fois (test `CrowEventTests`). Il choisit sa branche
  au démarrage, sur P. Le premier exemplaire ne bascule vers la Sagesse que sur la rune portée (SpEffect 141000, lu
  dans l'attente), corbeau vivant : jamais après la mort du corbeau (`docs/SPEC.md` § 3.2).
- **Identifiants**, dans `src/GuidanceRuneFix/ModIds.cs` :
  - événements `13509990-13509999` ;
  - drapeaux `6730-6739` (P = 6730, Q = 6731).

  Les inscrire au registre bbmod dans le worktree `..\bloodborne-formats-worktrees\registre-guidance-rune-fix`. Ne pas
  pousser le sous-module sans accord.
- **`GameCheck` refuse d'écrire** si le jeu diffère du relevé (`docs/SPEC.md` § 6). Le mettre à jour avec le mod.
- **Instructions d'événement** : recopier l'encodage d'une instruction du jeu et le citer (`Events/EventCode.cs`, test
  `EventCodeTests`, sources au § 5 de la spec).
- **Points de décision à remonter à l'utilisateur**, jamais tranchés seuls :
  - Sagesse qui ne tombe pas, ou rune et Sagesse ensemble (§ 3.8) ;
  - échec de R3 ou de R4 (passage à l'option A), de R8 (P ne survit pas au NG+), ou de R10 (rune portée non vue) ;
  - toute extension du standard bbmod (version 2, ajout de lignes de param).
- **Docs publiques** (README, `docs/TECHNICAL*`, `docs/nexus/*`, README des archives, CHANGELOG) : décrire ce que fait
  le mod, de façon affirmative. Aucun statut de vérification (« confirmed », « seen », « [inferred] », « à confirmer »,
  « pas encore testé ») : ces étiquettes restent dans `docs/SPEC.md` et la base de connaissance.
- **Ne jamais versionner** de fichier du jeu, d'extrait binaire ni de sortie générée.
- **Lecture seule** sur le dump (`gameDir` de `local.settings.json`, ou `BB_GAME_DIR`) et sur bbport, hors de la fusion `zz-bbmod` écrite par
  la bibliothèque.
- **Formats et standard bbmod** : sous-module `lib/bloodborne-formats`. Toute évolution se fait dans ce dépôt
  (worktree dans `..\bloodborne-formats-worktrees`), jamais dans une copie.
- **Base de connaissance partagée** (locale, gitignorée) : `..\bloodborne-mod-auto-from-storage\kb\`, journal
  `kb/journal/2026-12-06-soutien-rune-patch.md`. Y consigner chaque fait nouveau, marqué [vérifié] ou [hypothèse].
- **Docs en double** : `README.md` / `README.fr.md` et `docs/TECHNICAL.md` / `docs/TECHNICAL.fr.md` se tiennent à jour
  ensemble.

## Deux agents, deux périmètres

| Agent | Branche / worktree (`..\bloodborne-mod-soutien-rune-patch-worktrees\`) | Fichiers |
|---|---|---|
| Développement | `feat/correctif-rune-soutien` / `correctif-rune-soutien` | tout sauf `docs/images/**` et `docs/nexus/**` |
| Visuels et Nexus | `docs/visuels-nexus` / `visuels-nexus` | `docs/images/**`, `docs/nexus/**` |

Le contrat de l'agent visuels (noms, archives, promesse, limites) est figé au § 10.2 de la spec.

## Commandes (une fois le code posé)

- `dotnet build BloodborneGuidanceRuneFix.slnx` : les warnings sont des erreurs.
- `dotnet test BloodborneGuidanceRuneFix.slnx` : avec `BB_GAME_DIR`, ou `gameDir` de `local.settings.json`, vers le
  jeu. Sans eux, les tests du jeu sont ignorés.
- Archive : `.\release\package.ps1`, dans `artifacts/`.
- Publieur Nexus :
  - `python -m unittest discover --start-directory release/tests --top-level-directory .`
  - `python -m release.nexus check --version <version>`
- Release : une `<Version>` nouvelle arrivée sur `main` est publiée par la CI (tag `v*` immuable).
- Fichier prêt à l'emploi : `.\release\ready.ps1 -Version <version> -Game <dump> -Upload`, sur le poste, une fois la
  release publiée. Jamais en CI. Il contient `event/m35_00_00_00.emevd.dcx` et `param/gameparam/gameparam.parambnd.dcx`.

## commit

Carte `chemin → scope` (Conventional Commits en français). Les tests prennent le scope du code testé. Aucune mention
d'IA, aucun trailer `Co-Authored-By`.

| Chemin | Scope |
|---|---|
| `src/GuidanceRuneFix/Events/**`, `src/GuidanceRuneFix/ModIds.cs` | `events` |
| `src/GuidanceRuneFix/Packaging/**` | `package` |
| `src/GuidanceRuneFix/Deployment/**` | `deploy` |
| `src/GuidanceRuneFix/` (autres fichiers) | `cli` |
| `release/**` | `release` |
| `README*.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, `SECURITY.md`, `CLAUDE.md`, `docs/**` | `docs` |
| `.github/workflows/**`, `.github/dependabot.yml` | `ci` (sans scope) |
| `lib/bloodborne-formats` (sous-module) | `build(deps)` |
| `*.slnx`, `Directory.*.props`, `global.json`, `nuget.config`, `.gitignore`, `.gitattributes`, `.gitmodules`, `local.settings.example.json`, `LICENSE`, `.github/ISSUE_TEMPLATE/**` | `build` / `chore` (sans scope) |
