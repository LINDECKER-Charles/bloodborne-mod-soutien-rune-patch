# Publication sur Nexus Mods

Page du mod : <https://www.nexusmods.com/bloodborne/mods/867>, brouillon non publié (voir
[État du brouillon](#état-du-brouillon)). Ce fichier garde ce qui
est mis dans chaque champ du formulaire, et dit comment les versions suivantes partent d'elles-mêmes. Tout le texte
destiné aux joueurs est dans ce dossier.

**Un seul fichier sur Nexus : le mod déjà construit pour la 1.09**, comme Repair Tool
(<https://www.nexusmods.com/bloodborne/mods/858>) et Madaras forever (<https://www.nexusmods.com/bloodborne/mods/861>).
Nexus n'accueille aucun exécutable : son analyse antivirus a mis en quarantaine l'archive de l'outil d'un autre mod du
même auteur (Auto-refill from Storage, VirusTotal 0/58), et seul son support peut la lever. L'outil
(`bb-guidance-rune-fix-<version>-win-x64.zip`) n'est distribué que sur les
[releases GitHub](https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest), avec son
SHA-256 et son attestation de provenance (`gh attestation verify`). Chaque release GitHub porte aussi le fichier prêt à
l'emploi, identique à l'octet à celui de Nexus : il se construit sur le poste du mainteneur, qui a le jeu, s'ajoute à la
release GitHub, et le workflow `Nexus Mods` (`.github/workflows/nexus.yml`) l'envoie de là sur Nexus.

> Les noms de champs, catégories et tags du formulaire « Add a mod » sont indicatifs : reprendre ceux que propose le
> formulaire, et prévisualiser la description dans l'éditeur Nexus avant de publier (balises BBCode `[line]`,
> `[spoiler]`, `[size]`).

| Fichier | Champ Nexus |
|---|---|
| `summary.txt` | *Brief overview* (limite : 350 caractères ; 294 aujourd'hui) |
| `description.bbcode` | *Description* (bouton *View source* de l'éditeur, puis coller) |
| `ready-description.txt` | Description du fichier prêt à l'emploi (255 caractères au plus ; 252 aujourd'hui) |
| `../../CHANGELOG.md` | *Changelogs* (section de la version) |
| `../images/*.png` | *Images* (1920 × 1080, 16:9) |

## Avant de publier

1. **Recette passée** (`docs/SPEC.md` § 8, R1 à R9) : la description ne dit rien de vérifié en jeu tant qu'elle ne l'est
   pas. Une fois la recette faite, ajouter en tête de liste de `description.bbcode` une puce
   `[b]Confirmed in game[/b]`, qui ne nomme que ce que l'utilisateur a vu (bbport, shadPS4).
2. **Concordance avec le code fusionné** (§ 10.2 de la spec) : noms, version et limites de `description.bbcode`,
   `summary.txt` et `ready-description.txt` d'accord avec `README.md`, `CHANGELOG.md` et `release/nexus.json`. Points
   posés ici sans le code, à confirmer :
   - dossier racine de l'archive prête à l'emploi : `GuidanceRuneFix` (comme `MadarasForever`), avec
     `dvdroot_ps4/event/m35_00_00_00.emevd.dcx` et `dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx` ;
   - scripts de l'outil : `install|status|uninstall-<bbport|shadps4>.cmd` ;
   - installation par Bloodborne Legendary Run : le mod doit figurer sur sa page *Modding* ;
   - option retenue : C (§ 3.8 de la spec, 2026-12-09). Le don direct était silencieux (R4) ; le corbeau fait
     désormais tomber la Sagesse au sol, comme la rune. La description dit « drops », et la puce *Confirmed in game*
     ne cite que C1 (bbport : Sagesse tombée à un cycle suivant) ;
   - si R8 montrait que le drapeau ne survit pas au NG+, la promesse elle-même tombe : ne pas publier.
3. **Dépôt GitHub public** et poussé sur `main` : la description affiche les images par leur URL
   `raw.githubusercontent.com/.../main/docs/images/*.png` et renvoie vers le dépôt. Tant que `docs/images` n'est pas
   sur `main`, ces images s'affichent cassées dans l'aperçu.
4. **Release GitHub** : `<Version>` arrivée sur `main` → le job `release` du workflow `CI` publie
   `bb-guidance-rune-fix-<version>-win-x64.zip`, son `.sha256` et son attestation sous le tag `v<version>`. Le fichier
   de Nexus se construit à partir de **cette release**.
5. **Construire le fichier prêt à l'emploi** depuis le poste et l'ajouter à la release
   ([Fichier prêt à l'emploi](#fichier-prêt-à-lemploi)). Envoyer à Nexus ce même fichier
   (`gh release download v<version> --pattern "*-ready-1.09.zip*" --dir artifacts`), pas une reconstruction.
6. **Vérifier son contenu** : 3 entrées (`event/m35_00_00_00.emevd.dcx`, `param/gameparam/gameparam.parambnd.dcx`,
   `README.txt`), séparateurs `/`, **aucun exécutable** (ni `.exe`, ni `.cmd`, ni `.dll`).
7. **Unrestricted summon** (page 864) : non publiée au 2026-12-06. La description le cite sans lien (fichier prêt à
   l'emploi incompatible : il remplace aussi m35). Une fois publiée, l'ajouter à *My other mods and projects* et à
   *Du même auteur*, avec son lien.

## Créer la page

Formulaire « Add a mod » sur la page du jeu (<https://www.nexusmods.com/bloodborne>), rempli le 2026-12-06
([État du brouillon](#état-du-brouillon)) :

| Champ | Valeur |
|---|---|
| Mod name | `Guidance Rune Fix` |
| Brief overview | contenu de `summary.txt` |
| Category | *Gameplay* : Bloodborne ne propose pas de catégorie *Bug Fixes* (c'est un tag) |
| Language | English |
| Version | `1.0.0` |
| Author | ton pseudo Nexus |
| Description | contenu de `description.bbcode` (passer l'éditeur en BBCode avant de coller) |

Une fois la page créée et le fichier envoyé à la main ([Fichiers](#fichiers)), `release/nexus.json` porte `page`
(l'URL de la page), `modId` et le `fileId` du fichier `ready`. Sans eux (`null`), `python -m release.nexus check`
(lancé aussi par la CI, hors ligne) vérifie le reste (déclaration, noms, changelog) et `publish` refuse de partir.

Pièges du nouveau formulaire (relevés sur la page 864) : le compteur du résumé affiche les caractères **restants**, pas
saisis ; l'éditeur BBCode se remplit par `sceditor.instance(textarea).val(...)`, et normalise `[*]` en `[*]…[/*]`.

## Fichiers

**Un seul fichier**, le principal : le mod déjà construit pour la 1.09. L'outil se télécharge sur GitHub : la
description de la page renvoie vers sa [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest).

Sur le formulaire d'envoi (Manage → Files), le nom d'un fichier tient en **50 caractères**, faits de lettres, chiffres,
espaces et `_ ' ( ) . -` : `python -m release.nexus check` refuse un `displayName` qui en sortirait. La version
proposée par défaut est `1` : toujours saisir celle de `Directory.Build.props`.

**Premier envoi, à la main** (*Add file*) :

| Champ | Valeur |
|---|---|
| File | `artifacts/bb-guidance-rune-fix-1.0.0-ready-1.09.zip`, le fichier de la release GitHub `v1.0.0` |
| Display name | `Guidance Rune Fix 1.0.0 (game 1.09)` (`displayName` du fichier `ready`, 35 caractères) |
| File category | Main |
| File version | `1.0.0`, saisie à la main (jamais `1`) |
| Description | contenu de `ready-description.txt` |
| Set as primary file for download | coché : le bouton *Manual* de la page donne ce fichier |
| Mod manager download | absent du nouveau formulaire : rien à régler (l'installation se fait à la main) |

Puis reporter `page`, `modId` et `fileId` dans `release/nexus.json` : `modId` (*Unique Mod ID*) et `fileId` (*File
ID*) sont les identifiants de l'onglet *Advanced* du fichier (Manage → Files → ⋮ → Advanced) ; `modId` n'est pas le
numéro de l'URL. Vérifier avec `python -m release.nexus check --version <version>`.

## Images

Ordre de la galerie ; `cover.png` en image principale (vignette des listes, recadrée au centre : le corbeau est à
x = 960) :

1. `cover.png` — vignette : le Corbeau charognard au centre, la rune Soutien (1) et la Sagesse du Grand.
2. `banner.png` — titre et promesse.
3. `how-it-works.png` — trois colonnes : premier cycle → rune ; NG+ sans le mod → rune en double ; NG+ avec le mod →
   Sagesse du Grand. Rappel de Ludwig en pied.
4. `install.png` — les trois façons d'installer : « Ready to use » (Nexus ou GitHub), « With the tool » (GitHub),
   Bloodborne Legendary Run.

*Header* (bandeau en haut de la page, 1300 × 372) : la bande centrale de `cover.png` (y 366 à 915, sur toute la
largeur), réduite à 1300 × 372, comme le bandeau de la page 861. Non versionné : il se dérive de `cover.png`.

`legendary-run.png` n'entre **pas** dans la galerie : elle illustre la section *My other mods and projects* au bas de
la description (cliquable vers <https://bloodborne-legendary-run.com/en/download>).

Les captures du corbeau montrent un Corbeau charognard du jeu, pas celui des Laboratoires (le wiki n'en a pas de
capture) ; `../images/CREDITS.md` le dit. Captures en jeu à ajouter une fois la recette faite, **réelles uniquement**
(rien n'est simulé ici) : le corbeau des Laboratoires, la rune au sol au premier cycle, la Sagesse du Grand reçue en
NG+. Masquer les chemins personnels sur toute capture de fenêtre.

Les captures du jeu (© FromSoftware / SIE, via bloodborne-wiki.com) ne sont pas versionnées
(`../images/.gitignore`) : liste et provenance dans `../images/CREDITS.md`. Nexus exige le crédit des images tierces :
il figure dans `description.bbcode` (section *Source code and credits*).

## Requirements, permissions, tags

- **Requirements** : le formulaire les pose **fichier par fichier** (*File-to-file requirements*), donc après l'envoi du
  fichier. Le DLC *The Old Hunters* est nécessaire (les Laboratoires en font partie) : le déclarer sur le fichier s'il
  est proposé. La description dit bbport ou shadPS4.
- **Permissions** : *Third-party content* = *No (all content is mine)* et *Use recommended settings* (re-upload et
  conversion interdits, modification et réutilisation sur demande), comme la page 861 publiée. Le code reste sous MIT
  sur GitHub.
- **Credits** (texte de la 861 adapté) : « FromSoftware modding community: Smithbox, WitchyBND, DarkScript3 and
  Paramdex map the game's formats. Game screenshots and illustrations (c) FromSoftware / Sony Interactive
  Entertainment, via bloodborne-wiki.com. Source code (MIT): <dépôt GitHub>. Please do not re-upload the
  ready-to-use file or the generated .dcx files: they contain FromSoftware data. » La description porte aussi les
  crédits et le lien vers les sources, comme Nexus l'exige.
- **Tags** : *Bug Fixes*, *Gameplay*, *Quality of Life*.
- **Generative AI usage** : champ obligatoire, laissé au mainteneur.

## Configuration GitHub

Le workflow `Nexus Mods` ne part que de `main` et seulement si :

- l'environnement `nexus-mods` existe, ouvert à la seule branche `main` (sans relecteur requis : une approbation en
  attente bloquerait l'envoi) ;
- il porte le secret `NEXUS_API_KEY`, la clé d'API Nexus, tirée du coffre du mainteneur
  (`Bloodborne-Legendary-Run/.env.nexus`) : `gh secret set -f <fichier> --env nexus-mods`, jamais en clair dans une
  commande ;
- la variable de dépôt `NEXUS_PUBLISH` vaut `true` : la passer à autre chose coupe l'envoi sans toucher au code.

À poser une fois la page publiée et `release/nexus.json` complété.

## Versions suivantes

1. Nouvelle version dans `Directory.Build.props` et `CHANGELOG.md`, poussée sur `main` : la CI vérifie hors ligne la
   déclaration et le changelog (`python -m release.nexus check`), construit, teste et publie la release GitHub
   (l'outil, son SHA-256, son attestation), puis appelle le workflow `Nexus Mods`, qui constate que la release ne
   porte pas encore le fichier prêt à l'emploi et n'envoie rien.
2. Une fois la release GitHub `v<version>` publiée, construire le fichier prêt à l'emploi et l'ajouter à la
   release ([Construire](#construire)).
3. `ready.ps1 -Upload` lance alors le workflow `Nexus Mods` sur `main`. Il télécharge l'archive de la release, la
   vérifie contre le SHA-256 publié à côté, puis la publie :
   `python -m release.nexus publish --version <version> --archive <archive>`, avec la clé de l'environnement
   `nexus-mods`. À la main, si besoin : `gh workflow run nexus.yml --ref main -f version=<version>`. Chaque push sur
   `main` le relance aussi, pour une version qui n'aurait pas abouti.

Limites : republier sous la même version ne rafraîchit pas Nexus (relever `<Version>`) ; la description de la page, son
résumé et ses images ne sont pas gérés (seuls le fichier et son changelog suivent) ; une version éditée à la main sur
Nexus garde la forme exacte de `Directory.Build.props` (`1.0.0`, pas `1`). Une quarantaine éventuelle est un
avertissement, pas un échec.

## Fichier prêt à l'emploi

Le mod déjà construit pour Bloodborne 1.09 (CUSA03173) : le fichier `ready` de `release/nexus.json`. Il contient des
fichiers du jeu modifiés : la CI n'a pas de fichiers du jeu, et l'archive ne va jamais dans git. Elle va, identique à
l'octet, dans la release GitHub `v<version>` (à côté de l'outil) et sur Nexus.

### Construire

Une fois la release GitHub `v<version>` publiée par la CI :

```powershell
.\release\ready.ps1 -Version <version> -Game <dossier du jeu dumpé> -Upload
```

Le script télécharge l'outil de la release, vérifie son attestation, et refuse toute source qui n'est pas l'un des deux
fichiers de la 1.09 listés dans `release/ready/sources-1.09.json`. Il produit
`artifacts/bb-guidance-rune-fix-<version>-ready-1.09.zip` et son `.sha256`, et avec `-Upload` les ajoute à la release
`v<version>`. Un fichier publié n'est jamais remplacé.

| Contenu (dossier racine à confirmer) | Rôle |
|---|---|
| `GuidanceRuneFix/dvdroot_ps4/event/m35_00_00_00.emevd.dcx` | Laboratoires : l'événement du mod 13509990 ajouté, lancé par une ligne de l'événement 0 |
| `GuidanceRuneFix/dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx` | Params du jeu : `ItemLotParam[11703510].getItemFlagId` seul changé |
| `GuidanceRuneFix/README.txt` | Installation, désinstallation, compatibilité (anglais et français) : `release/ready/README.txt` |

Les deux fichiers du jeu ne se séparent pas (`docs/SPEC.md` § 3.7). Le fichier remplace `gameparam` en entier : il ne
se cumule pas avec le fichier prêt à l'emploi d'Auto-refill from Storage ou de Repair Tool (params), ni avec celui
d'Unrestricted summon (m35). La description le dit (sections *Limits* et *Ready to use, tool or app?*).

## État du brouillon

Brouillon créé le 2026-12-06 : <https://www.nexusmods.com/bloodborne/mods/867> (édition :
<https://www.nexusmods.com/games/bloodborne/mods/867/edit/general>). **Non publié.**

| Onglet | Saisi |
|---|---|
| General | nom, `summary.txt`, catégorie *Gameplay*, version `1.0.0`, `description.bbcode` (15 739 caractères ; l'éditeur en compte 15 876 une fois `[*]` normalisé ; repris le 2026-12-09 pour la Sagesse tombée au sol), langue *English*, tags *Bug Fixes*, *Gameplay*, *Quality of Life* |
| Media | en-tête (bande de `cover.png`) ; galerie `cover.png` (vignette), `banner.png`, `how-it-works.png`, `install.png` |
| Files | 2026-12-09 : `bb-guidance-rune-fix-1.0.0-ready-1.09.zip`, l'asset de la release `v1.0.0` (SHA-256 vérifié), *Main*, principal, version `1.0.0`, `ready-description.txt`, changelog de la 1.0.0 (5 lignes). *File ID* 8562009, *Unique Mod ID* 11630771438435, reportés dans `release/nexus.json` |
| Requirements | rien : la recherche *File-to-file* ne propose pas le DLC *The Old Hunters* (seulement des mods) |
| Permissions | *No (all content is mine)*, crédits ci-dessus, *Use recommended settings* |

Reste au mainteneur :

1. *Generative AI usage* (onglet General, obligatoire) : le seul champ requis encore vide de cet onglet.
2. Le DLC *The Old Hunters* en prérequis, s'il se trouve (*Mod requirements (legacy)* ?) : facultatif.
3. Les points de [Avant de publier](#avant-de-publier). Les images de la description sont sur `main` depuis la 1.0.0.
4. Prévisualiser (*View mod*), puis *Publish*.

Toute retouche de `summary.txt`, `description.bbcode` ou des images se reporte à la main sur le brouillon.
