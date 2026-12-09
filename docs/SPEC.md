# Spec technique — Guidance Rune Fix (correctif de la rune Soutien)

Statut : **spec posée le 2026-12-06, code écrit le 2026-12-06. Amendée le 2026-12-09 : la Sagesse du Grand tombe au
sol (option C, § 3.8), vue en jeu sous bbport (C1) ; reste de la recette (§ 8) à jouer.** Destinataires : l'agent de
développement (§ 10.1) et l'agent visuels / Nexus (§ 10.2). Jeu cible : Bloodborne CUSA03173, patch 1.09 (DLC The Old Hunters inclus), bbport et
shadPS4.

Étiquettes :

- **[vérifié]** : lu dans les fichiers du dump 1.09, le 2026-12-06 ;
- **[déduit]** : découle de la façon dont le jeu est écrit, pas observé ;
- **[à vérifier en jeu]** : bloquant tant que la recette (§ 8) ne l'a pas confirmé ;
- **[décision]** : choix arrêté par la spec ou par l'utilisateur.

## 1. Besoin

**Constat de l'utilisateur.** Le Corbeau charognard des Laboratoires (DLC) donne la rune de Caryll « Soutien » rang 1
(*Guidance*, +10 % de ralliement). Il la redonne à chaque NG+, même quand le joueur l'a déjà. Ailleurs, le jeu remplace
une rune déjà obtenue par de la lucidité : c'est un oubli des développeurs.

**Règle cible [décision].**

- La **première fois** que le joueur tue ce corbeau dans une sauvegarde, il reçoit la rune Soutien (1), comme dans le
  jeu.
- **Ensuite**, à tous les cycles suivants, le corbeau donne **une Sagesse du Grand** (objet 1501, *Great One's Wisdom*)
  à la place. Elle **tombe au sol et se ramasse**, comme la rune [décision du 2026-12-09, utilisateur] : le don
  direct de la première version est silencieux (R4, § 3.8).
- Le choix de la Sagesse du Grand est celui de l'utilisateur. Pour la rune Soutien (2) de Ludwig, le jeu donne un
  **Savoir de dément** (1500, § 2.4). L'objet est une constante unique (`GameIds.Replacement`), mais on ne le change
  pas sans accord.
- Lecture de « déjà possédée » [décision] : **déjà obtenue au moins une fois**, et non « présente dans l'inventaire ».
  C'est la sémantique du jeu (§ 2.4). La possession, elle, n'est pas testable (§ 2.6).
- **Rune portée** [décision du 2026-12-06, demande de l'utilisateur] : une rune Soutien (1) **équipée** pendant que le
  corbeau vit compte comme déjà obtenue. C'est la seule trace qu'un événement peut lire d'une rune prise à un cycle
  antérieur, avant l'installation du mod (§ 3.5). Elle exige que le joueur la porte.

**Hors périmètre.**

- La rune Soutien (2) de Ludwig : le jeu la gère déjà.
- La rune Soutien (3) : elle est dans les fichiers, mais introuvable en 1.09.
- Toute autre rune, et tout autre corbeau.
- Les éditions autres que CUSA03173 1.09 : `GameCheck` les refuse.

## 2. Relevé du jeu

### 2.1 La rune [vérifié]

| Rang | GemGenParam | GemeffectParam | Obtention |
|---:|---:|---:|---|
| 1 | 104000 | 1141000 | Corbeau charognard des Laboratoires (lot 11703510) |
| 2 | 104001 | 1141001 | Ludwig (lot 3401800) |
| 3 | 104002 | 1141002 | aucune en 1.09 |

- Nom : FMG 31 de `msg/<langue>/menu.msgbnd.dcx`, id 11000029 (« Soutien » / « Guidance »).
- Description : FMG 32, même id.
- Dans `ItemLotParam`, une gemme a la catégorie 8 et un objet (goods) la catégorie 4.

### 2.2 Le corbeau et son butin [vérifié]

- **PNJ** : NpcParam **117351** (nom 117000, âmes 653). Seul `itemLotId_1` vaut **11703510**, les autres `-1`.
  - Le corbeau ordinaire est 117350, avec le lot 11703500.
  - 117351 est le `npcParamId` d'une seule partie de tous les MSB : `c1170_0001` de `m35_00_00_00` (Laboratoires),
    entité **3500781** (lecture des parties, § 10.1, étape 0).
- **Lot 11703510**, unique emplacement :
  - gemme 104000, catégorie 8 ;
  - `lotItemBasePoint01` = 1000, `lotItemNum01` = 1 ;
  - `getItemFlagId` = **53508100** (drapeau de lot) ;
  - aucun lot voisin (11703511, 11703512).
- **Événement m35 13500450** : lancé par l'événement 0 de m35 (ligne 209, `2000:0`, emplacement 3), avec les
  arguments (3500781, 53508100). Il est paramétré et repart au repos (rest 1) :
  1. si l'événement est déjà terminé : il désactive le corbeau (`2004:5`, entité, 0) et finit ;
  2. sinon, chez l'hôte seulement (`4:3`, `1003:5`), il attend que 53508100 s'allume, puis se termine.

  **Conséquence [déduit]** : une fois le lot pris, le corbeau disparaît au chargement suivant, pour le reste du cycle.
- 53508100 n'est lu nulle part ailleurs : aucun autre argument EMEVD ne le cite.

### 2.3 Pourquoi la rune revient [déduit]

Le drapeau de lot 53508100 est un drapeau de carte (plage `535xxxxx`), remis à zéro au NG+. Au cycle suivant, le
corbeau réapparaît et le moteur lui refait tomber le lot. Aucun drapeau persistant ne garde la trace de la rune déjà
obtenue.

### 2.4 La convention du jeu : Ludwig [vérifié]

Événement m34 13401800, lignes 34 à 37, à la mort de Ludwig :

```
1003:1  sauter 2 lignes si 6674 est allumé
2003:4  lot 3401800   (Soutien 2, getItemFlagId 6674)
1000:3  sauter 1 ligne
2003:4  lot 3401802   (Savoir de dément ×1, sans drapeau)
```

- 13401850 suit le même schéma : drapeau 6673, lots 3401850 et 3401852.
- Les récompenses de PNJ du jeu de base sont des paires de lots N / N+1 : la rune, puis un Savoir de dément. La paire
  56000 / 56001 donne une Sagesse du Grand.
- Le drapeau 6674 est un drapeau **global**. Le lot de repli n'a de sens que s'il survit au NG+ [déduit].
- 6813 survit au NG+ [vu par le joueur, kb `07-evenements.md`].
- **Le lot du corbeau n'a ni paire, ni drapeau global : c'est l'oubli.**

### 2.5 Objets [vérifié]

1500 Savoir de dément, 1501 Sagesse du Grand (`EquipParamGoods`).

### 2.6 Contraintes qui pèsent sur la conception [vérifié]

- **Standard bbmod v1** (`lib/bloodborne-formats/docs/bbmod/STANDARD.md`) :
  - `param` : champs **entiers** de lignes **existantes** (`set` / `max` / `min`) ;
  - `emevd` : événements **ajoutés**, et des lignes ajoutées à la fin de l'événement 0. Modifier un événement du jeu
    est interdit ;
  - `fmg` : textes ajoutés ;
  - **aucun ajout de ligne de param** (ce serait la version 2 du standard) ;
  - l'événement 0 de m35 (505 instructions) ne contient aucune instruction de fin interdite : on peut y ajouter des
    lignes.
- **Aucun lot « 1 Sagesse du Grand » sans drapeau** en 1.09. Les 158 lots qui donnent 1501 posent chacun le drapeau
  d'un trésor ou d'une récompense. En attribuer un marquerait ce trésor comme pris : exclu.
- **Possession d'une gemme** : les tests de possession du jeu (`3:4`, `3:16`) ne portent que sur le type 0 (arme) et
  le type 3 (objet), jamais sur une gemme. Une gemme est une instance générée. « Le joueur possède la rune » n'est donc
  pas testable de façon fiable : exclu. Relevé complémentaire du 2026-12-06 :
  - l'énumération 装備タイプ de `event/common.emedf.dcx`, celle du type de `3:4`, `3:16`, `2003:42` et `2003:43`, n'a
    que quatre valeurs : 0 arme, 1 armure, 2 accessoire, 3 objet ;
  - dans l'exécutable, la conversion type → catégorie d'objet (table `0x49250e0`, fonction `0x0203a3a0`, appelée par
    les dialogues) est bornée à 0..3 : un type hors bornes donne la catégorie arme. La catégorie d'une gemme (8 dans
    `ItemLotParam`, `0x8` dans l'inventaire de la sauvegarde) n'y figure pas ;
  - le gestionnaire de `3:16` côté événements n'a pas été localisé. La preuve reste indirecte, mais aucune valeur de
    type documentée ne désigne une gemme.
- **Rune portée** :
  - [vérifié] l'effet de Soutien (1) est le SpEffect **141000** (`GemeffectParam` 1141000, `speffectId`). Soutien (2)
    et (3) ont 141001 et 141002 : 141000 désigne Soutien (1) seule. Aucun autre param ne le cite (balayage des champs
    d'effet de toutes les tables), aucun EMEVD non plus ;
  - [vérifié] le jeu attend un SpEffect de rune sur le joueur par `4:5` : événement commun 6815, l. 2 et 6, SpEffect
    6142 de la rune de la Ligue ;
  - [déduit] deux dialogues testent 141000 parmi des effets de runes (121000, 131000…) : `t280322` (m28) et `t340508`
    (m34), fonction ESD 17, lue comme « le personnage porte ce SpEffect » ;
  - [à vérifier en jeu] que l'effet d'une rune de Caryll ordinaire (`categoryId` 1000041, `sortCategory` 1) soit posé
    sur le joueur comme celui d'une rune de serment (`categoryId` 0, `sortCategory` 2) n'a pas été observé : R10.
- **`2003:43` (アイテム直接入手, don direct d'objet)** :
  - arguments : type, id, premier drapeau d'une valeur d'événement, nombre de bits ; la quantité donnée est cette
    valeur ;
  - une seule occurrence dans le jeu : m21 12101021, ligne 23, objet 900, valeur sur 8 bits.
- **Drapeaux libres du registre** : le bloc `72100900-72100959` est entièrement pris par des réservations en attente
  (worktrees `registre-auto-sell` et `ecriture-esd-fmg` de bloodborne-formats). Que ce bloc survive au NG+ n'est pas
  établi non plus.

## 3. Conception

### 3.1 Options

| Option | Principe | Verdict |
|---|---|---|
| **B. Re-clé du lot** | `ItemLotParam[11703510].getItemFlagId` : 53508100 → **P**, drapeau persistant du mod. Le moteur pose P au ramassage de la rune et ne redonne plus le lot. Un événement de m35 refait la tenue de 53508100 et donne la Sagesse | **Recommandée** |
| A. Miroir de Ludwig | `NpcParam[117351].itemLotId_1` → -1. À la mort du corbeau, un événement donne `2003:4 11703510` ou la Sagesse selon P, et pose P | Repli si B échoue en recette (R4) |
| Événements seuls | Allumer 53508100 pour couper le butin du moteur | Rejetée : 13500450 se termine et fait disparaître le corbeau au rechargement suivant, sans récompense |
| Poids des emplacements de lot | Rune avec un drapeau d'emplacement, Sagesse en second emplacement | Rejetée : tirage non déterministe, la Sagesse pourrait tomber au premier cycle. **Repris le 2026-12-09 en option C** (§ 3.8) : l'événement ferme l'emplacement de la Sagesse au premier cycle |
| **C. Deux emplacements à drapeaux propres** | Rune (drapeau d'emplacement P) et Sagesse (drapeau d'emplacement Q) dans le lot 11703510 ; l'événement ouvre ou ferme Q au démarrage | **Retenue le 2026-12-09** (§ 3.8), remplace le don direct de B |
| Test de possession | `3:16` sur la gemme | Rejetée (§ 2.6) |
| Rune portée | `4:5` : SpEffect 141000 sur le joueur pendant que le corbeau vit ⇒ P | **Retenue, en complément de B** (§ 3.2) : seule trace lisible d'une rune prise sans le mod à un cycle antérieur |
| Numéro de cycle (`3:17`) | NG+ ⇒ Sagesse | Rejetée : un joueur qui n'a pas tué le corbeau en NG perdrait la rune |
| Lot 1501 existant | `2003:4` sur un lot de trésor | Rejetée : il pose le drapeau d'un trésor du jeu |

**Pourquoi B plutôt que A.**

- **Premier cycle identique au jeu** : la rune tombe au sol et se ramasse.
- **Mémoire écrite par le moteur** : P est posé au ramassage même si l'événement du mod ne tourne pas.
- **Dégradation sans gravité** (§ 3.7) : si l'événement est perdu, le corbeau ne donne plus rien en double. Avec A, la
  perte du param fait tomber deux récompenses à chaque cycle, et la perte de l'événement rend la rune introuvable.
- **Contrepartie** : B repose sur un comportement du moteur, « lot dont le drapeau est allumé ⇒ pas de butin ». Le
  jeu ne l'exerce pas pour ce corbeau, qui disparaît avant : R4 doit le vérifier.

### 3.2 Option B en détail

> **Remplacé en partie le 2026-12-09** : le point 1 du paquet, l'étape 5 de l'événement (don par `2003:43`) et la table
> d'états sont refaits par l'option C (§ 3.8), qui fait foi. La garde d'hôte, le pont, le choix de la branche au
> démarrage et la rune portée restent tels que décrits ici.

**Paquet bbmod `guidance-rune-fix`** :

1. `param` : `ItemLotParam`, ligne 11703510, `getItemFlagId: { "set": P }`. Aucune autre ligne ni autre champ.
2. `emevd` sur `event/m35_00_00_00.emevd.dcx` :
   - l'événement 0 du fragment : une ligne `2000:0` qui lance 13509990 ;
   - l'événement **13509990**, rest 1, comme 13500450.

**Événement 13509990.** Pseudo-code, chaque instruction copiée d'une instruction du jeu (§ 5) :

```
; 1. Hôte seul
4:3 + 1000:2, garde d'hôte du jeu    ; un client ne lit ni n'écrit rien, pas même le pont

; 2. Pont (sauvegardes d'avant le mod)
si 53508100 allumé :                 ; lot déjà pris ce cycle
    poser P                          ; la mémoire rattrape la rune prise sans le mod
    fin

; 3. Branche choisie AU DÉMARRAGE, sur P (pas d'attente sur P avant ce test)
si P allumé : aller à Sagesse        ; rune déjà obtenue à un cycle précédent

; 4. Premier exemplaire, sauf rune portée
attendre (P allumé)                  ; le moteur pose P quand le joueur ramasse la rune
      ou (SpEffect 141000 sur le joueur et 3500781 vivant)   ; Soutien (1) équipée avant la mort
si P allumé :                        ; ramassage
    poser 53508100
    fin
poser P                              ; rune portée : déjà obtenue. P allumé avant la mort, le moteur ne donne pas le lot

; 5. Sagesse
attendre la mort de 3500781          ; le moteur ne donne pas le lot (son drapeau P est allumé)
2003:43 objet 1501, valeur = P sur 1 bit   ; P allumé ⇒ quantité 1
poser 53508100                       ; 13500450 se termine, le corbeau disparaîtra au rechargement
fin
```

**Pourquoi la branche se choisit au démarrage.** Si le moteur posait le drapeau de lot à la mort plutôt qu'au
ramassage, un test fait à la mort lirait P allumé dès le premier cycle, et donnerait rune et Sagesse. Pendant la
session, P ne change que par le lot du corbeau, ou par l'événement lui-même quand la rune est portée. Le pont, lui,
finit l'événement. Le test au démarrage est donc exact.

**Pourquoi la rune portée n'est lue que dans l'attente, et que corbeau vivant** (ajout du 2026-12-06).

- *Dans l'attente* : le jeu ne lit l'effet d'une rune que dans une attente (événement commun 6815). Un test immédiat
  au démarrage, au chargement de la carte, pourrait passer avant que l'équipement ne pose ses effets.
- *Corbeau vivant* : le moteur décide du butin à la mort, sur le drapeau du lot. P posé avant la mort coupe la rune,
  comme à un cycle suivant. Une rune équipée **après** la mort ne compte pas : la rune tombée se ramasse, sans Sagesse
  en plus. Sinon, un joueur qui l'aurait déjà recevrait la rune au sol **et** la Sagesse.
- L'événement ne bascule donc jamais vers la Sagesse après la mort du corbeau.

**Pourquoi la garde d'hôte d'abord** (écart du 2026-12-06 sur la première rédaction, qui plaçait le pont avant). Le
pont lit 53508100 et écrit P : chez un client, ce serait lire et écrire dans les drapeaux de sa propre sauvegarde à
partir de l'état d'un monde qui n'est pas le sien. La garde en tête garantit qu'un client ne touche à rien. Un hôte
qui n'est jamais passé que comme client garde P éteint, ce qui est le cas « rune jamais obtenue » : il la recevra chez
lui.

**Table d'états**

| P | 53508100 | Situation | Comportement |
|---|---|---|---|
| éteint | éteint | 1er exemplaire | rune au sol (jeu) ; ramassage → P (moteur) → 53508100 (mod) → corbeau absent au rechargement |
| éteint | éteint | Soutien (1) portée, corbeau vivant (rune prise à un cycle antérieur sans le mod) | P posé (mod) ; mort → pas de rune (moteur), 1 Sagesse du Grand (mod), 53508100 → absent ensuite |
| éteint | allumé | rune prise ce cycle avant l'installation | pont : P posé ; corbeau absent (jeu) |
| allumé | éteint | cycle suivant (NG+…) | corbeau présent ; mort → pas de rune (moteur), 1 Sagesse du Grand (mod), 53508100 → absent ensuite |
| allumé | allumé | déjà traité ce cycle | rien ; corbeau absent |

**Rechargement ou repos avant la mort** : 53508100 reste éteint, le corbeau reste là et l'événement repart. C'est le
comportement du jeu.

### 3.3 Don de la Sagesse du Grand [à vérifier en jeu]

> **Tranché le 2026-12-09** (R4) : don reçu (1 → 2) mais **silencieux**. L'utilisateur ne veut ni message ajouté ni don
> direct : la Sagesse doit tomber au sol. Option C, § 3.8.

- Mécanisme retenu : `2003:43` de type 3 (objet), id 1501, valeur d'événement = P sur 1 bit. Dans cette branche, P est
  allumé, donc la quantité vaut 1, sans aucun autre drapeau.
- R4 doit établir trois choses :
  1. le joueur reçoit exactement 1 Sagesse du Grand ;
  2. la notification d'objet obtenu s'affiche ;
  3. rien d'autre ne change : lucidité, autres objets.
- **Arbre de décision.** Ne rien trancher seul, demander à l'utilisateur :
  - don correct et notifié : on garde ;
  - don correct mais silencieux : **demander**. Deux options :
    - (a) garder le don silencieux et afficher un message ajouté par `fmg`, `menu` FMG 30, textes réservés au
      registre ;
    - (b) étendre bbmod en version 2 pour ajouter des lignes de param (dans bloodborne-formats), ajouter un lot
      « 1501 ×1, sans drapeau » et utiliser `2003:4`, exactement comme Ludwig. Le changement porte sur le standard
      partagé par tous les mods ;
  - pas de don : passer à (b) avec l'accord de l'utilisateur, sinon arrêter.

### 3.4 Mémoire P [à vérifier en jeu, bloquant]

P doit remplir quatre conditions :

1. n'être référencé nulle part dans le jeu ;
2. être stocké dans la sauvegarde ;
3. **survivre au NG+** ;
4. tenir dans `getItemFlagId`, un s32 compris entre −10⁸ et 10⁸.

**Bloc proposé : `6730-6739`** (P = 6730 ; le reste de la dizaine est réservé, inutilisé).

- Il est dans la plage globale du jeu, celle de 6674 et 6813 (§ 2.4).
- Il est libre dans les fichiers [vérifié] :
  - arguments de tous les EMEVD (lus à chaque octet) et numéros d'événements ;
  - drapeaux `id + emplacement` de chaque `2000:0` ;
  - champs `*flag*` des 65 tables de param ;
  - empilements `0x82` + entier dans tous les ESD de `script/talk`.
- Autres dizaines libres : 6820, 6830 … 6880, 6920 … 6990.
- **MSB** [vérifié le 2026-12-06, étape 0] : les 2 709 MSB (cartes principales, DLC et donjons calice) lus entrée par
  entrée, int32 alignés. Aucune valeur de `6730-6739` dans les 24 cartes principales et DLC. Dans les donjons calice,
  290 valeurs. 250 sont des index : index de région (+0xC, égal au rang de l'entrée) et index de partie dans son type
  (+0x18 de l'en-tête lu par `msbb`). Les 40 autres valent 6736, jamais 6730 : +0x58 de l'en-tête de partie (4) et +0x8
  du bloc de type d'objet, même valeur pour 36 objets d'une même carte ; ce sont des masques de groupes d'affichage et
  un champ non-drapeau **[hypothèse]**, identifiés de mémoire de la structure. 6730 n'apparaît que comme index. La
  seule partie de `npcParamId` 117351 est `c1170_0001` de m35, entité 3500781.
- **Non couvert** : l'exécutable, risque résiduel.

Le bloc `721009xx` est plein (§ 2.6) et sa survie au NG+ est inconnue : écarté.

**Inscrire `6730-6739` au registre bbmod** comme nouveau bloc « drapeaux globaux, persistants au NG+ ».

### 3.5 Sauvegardes existantes

- Le pont (§ 3.2) couvre une rune prise dans le **cycle courant** avant l'installation.
- Une rune prise dans un **cycle antérieur** sans le mod ne laisse dans le jeu qu'une trace lisible : son effet,
  quand elle est **portée** (§ 2.6, ajout du 2026-12-06).
  - **Équipée** avant de tuer le corbeau : P est posé, le corbeau donne la Sagesse du Grand.
  - **Non équipée** : le corbeau la redonne une dernière fois, puis P est posé.
- **Limite documentée** (README, TECHNICAL, Nexus) : la simple possession n'est pas testable (§ 2.6). Le joueur qui
  installe le mod en cours de partie doit équiper la rune avant de tuer le corbeau.

### 3.6 Multijoueur

- Garde d'hôte du jeu (`4:3` + `1000:2`, § 5), en tête de l'événement : un client n'exécute rien, pas même le pont.
- Le butin d'un ennemi revient à l'hôte, comme dans le jeu.

### 3.7 Dégradation : un fichier du mod perdu ou écrasé

| Perdu | Effet avec B | Détection |
|---|---|---|
| `gameparam` (écrasé par un autre mod prêt à l'emploi) | Lot remis sur 53508100 : le bug du jeu revient. Après le pont, un cycle suivant donne rune **et** Sagesse | `status` : base changée, fusion périmée |
| `m35` emevd | Le moteur pose P, mais personne ne pose 53508100 : le corbeau revient sans rien donner. Ni doublon, ni rune perdue | idem |

> **Option C (§ 3.8)** : `gameparam` perdu, le lot du jeu revient, sans Sagesse, donc sans doublon. Événement perdu :
> les deux emplacements sont ouverts et la rune l'emporte (poids 1000 contre 1).

L'outil fusionne les deux fichiers ensemble. Le fichier prêt à l'emploi les livre ensemble, et son README dit qu'ils ne
se séparent pas.

### 3.8 Option C : la Sagesse tombe au sol (amendement du 2026-12-09)

**Décision [utilisateur, 2026-12-09].** R4 a donné la Sagesse (1 → 2), sans notification. Le corbeau doit la faire
**tomber au sol**, à la place de la rune, et non la donner directement. Le don direct (`2003:43`) disparaît.

**Faits [vérifié, params et PARAMDEF 1.09].**

- `ItemLotParam` a, en plus du drapeau du lot `getItemFlagId`, un drapeau par emplacement : `getItemFlagId01-08` (s32).
  Le PARAMDEF le décrit comme « drapeau d'acquisition propre, 0 : celui du lot » (別ザクザクフラグID, 取得済みフラグ…
  (0:共通使用)).
- Aucune des 9 720 lignes du jeu ne s'en sert. Son effet sur le tirage n'est pas observé : **[à vérifier en jeu,
  bloquant]** (C1, C2).
- Les champs touchés sont des entiers simples : `lotItemId02` et `lotItemCategory02` (s32), `lotItemBasePoint02`
  (u16, 0-2000), `lotItemNum02` (u8), `getItemFlagId01-02` (s32). Ils restent dans bbmod v1 (§ 2.6).
- Les lots du jeu qui donnent 1501 : catégorie 4, quantité 1.

**Paquet.**

1. `param` : `ItemLotParam` 11703510, six champs ; `getItemFlagId` reste 53508100 (celui du jeu) :

   | Champ | Jeu | Mod |
   |---|---|---|
   | `getItemFlagId01` | 0 (celui du lot) | P (6730) |
   | `lotItemId02` | 0 | 1501 |
   | `lotItemCategory02` | 0 | 4 (objet) |
   | `lotItemBasePoint02` | 0 | 1 |
   | `lotItemNum02` | 0 | 1 |
   | `getItemFlagId02` | 0 | Q (6731) |

2. `emevd` : l'événement 13509990, refait ci-dessous. Il ne donne plus rien.

**Poids 1 pour la Sagesse, 1000 pour la rune.** Si le moteur retire du tirage un emplacement dont le drapeau est allumé,
le poids ne compte pas : un seul emplacement reste ouvert, il tombe. S'il le compte comme « rien », la Sagesse seule
tomberait une fois sur 1001, et la rune seule toujours. S'il ignore ces drapeaux, la rune tombe. Un seul kill
distingue les trois cas (C1). Si l'événement manque (§ 3.7), les deux emplacements sont ouverts : la rune l'emporte.

**Événement 13509990** (rest 1). Il écrit P, Q et 53508100, et ne donne rien :

```
garde d'hôte (4:3 + 1000:2)
si 53508100 allumé : poser P ; fin              ; pont, inchangé
si P allumé : aller à Sagesse                   ; branche choisie au démarrage
poser Q                                         ; 1er exemplaire : emplacement de la Sagesse fermé, la rune seule peut tomber
attendre P ou 53508100 (ramassage : le moteur pose l'un ou l'autre)
      ou (SpEffect 141000 sur le joueur et 3500781 vivant)
si P ou 53508100 allumé : aller à Pris
poser P                                         ; rune portée, corbeau vivant : emplacement de la rune fermé
Sagesse :
éteindre Q                                      ; emplacement de la Sagesse ouvert, celui de la rune fermé par P
attendre Q ou 53508100 (ramassage de la Sagesse)
Pris :
poser P ; poser 53508100 ; fin                  ; 13500450 se termine, le corbeau disparaît au rechargement
```

- Le moteur pose, au ramassage, le drapeau de l'emplacement, celui du lot, ou les deux : on ne le sait pas.
  L'événement attend l'un ou l'autre, puis pose les deux.
- Une Sagesse tombée mais pas ramassée, puis un repos : 53508100 reste éteint, le corbeau revient et la Sagesse retombe.
  C'est le comportement du jeu pour la rune (R3).
- Q (6731) est le 2e drapeau du bloc réservé `6730-6739` : pas de nouvelle réservation.

**Table d'états (option C).**

| P | 53508100 | Situation | Comportement |
|---|---|---|---|
| éteint | éteint | 1er exemplaire | Q posé ; rune au sol ; ramassage → P, 53508100 |
| éteint | éteint | Soutien (1) portée, corbeau vivant | Q posé, puis P posé et Q éteint ; mort → Sagesse au sol ; ramassage → 53508100 |
| éteint | allumé | rune prise ce cycle avant l'installation | pont : P posé ; corbeau absent |
| allumé | éteint | cycle suivant | Q éteint ; mort → Sagesse au sol ; ramassage → 53508100 |
| allumé | allumé | déjà traité ce cycle | rien ; corbeau absent |

**Dégradation (§ 3.7).** Le `gameparam` perdu : le lot du jeu revient, c'est le bug du jeu, sans doublon. L'événement
perdu : les deux emplacements sont ouverts, la rune l'emporte (poids 1000 contre 1), 53508100 n'est posé que si le
moteur le pose.

**Recette de l'option C** (sauvegarde HexAnti, corbeau remis entre deux essais par édition de la sauvegarde, copie
faite avant chaque écriture) :

| # | Situation | Attendu | Relevé dans la sauvegarde |
|---|---|---|---|
| C1 | P allumé, corbeau vivant | La Sagesse tombe au sol et se ramasse, avec la notification du ramassage. Pas de rune | Avant ramassage : Q, 53508100. Après : Q ou 53508100, puis 53508100 ; Sagesse +1 |
| C2 | P éteint, Soutien (1) **non équipée** | La rune tombe et se ramasse. Pas de Sagesse | Avant ramassage : P doit rester éteint. Après : P, 53508100 |
| C3 | Après C1 ou C2, repos à une lampe | Corbeau absent | — |

**Échec** : C1 donne la rune ou rien, ou C2 allume P avant le ramassage. Arrêter, et remonter à l'utilisateur. Le repli
est un lot enchaîné 11703511 (Sagesse, drapeau Q), comme les chasseurs du jeu (rune en N, Savoir de dément en N+1). Il
demande d'ajouter une ligne de param, donc d'étendre bbmod en version 2.

**Résultat [vu par le joueur, vérifié dans la sauvegarde, bbport, 2026-12-09]** : C1 passe. La Sagesse est tombée au
sol à la place de la rune et s'est ramassée ; Sagesse du Grand 3 → 4 ; P, Q, 53508100, 13500453 et 13509990 allumés.
Le moteur tient donc compte du drapeau d'un emplacement dans le tirage. C2 : déclaré joué par l'utilisateur.

**Repris le 2026-12-09** : § 4, § 5, § 6 point 1, § 7 et § 8 ci-dessous, README, TECHNICAL, CHANGELOG, et la page Nexus
(« gives » → « drops »).

## 4. Identifiants

| Quoi | Valeur | Statut |
|---|---|---|
| Paquet bbmod | `guidance-rune-fix` | [décision] |
| Événements m35 | `13509990-13509999` (13509990 utilisé) | libre dans le jeu [vérifié] ; 13509980-89 = `unrestricted-summon` (en attente) ; à inscrire au registre |
| Drapeaux | `6730-6739` (P = 6730, Q = 6731) | libre [vérifié] ; persistance [à vérifier en jeu] ; à inscrire au registre |
| Drapeau du jeu écrit | 53508100 (drapeau de lot du corbeau) | écrit seulement quand le jeu l'écrirait : rune ou Sagesse ramassée |
| Ligne de param modifiée | `ItemLotParam` 11703510 : `getItemFlagId01` (P) et l'emplacement 2 (Sagesse, drapeau Q), six champs (§ 3.8) | seule modification du jeu ; `getItemFlagId` reste 53508100 |
| SpEffect lu | 141000 (Soutien (1) portée) | lu seulement, dans l'attente du premier exemplaire ; propre à Soutien (1) [vérifié] |
| Textes | aucun (sauf repli 3.3 a) | — |

`src/GuidanceRuneFix/ModIds.cs` porte ces réservations ; `Events/GameIds.cs` porte les identifiants du jeu.

## 5. Règles d'écriture des événements (comme Madaras forever)

- Chaque instruction écrite copie l'encodage d'une instruction du jeu, et cite son événement et sa ligne
  (`EventCodeTests`). Sources :

| Instruction | Rôle | Source dans le jeu |
|---|---|---|
| `1003:1` | sauter si drapeau | m34 13401800 l. 34 |
| `1003:2` | finir si drapeau | m34 13404800 l. 0 |
| `1003:101`, `1014:x` | saut vers une étiquette sur un drapeau (type 0) | m34 13401800 l. 0 (drapeau éteint) et 8 ; m32 13200102 l. 0 (drapeau allumé). **Pas** 13500450 l. 0, de type 2 |
| `4:3` + `1000:2` | garde d'hôte : finir si le joueur n'est pas l'hôte (groupe 15) | événement commun 7100 l. 8-9 ; `4:3` aussi m35 événement 0 l. 1. 201 gardes de cette forme dans le jeu |
| `4:0` | mort de l'entité ; entité vivante | m34 13401800 l. 9 ; m22 12200131 l. 2 |
| `4:5` | SpEffect sur le joueur | événement commun 6815 l. 2 (groupe 1) et 6 (groupe −1) |
| `3:0` | drapeau dans un groupe ; dans un groupe OU | m35 13500450 l. 6 ; événement commun 6815 l. 5 |
| `0:0` | attendre le groupe ; groupe ET dans un groupe OU ; attendre un groupe OU | m34 13401800 l. 10 ; événement commun 9220 l. 17 ; événement commun 6815 l. 7 |
| `2003:2` | poser un drapeau ; éteindre un drapeau | m34 13401800 l. 38 ; m34 événement 0 l. 33 |
| `1000:3`, `1000:4` | saut, fin | m34 13401800 l. 36, 51 |
| `2000:0` | lancement | m35 événement 0 l. 209 |

- **Garde d'hôte** [vérifié] : dans 13500450, `4:3` (l. 4) met « le joueur est l'hôte » dans le groupe 1, que
  l'attente de la l. 7 exige, et `1003:5` (l. 5) saute le test du drapeau selon l'état multijoueur : un client y attend
  sans fin, l'événement ne se termine pas. Le mod prend la forme dominante du jeu, `4:3` + `1000:2` (fin immédiate
  hors hôte), et vérifie en R7 qu'un client ne reçoit rien.
- Invariant : l'événement n'écrit **que** P, Q et 53508100, et ne donne rien : la rune et la Sagesse tombent du lot
  (`CrowEventTests`). Depuis le 2026-12-09, il n'emploie plus `2003:43` (don direct, m21 12101021 l. 23).

## 6. `GameCheck` : refus d'écrire si le jeu diffère

Rien n'est écrit si l'un de ces points ne vaut pas exactement le relevé du § 2. C'est le cas d'une autre version du
jeu, ou d'un mod qui a changé ces éléments.

1. `ItemLotParam` 11703510 :
   - emplacement 1 : gemme 104000, catégorie 8, poids 1000, quantité 1 ;
   - emplacements 2 à 8 vides ;
   - `getItemFlagId` 53508100, `getItemFlagId01-08` à 0 (chaque emplacement suit le drapeau du lot).
2. `NpcParam` 117351 : `itemLotId_1` vaut 11703510, `itemLotId_2..6` valent -1.
3. `GemGenParam` 104000 : effet 1141000, type 1. C'est bien Soutien (1). `GemeffectParam` 1141000 : `speffectId`
   141000, l'effet que l'événement lit (§ 2.6).
4. `EquipParamGoods` 1501 existe.
5. m35 :
   - l'événement 0 contient le `2000:0` qui lance 13500450 avec (3500781, 53508100) ;
   - 13500450 est identique, instruction pour instruction, à la référence.
6. P n'est référencé ni par la base des EMEVD, ni par les champs `*flag*` de la base de `gameparam`. Cela détecte un mod
   hors registre.
7. Aucun événement de `13509990-13509999` dans la base m35 (le fusionneur le vérifie aussi).

## 7. Tests automatisés (xUnit, warnings = erreurs)

- `EventCodeTests` : chaque encodage est identique à l'instruction du jeu citée.
- `CrowEventTests` :
  - drapeaux écrits = {P, Q, 53508100} ; aucun objet donné ;
  - Q posé avant la première attente, éteint juste après l'étiquette Sagesse ;
  - branche choisie avant toute attente ; ensuite, les sauts ne mènent qu'à Pris ;
  - rune portée lue dans le même groupe ET que « corbeau vivant », et seulement dans l'attente du premier exemplaire ;
  - chaque chemin se termine ;
  - rest = 1 ;
  - déroulé simulé de chaque état du § 3.8, rune portée ou non, équipée avant ou après la mort, pour chaque façon dont
    le moteur peut poser ses drapeaux au ramassage (drapeau de l'emplacement, du lot, ou les deux) ; jamais deux
    emplacements ouverts à la fois.
- `PackageBuilderTests` :
  - `bbmod.json` : standard 1, id, version, `reserves` (`events` 13509990-13509999, `eventFlags` 6730-6739) ;
  - exactement deux modifications : le `param` du § 3.8 (six champs du lot 11703510, pas `getItemFlagId`) et le
    fragment `emevd` m35 (événement 0 = une ligne).
- `GameCheckTests` : chaque altération du § 6 est refusée (données synthétiques).
- **Tests sur le jeu** (`BB_GAME_DIR` ou `local.settings.json`, ignorés sans dump) :
  - `GameCheck` passe sur la 1.09 ;
  - après fusion sur le dump, les événements du jeu dans m35 sont identiques octet pour octet, et l'événement 0 gagne
    exactement une ligne ;
  - dans `gameparam`, toutes tables comparées, seuls les six champs du § 3.8 diffèrent, chacun de 0 à sa valeur ; le
    drapeau du lot reste 53508100.
- **Fichier prêt à l'emploi** (`release/tests` ou Pester, comme Madaras) :
  - contenu = `event/m35_00_00_00.emevd.dcx`, `param/gameparam/gameparam.parambnd.dcx` et `README.txt` ;
  - séparateurs `/`, aucun exécutable ;
  - empreintes des sources conformes à `release/ready/sources-1.09.json`.
- Publieur Nexus : les tests Python de Madaras, repris.

## 8. Recette en jeu (par l'utilisateur, sous bbport puis shadPS4)

Toujours sur des **copies** de sauvegardes. Lire P et 53508100 avec `kb/outils/save/save_state.py`. L'outil ne lit
aujourd'hui que le bloc `72100000+` : l'étendre au bloc global, ou s'en tenir à l'effet observé en jeu.

| # | Situation | Attendu |
|---|---|---|
| R1 | P éteint, corbeau vivant | La rune Soutien (1) tombe au sol et se ramasse, sans Sagesse. Ensuite P est allumé, et le corbeau est absent après un repos |
| R2 | P éteint, repos ou rechargement avant de tuer | Le corbeau est toujours là |
| R3 | P éteint, tuer sans ramasser, repos | Comme le jeu : le corbeau revient et la rune retombe. **P doit rester éteint.** S'il s'allume (le moteur pose le drapeau à la chute, pas au ramassage), la rune serait perdue pour tous les cycles : remonter à l'utilisateur |
| R4 | **P allumé**, corbeau vivant | Aucune rune ne tombe : une Sagesse du Grand tombe au sol et se ramasse, avec la notification du ramassage (C1). Corbeau absent après un repos ; présent si on recharge avant de le tuer |
| R5 | Sauvegarde sans le mod, corbeau déjà tué ce cycle | Après installation et passage aux Laboratoires, P est allumé (pont) |
| R6 | Désinstallation | Comportement du jeu rétabli, sauvegarde valide, P reste allumé (sans effet) |
| R7 | Co-op, en client chez un autre joueur | Rien pour le client, comme dans le jeu. P du client reste éteint |
| R8 | **P allumé, passage en NG+** | P toujours allumé en NG+, puis R4 |
| R9 | Ludwig | Rune Soutien (2) ou Savoir de dément : inchangé |
| R10 | **P éteint, Soutien (1) équipée** (obtenue à un cycle antérieur sans le mod), corbeau vivant | Comme R4 : aucune rune ne tombe, la Sagesse du Grand tombe. P allumé. Variante : rune équipée seulement **après** la mort, avant le ramassage → la rune se ramasse, pas de Sagesse. **Si la rune tombe malgré la rune portée** : l'effet n'est pas posé sur le joueur, ou pas lu ; remonter à l'utilisateur |

- **Sonde de test** (non livrée) : un paquet bbmod temporaire qui pose P au chargement de m35. Il permet de jouer R4
  sans attendre un NG+. R8 exige un vrai passage en NG+ : demander à l'utilisateur une copie de sauvegarde d'avant le
  boss final.
- **Échec de R3 ou de R4** (P posé sans ramassage, ou rune qui tombe malgré P) : remonter à l'utilisateur (repli du
  § 3.8 : lot enchaîné, bbmod v2 ; ou option A, § 3.1). Les tests et la doc suivent.
- **Vu en jeu** (bbport, 2026-12-09) : R1 (2026-12-06, avec le lot re-clé de l'option B ; sous l'option C, déclaré par
  l'utilisateur) et R4 sous l'option C (C1).

## 9. Structure du dépôt

Gabarit : `..\bloodborne-mod-madaras-forever`, le plus proche (param et événement de carte, standard bbmod, fichier
prêt à l'emploi, Nexus). « copié » = repris tel quel, noms adaptés ; « adapté » = logique à réécrire ; « nouveau » =
propre au mod.

```
.gitattributes                    copié (binaire : dcx, param, emevd… ; CRLF : .cmd, release/files/*.txt)
.gitignore                        copié (bin/, obj/, artifacts/, out/, local.settings.json, docs/images/src/captures/)
.gitmodules                       lib/bloodborne-formats @ 2882fa4 (pin des mods actuels)
.github/
  ISSUE_TEMPLATE/bug_report.yml   copié
  dependabot.yml                  copié
  workflows/ci.yml                adapté (build, test, package, notes, release, nexus check)
  workflows/codeql.yml            copié
  workflows/nexus.yml             copié
BloodborneGuidanceRuneFix.slnx    nouveau
Directory.Build.props             copié (<Version>1.0.0</Version>, <Product>Bloodborne — Guidance Rune Fix</Product>)
Directory.Packages.props, global.json, nuget.config, local.settings.example.json   copiés
CHANGELOG.md                      nouveau (## [1.0.0] - <date>)
CLAUDE.md                         posé avec la spec, tenu à jour
CONTRIBUTING.md, SECURITY.md      adaptés
LICENSE                           MIT
README.md, README.fr.md           nouveaux (anglais et français tenus ensemble)
docs/
  SPEC.md                         ce document
  TECHNICAL.md, TECHNICAL.fr.md   nouveaux, sur le modèle de Madaras (faits, ce que le mod ajoute, sécurité, limites, vérifié en jeu, CLI)
  images/                         agent visuels (§ 10.2)
  nexus/                          agent visuels (§ 10.2)
lib/bloodborne-formats            sous-module
release/
  .python-version, archive.ps1, notes.ps1, package.ps1     copiés
  ready.ps1                       adapté (deux fichiers : m35 emevd et gameparam)
  ready/README.txt                nouveau ; ready/sources-1.09.json : SHA-256 des deux sources du dump
  files/                          copié (install/status/uninstall × bbport/shadps4 .cmd, README.txt), noms adaptés
  nexus.json                      adapté (page, modId, fileId à null jusqu'à la création de la page)
  nexus/*.py, tests/*.py          copiés
src/GuidanceRuneFix/
  GuidanceRuneFix.csproj          AssemblyName bb-guidance-rune-fix
  Program.cs                      adapté : install | status | uninstall <bbport|shadps4>, build --game --out
  LocalSettings.cs, ModException.cs                      copiés
  ModIds.cs                       nouveau (§ 4)
  Events/GameIds.cs               nouveau (§ 2)
  Events/GameCheck.cs             nouveau (§ 6)
  Events/EventCode.cs             adapté (seulement les instructions du § 5)
  Events/CrowEvent.cs             nouveau (§ 3.2)
  Packaging/PackageBuilder.cs     adapté (param et emevd)
  Deployment/BbportInstall.cs     copié
tests/GuidanceRuneFix.Tests/      EventCodeTests, CrowEventTests, GameCheckTests, PackageBuilderTests, MergedGameTests
```

**Ne jamais versionner** :

- un fichier du jeu, un extrait binaire, ou une sortie générée (`out/`, `artifacts/`) ;
- une capture du jeu (© FromSoftware / SIE) : elles vont dans `docs/images/src/captures/`, gitignoré, et sont citées
  dans `CREDITS.md`.

**Outil** : `bb-guidance-rune-fix`, Windows x64, autonome, .NET 10, mêmes options et même détection de dossiers que
Madaras forever.

## 10. Workflow

### 10.1 Agent de développement

**Branche** `feat/correctif-rune-soutien`, worktree
`..\bloodborne-mod-soutien-rune-patch-worktrees\correctif-rune-soutien`. Périmètre : tout le dépôt **sauf**
`docs/images/**` et `docs/nexus/**`.

**Prérequis** : `docs/SPEC.md` et `CLAUDE.md` sont commités sur `main` avant de créer les worktrees. Un worktree part
de `main` et ne verrait pas des fichiers non commités.

0. **Vérifications sur fichiers, avant tout code.** Consigner chaque résultat dans le journal kb.
   1. Lire les MSB :
      - dans m35, la partie de l'entité 3500781 a le `npcParamId` 117351, et aucune autre partie ne l'utilise ;
      - dans toutes les cartes, aucun champ drapeau ne vaut P ou ne tombe dans sa dizaine (§ 3.4).
   2. Relancer le relevé de liberté de P et de 13509990-99, sur le dump et sur les worktrees `registre-*`.
   3. Inscrire les réservations dans un worktree de bloodborne-formats :
      `..\bloodborne-formats-worktrees\registre-guidance-rune-fix`, branche `docs/registre-guidance-rune-fix`.
      Commiter là-bas, **ne pas pousser** sans accord.
   4. **Demander tout de suite à l'utilisateur** une copie de sauvegarde d'avant le boss final, pour R8.
1. **Échafaudage** depuis Madaras (§ 9). `dotnet build` et `dotnet test` verts, CI comprise.
2. **Événement et paquet minimal** : `CrowEvent`, `EventCode` et `build --game --out`, avec leurs tests (§ 5 et 7).
3. **Sonde, puis recette décisive avec l'utilisateur** dès que le paquet minimal se construit :
   - R3, R4 et R8 décident entre B et A ;
   - R4 décide du don de la Sagesse (§ 3.3).

   S'arrêter et **demander** à chaque point de décision : § 3.3, et l'échec de R3, R4, R8 ou R10. Ne pas construire la
   suite sur un design non confirmé.
4. **`GameCheck`, CLI complète et fusion** : `install`, `status`, `uninstall` pour bbport et shadPS4 ; tests sur le
   dump. Puis le reste de la recette (R1 à R10).
5. **Docs** : README (EN et FR), TECHNICAL (EN et FR) avec une section « Vérifié en jeu » qui ne liste que ce que
   l'utilisateur a vu, CHANGELOG, CONTRIBUTING, SECURITY.
6. **Release** : comme Madaras. `<Version>` et sa section CHANGELOG arrivent sur `main`, la CI publie la release
   GitHub. Le fichier prêt à l'emploi se construit sur le poste avec `release/ready.ps1 -Upload`, puis part sur Nexus
   par le workflow. Jamais en CI.

**Définition de fini** :

- build et tests verts (warnings = erreurs), sans dump comme avec ;
- recette R1 à R10 passée sous bbport, R1 et R4 au moins sous shadPS4 ;
- docs à jour ;
- réservations inscrites au registre (worktree) ;
- journal kb à jour ;
- aucun fichier du jeu dans git.

### 10.2 Agent visuels / Nexus

**Branche** `docs/visuels-nexus`, worktree `..\bloodborne-mod-soutien-rune-patch-worktrees\visuels-nexus`.
Périmètre : **`docs/images/**` et `docs/nexus/**` seulement**. Il peut démarrer tout de suite sur le contrat figé
ci-dessous.

**Contrat figé** (le changer = mettre à jour cette spec d'abord) :

| Élément | Valeur |
|---|---|
| Nom du mod (Nexus, anglais) | **Guidance Rune Fix** |
| Nom français | Correctif de la rune Soutien |
| Paquet / outil | `guidance-rune-fix` / `bb-guidance-rune-fix` |
| Archive outil (GitHub seulement) | `bb-guidance-rune-fix-<version>-win-x64.zip` |
| Fichier Nexus (unique, prêt à l'emploi) | `bb-guidance-rune-fix-<version>-ready-1.09.zip`, nom affiché `Guidance Rune Fix <version> (game 1.09)` |
| Première version | 1.0.0 |
| Promesse | The Carrion Crow of the Research Hall gives Guidance (1) once per save. On later playthroughs (NG+), it gives a Great One's Wisdom instead, the way the game already turns a repeat of Ludwig's Guidance into insight. |
| Limites à afficher | rune obtenue dans un cycle antérieur, sans le mod : redonnée une dernière fois ; le fichier prêt à l'emploi remplace `gameparam`, donc il est incompatible avec un autre fichier prêt à l'emploi qui le remplace aussi (passer par l'outil pour combiner) ; patch 1.09 seulement ; bbport (en ligne) et shadPS4 |
| Installation | « Ready to use » (Nexus ou GitHub), « With the tool » (GitHub), et Bloodborne Legendary Run comme les autres mods |

**Livrables** :

- `docs/images/src/*.html`, `common.css`, `vendor/` et `render.ps1` : pipeline copié de Madaras, polices et ornements
  compris.
- PNG en 1920 × 1080 :
  - `cover.png` : le corbeau, la rune Soutien et la Sagesse du Grand ;
  - `banner.png` : titre et promesse ;
  - `how-it-works.png` : trois colonnes : NG → rune ; NG+ sans le mod → rune en double ; NG+ avec le mod → Sagesse
    du Grand ;
  - `install.png` ;
  - `legendary-run.png` : hors galerie, pied de description.
- `docs/images/CREDITS.md` : provenance de chaque image du jeu. Captures **réelles uniquement**, jamais simulées.
  Masquer les chemins personnels.
- `docs/nexus/summary.txt` (≤ 350 caractères), `description.bbcode`, `ready-description.txt` (≤ 255 caractères).
- `docs/nexus/README.md` : procédure de création de la page et champs du formulaire, sur le modèle de Madaras.
  Catégorie : *Bug Fixes* si Bloodborne la propose, sinon *Gameplay*.

**Contraintes** :

- textes joueurs en anglais ;
- aucun fichier du jeu versionné ;
- crédits FromSoftware / SIE via bloodborne-wiki.com, et lien vers le dépôt dans la description ;
- ne pas toucher `README*`, `release/`, `src/` ;
- après la fusion du dev : vérifier que noms, version et limites concordent avec README, CHANGELOG et `release/nexus.json`.

### 10.3 Conventions communes

- Conventional Commits en français, avec les scopes du `CLAUDE.md`. Une branche = un sujet, partie de `main` et rendue
  par PR.
- **Aucune mention d'IA** dans les commits, PR et docs : ni trailer `Co-Authored-By`, ni « Generated with ».
- Worktrees dans `..\bloodborne-mod-soutien-rune-patch-worktrees\<nom>`, avec `git worktree add` explicite.
- Base de connaissance partagée : `..\bloodborne-mod-auto-from-storage\kb\` (locale, gitignorée), journal
  `kb/journal/2026-12-06-soutien-rune-patch.md`. Y consigner chaque fait nouveau, marqué [vérifié] ou [hypothèse].
- Lecture seule sur le dump (`gameDir` de `local.settings.json`, ou `BB_GAME_DIR`) et sur bbport. Seule exception : la fusion `zz-bbmod`,
  écrite par la bibliothèque.

## 11. Points ouverts

| # | Question | Qui tranche | Quand |
|---|---|---|---|
| 1 | P = 6730 survit-il au NG+ ? (R8) | recette | avant la 1.0.0 |
| 2 | Le moteur ignore-t-il un lot dont le drapeau est allumé ? (R4) | **tranché** : oui (R4, 2026-12-09) ; et un emplacement dont le drapeau est allumé (C1) | — |
| 2b | Le moteur pose-t-il le drapeau de lot au ramassage, et non à la chute ? (R3) | recette ; sinon option A | avant la 1.0.0 |
| 3 | `2003:43` notifie-t-il le don ? (§ 3.3) | **tranché** : non ; la Sagesse tombe au sol (option C, § 3.8) | — |
| 4 | Sagesse du Grand (choix utilisateur) ou Savoir de dément (convention du jeu pour Ludwig) | utilisateur, déjà tranché : Sagesse | — |
| 5 | Pousser les réservations du registre (sous-module) | utilisateur | à la release |
| 6 | L'effet d'une rune de Caryll portée est-il posé sur le joueur, et lu par `4:5` ? (R10) | recette ; sinon utilisateur (retrait de la rune portée, ou limite § 3.5 seule) | avant la 1.0.0 |
