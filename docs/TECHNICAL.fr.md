# Fonctionnement de Guidance Rune Fix

[English](TECHNICAL.md) · **Français**

Tout ce qui suit a été lu dans les fichiers de Bloodborne 1.09 (CUSA03173), sauf mention contraire : **[vu par le
joueur]** pour ce que le joueur a vu en jeu, **[déduit]** pour ce qui découle de la façon dont le jeu est écrit. Les
numéros d'objets, d'événements et de drapeaux sont ceux du jeu.

## Le bug

Le Corbeau charognard des Laboratoires (carte `m35_00_00_00`, entité 3500781, NpcParam 117351) porte un seul lot
d'objets, 11703510 : la rune de Caryll Soutien (1) (GemGenParam 104000, effet 1141000), rien d'autre. Le lot porte le
drapeau **53508100**, un drapeau de carte (`535xxxxx`) : le NG+ l'efface, donc le corbeau revient à chaque cycle et
redonne la rune.

- L'événement 13500450 du jeu, lancé par l'événement 0 de m35 (ligne 209, emplacement 3) avec le corbeau et 53508100,
  éloigne le corbeau une fois son lot pris : dès que 53508100 est allumé, chez l'hôte seulement, il se termine ; dès
  le chargement suivant, il désactive le corbeau.
- Ailleurs, le jeu transforme une rune déjà obtenue en lucidité. À la mort de Ludwig (m34, événement 13401800, lignes
  34 à 37) : si le drapeau global 6674 est allumé, le lot 3401802 (un Savoir de dément) remplace le lot 3401800 (Soutien
  (2)). Le lot du corbeau n'a ni drapeau durable ni lot de repli : c'est l'oubli.

## Ce que le mod change

Deux choses, rien d'autre du jeu :

1. **Une ligne de param.** `ItemLotParam` 11703510, le butin du corbeau, reçoit un drapeau propre sur la rune et un
   second objet :

   | Champ | Jeu | Mod |
   |---|---|---|
   | `getItemFlagId01` (drapeau de la rune) | 0 (celui du lot, 53508100) | **6730** (P) |
   | `lotItemId02`, `lotItemCategory02` | 0, 0 | 1501, 4 : objet, une Sagesse du Grand |
   | `lotItemBasePoint02` (poids au tirage) | 0 | 1 (la rune garde 1000) |
   | `lotItemNum02` | 0 | 1 |
   | `getItemFlagId02` (drapeau de la Sagesse) | 0 | **6731** (Q) |

   Le drapeau du lot reste 53508100. P et Q sont des drapeaux globaux que le mod réserve. Le moteur écarte du butin un
   objet dont le drapeau est allumé, et pose le drapeau de l'objet tombé **[vu par le joueur]** ; qu'il le pose au
   ramassage, et non à la chute, est **[déduit]**, à confirmer en jeu par la vérification 3. P marque alors la rune
   comme obtenue, pour tous les cycles suivants.
2. **Un événement.** L'événement m35 **13509990** (rest 1, comme 13500450), lancé par une ligne ajoutée à l'événement 0
   de m35. Avant la mort du corbeau, il ouvre un objet du butin et ferme l'autre. Il tient le drapeau de carte
   53508100 comme le jeu le ferait, pour que 13500450 éloigne toujours le corbeau jusqu'à la fin du cycle :

```
hôte seul (4:3 + 1000:2, la garde d'hôte du jeu)     ; un client ne lit ni n'écrit rien
si 53508100 allumé : poser P, fin                    ; pont : rune prise ce cycle avant le mod
si P allumé : aller à SAGESSE                        ; rune obtenue à un cycle précédent
poser Q                                              ; premier exemplaire : Sagesse fermée, seule la rune peut tomber
attendre P ou 53508100                               ; rune ramassée : le moteur pose l'un ou les deux
  ou le SpEffect 141000 sur le joueur, corbeau vivant   ; Soutien (1) portée : obtenue avant le mod
si P ou 53508100 allumé : aller à PRIS               ; ramassée
poser P                                              ; portée : rune fermée avant la mort du corbeau
SAGESSE :
    éteindre Q                                       ; Sagesse ouverte, rune fermée par P
    attendre Q ou 53508100                           ; Sagesse tombée et ramassée
PRIS :
    poser P, poser 53508100, fin                     ; le corbeau s'en va, comme le jeu le compte
```

| P | 53508100 | Situation | Résultat |
|---|---|---|---|
| éteint | éteint | premier exemplaire | Q posé (mod) ; la rune tombe (jeu) ; ramassée → P (moteur) → 53508100 (mod) → plus de corbeau après un rechargement |
| éteint | éteint | Soutien (1) portée, corbeau vivant (prise à un cycle antérieur sans le mod) | P posé, puis Q éteint (mod) ; à la mort du corbeau, une Sagesse du Grand tombe à la place de la rune (jeu) ; ramassée → 53508100 |
| éteint | allumé | rune prise ce cycle avant le mod | pont : P posé ; plus de corbeau (jeu) |
| allumé | éteint | cycle suivant | Q éteint (mod) ; à la mort du corbeau, une Sagesse du Grand tombe à la place de la rune (jeu) ; ramassée → 53508100 |
| allumé | allumé | déjà traité ce cycle | rien ; plus de corbeau |

- **La branche se choisit au démarrage de l'événement, sur P**, jamais après la mort du corbeau. Si le moteur posait
  le drapeau de la rune à sa chute plutôt qu'au ramassage, un test fait à la mort lirait P allumé dès le premier
  cycle. P ne change pendant une session que par le butin du corbeau, ou par l'événement lui-même quand la rune est
  portée, et le pont termine l'événement.
- **Un seul objet ouvert à la fois** : l'événement ferme la Sagesse (Q) avant sa première attente, et ne l'ouvre
  qu'une fois la rune fermée par P. Au ramassage, le moteur pose le drapeau de l'objet, celui du lot, ou les deux :
  l'événement attend l'un ou l'autre, puis pose les deux.
- **La rune portée** : Soutien (1) pose le SpEffect 141000 sur le joueur (GemeffectParam 1141000 ; Soutien (2) et (3)
  ont 141001 et 141002). Le jeu lit le SpEffect d'une rune sur le joueur par `4:5`, dans une attente (événement commun
  6815, rune de la Ligue). Le mod le lit donc là aussi, et non dans un test au démarrage de l'événement, qui pourrait
  passer avant que l'équipement ne pose ses effets. Elle ne compte que tant que le corbeau vit : le moteur choisit le
  butin à la mort, sur les drapeaux des objets. Une rune équipée après la mort ne compte pas : la rune tombée se
  ramasse, sans Sagesse en plus. Que le SpEffect d'une rune de Caryll soit sur le joueur comme celui d'une rune de serment est
  **[déduit]**, à confirmer en jeu par la vérification 10.
- **La garde d'hôte vient en premier** : `4:3` (le joueur est de type 0, l'hôte) dans le groupe de conditions 15, puis
  `1000:2` termine l'événement quand ce groupe est faux. C'est la garde du jeu, 201 fois dans ses événements
  (événement commun 7100, lignes 8 et 9). Les drapeaux du monde d'un client ne sont jamais lus ni écrits.
- Un repos ou un rechargement avant la mort, ou avant de ramasser ce qui est tombé, laisse 53508100 éteint : le
  corbeau reste, ou revient, et l'événement repart, comme dans le jeu.
- L'événement n'écrit que P, Q et 53508100, et ne donne aucun objet : la rune et la Sagesse tombent du butin du
  corbeau (`CrowEventTests`, sur un modèle de l'événement exécuté ligne à ligne, pour chaque façon dont le moteur
  peut poser ses drapeaux au ramassage). Chaque instruction copie l'encodage d'une instruction du jeu, citée dans
  `Events/EventCode.cs` et vérifiée octet par octet par `EventCodeTests`.

### Identifiants

| Quoi | Valeur |
|---|---|
| Paquet bbmod | `guidance-rune-fix` |
| Événements m35 | `13509990-13509999` (13509990 utilisé) |
| Drapeaux | `6730-6739` (P = 6730, Q = 6731, le reste réservé) |
| Drapeau du jeu écrit | 53508100, seulement là où le jeu l'écrirait : rune ou Sagesse ramassée |
| Champs de param modifiés | `ItemLotParam` 11703510 : `getItemFlagId01`, et l'objet 2 (`lotItemId02`, `lotItemCategory02`, `lotItemBasePoint02`, `lotItemNum02`, `getItemFlagId02`) |
| SpEffect lu | 141000 (Soutien (1) portée), en lecture seule |

P et Q sont libres dans les fichiers du jeu : aucun argument d'événement, aucun numéro d'événement ni drapeau d'emplacement
d'un `2000:0` et aucun champ `*flag*` des params ne tombe dans `6730-6739` ; dans les fichiers de carte (MSB) de
toutes les cartes, donjons calice compris, 6730 n'apparaît que comme index d'une entrée. Ils sont dans la plage des
drapeaux globaux du jeu 6674 et 6813. Le NG+ conserve 6813 **[vu par le joueur]**, et P avec lui **[déduit]**, à
confirmer en jeu par la vérification 8.

## Sécurité

- `GameCheck` refuse de construire si le jeu diffère de ce sur quoi le mod s'appuie : lot 11703510 (Soutien (1) seul,
  poids 1000, quantité 1, drapeau 53508100, aucun objet à drapeau propre), NpcParam 117351 (ce lot seul), GemGenParam 104000 (l'effet de Soutien),
  GemeffectParam 1141000 (SpEffect 141000, celui que l'événement lit), l'objet 1501, la ligne de l'événement 0 de m35 qui lance 13500450 avec le corbeau et 53508100, l'événement 13500450
  instruction pour instruction, aucun usage de `6730-6739` dans les événements ni les params, aucun événement
  `13509990-13509999` dans m35. Une autre version du jeu, ou un mod qui a changé ces éléments, reçoit une erreur et
  rien n'est écrit.
- Le paquet passe par le fusionneur bbmod. Fusionné sur le jeu (tests sur le dump) : les événements du jeu dans m35
  restent identiques octet pour octet, l'événement 0 gagne une ligne, et `gameparam` ne diffère que des six champs du
  butin du corbeau.
- La désinstallation rétablit les fichiers du jeu. P et Q restent dans la sauvegarde, sans usage pour le jeu.

## Limites

- **Une rune Soutien (1) obtenue dans un cycle antérieur sans le mod ne se voit que portée** : la posséder n'est pas
  testable (une rune est une gemme générée ; les tests de possession du jeu ne connaissent qu'armes, armures,
  accessoires et objets). Équipée avant la mort du corbeau, elle vaut la Sagesse. Non équipée, le corbeau la fait
  retomber une dernière fois, puis P s'en souvient. Une rune prise dans le cycle en cours avant le mod est rattrapée par le pont.
- Les deux fichiers vont ensemble. Avec le `gameparam` d'un autre mod à la place (un autre fichier prêt à l'emploi qui
  le remplace aussi), le butin du corbeau redevient celui du jeu : la rune retombe à chaque cycle, le bug du jeu, sans
  Sagesse. Sans le fichier m35 du mod, les deux objets sont ouverts et la rune l'emporte presque toujours au tirage
  (1000 contre 1). L'outil fusionne les deux fichiers ensemble ; `status` signale une fusion périmée.
- En co-op, le butin du corbeau revient à l'hôte, comme dans le jeu.
- Version 1.09 seulement. Seamless co-op : les fichiers de `<jeu>-mods` l'emportent sur la fusion, comme pour tout mod
  bbmod.

## Vérifié en jeu **[vu par le joueur]**

Jouée sous bbport, sur des copies de sauvegardes, le corbeau remis par édition de la sauvegarde entre deux essais. Pas
encore jouée sous shadPS4.

| # | Situation | Attendu | Vu |
|---|---|---|---|
| 1 | Première mort du corbeau (P éteint) | La rune Soutien (1) tombe et se ramasse, sans Sagesse ; ensuite, plus de corbeau après un repos | bbport |
| 2 | Repos ou rechargement avant de le tuer | Le corbeau est toujours là | — |
| 3 | Le tuer sans ramasser, puis se reposer | Comme le jeu : le corbeau revient et la rune retombe ; P reste éteint | — |
| 4 | Cycle suivant (P allumé) | Aucune rune ne tombe : une Sagesse du Grand tombe à sa place et se ramasse ; plus de corbeau après un repos | bbport, 2026-12-09 : la Sagesse est tombée et s'est ramassée ; P, Q et 53508100 allumés dans la sauvegarde |
| 5 | Sauvegarde d'avant le mod, corbeau déjà tué ce cycle | Après un passage aux Laboratoires, P est allumé (pont) | — |
| 6 | Désinstallation | Le comportement du jeu revient, la sauvegarde reste valide | — |
| 7 | Co-op, en client | Rien pour le client, comme dans le jeu | — |
| 8 | NG+ avec P allumé | P toujours allumé, puis 4 | — |
| 9 | Ludwig | Soutien (2) ou Savoir de dément : inchangé | — |
| 10 | P éteint, Soutien (1) équipée (prise à un cycle antérieur), corbeau vivant | Comme 4 : la Sagesse tombe, pas de rune ; P allumé. Équipée seulement après la mort : la rune tombe, pas de Sagesse | — |

## Ligne de commande

Fermer le jeu d'abord. Pour bbport, `install` et `uninstall` refusent de tourner tant qu'un programme lancé depuis son
dossier tourne.

```sh
bb-guidance-rune-fix install bbport|shadps4      # construit le paquet depuis ton jeu et le fusionne dans zz-bbmod
bb-guidance-rune-fix status bbport|shadps4       # ce que contient la fusion bbmod, et si elle est à jour
bb-guidance-rune-fix uninstall bbport|shadps4    # retire le paquet et refusionne les autres mods bbmod
bb-guidance-rune-fix build --game <dump> --out <dossier>   # écrit <dossier>\guidance-rune-fix sans l'installer
```

Options, pour `bbport` : `--bbport <dossier>` (contient `Bloodborne.exe`), `--game <dump>` (contient `dvdroot_ps4`),
`--mods <dossier>`. Pour `shadps4` : `--game <dossier>`, le dossier du jeu lancé par shadPS4 (contient `eboot.bin`).
`bb-guidance-rune-fix --help` liste tout.

Les dossiers viennent de la ligne de commande, puis de `local.settings.json` (à côté de l'exécutable, sinon dans le
dossier courant ; voir `local.settings.example.json`), puis de la détection :

- **bbport** : son dossier est le plus proche au-dessus du jeu de son launcher
  (`%APPDATA%\bbport-launcher\settings.json`, dont seuls `game_dir` et `mods_dir` sont lus), sinon au-dessus de
  l'outil. Son dossier des mods est le `mods_dir` du launcher, sinon `<bbport>\mods`.
- **shadPS4** : pas de détection. Nommer le dossier du jeu avec `--game`, ou `shadps4GameDir` dans
  `local.settings.json`. Il n'est jamais déduit de `gameDir` : bbport charge aussi `<jeu>-mods`.

## Développement

Nécessite le SDK .NET 10 ou plus récent, et le sous-module des formats : cloner avec `--recurse-submodules` (ou
`git submodule update --init`).

```sh
dotnet build BloodborneGuidanceRuneFix.slnx   # les warnings sont des erreurs
dotnet test BloodborneGuidanceRuneFix.slnx    # les tests sur les fichiers du jeu sont ignorés sans dump (BB_GAME_DIR ou local.settings.json)
dotnet run --project src/GuidanceRuneFix -- status bbport
```

| Dossier | Contenu |
|---|---|
| `lib/bloodborne-formats` | Sous-module ([bloodborne-formats](https://github.com/LINDECKER-Charles/bloodborne-formats)) : les formats du jeu (`Bloodborne.Formats`) et le standard bbmod (`Bloodborne.Modding`). |
| `src/GuidanceRuneFix/Events` | L'événement du corbeau, le contrôle du jeu et les identifiants dont il dépend. |
| `src/GuidanceRuneFix/Packaging` | Le paquet bbmod (`guidance-rune-fix`). |
| `src/GuidanceRuneFix/Deployment` | La détection de bbport, de son jeu et de son dossier des mods. |
| `release/` | L'empaquetage (`package.ps1`), les fichiers livrés avec l'exécutable, le fichier prêt à l'emploi (`ready.ps1`, `ready/`) et le publieur Nexus Mods (`nexus/`, Python). |
| `docs/SPEC.md` | La conception : faits, options, identifiants, tests et recette en jeu. |

`release/package.ps1` construit l'archive Windows autonome dans `artifacts/` ; la CI la construit à chaque push et pull
request, et la publie en release GitHub quand la version change sur `main`. Le fichier prêt à l'emploi a besoin du
jeu : le mainteneur le construit depuis cette release (`release/ready.ps1`) et l'ajoute à la release, puis de là sur
Nexus Mods. Voir [CONTRIBUTING.md](../CONTRIBUTING.md#releases) et [docs/nexus/README.md](nexus/README.md).

## Mentions légales

Projet de fan non officiel, ni affilié à FromSoftware ou Sony Interactive Entertainment, ni approuvé par eux.
Bloodborne est une marque de Sony Interactive Entertainment. Ce dépôt ne contient **aucun fichier du jeu** : l'outil
construit le mod sur ta machine depuis ta propre copie du jeu. Les fichiers qu'il génère (le paquet
`guidance-rune-fix`, la fusion `zz-bbmod`) et le fichier prêt à l'emploi (le fichier d'événements des Laboratoires et
le fichier des params de la version 1.09, avec les changements du mod) contiennent des données de FromSoftware : ne
les redistribue pas ; partage plutôt la page du mod.

Code sous [licence MIT](../LICENSE). Le logo de Bloodborne Legendary Run appartient à son projet et n'est pas couvert
par la licence MIT (voir [docs/images/CREDITS.md](images/CREDITS.md)).
