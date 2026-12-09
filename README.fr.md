<p align="center">
  <a href="https://bloodborne-legendary-run.com"><img src="docs/images/blr-logo.png" alt="Bloodborne Legendary Run" width="128"></a>
</p>

<h1 align="center">Guidance Rune Fix</h1>

<p align="center">
  <i>Un mod Bloodborne pour <b>bbport</b> et <b>shadPS4</b> — par <a href="https://bloodborne-legendary-run.com">Bloodborne Legendary Run</a></i>
</p>

<p align="center"><a href="README.md">English</a> · <b>Français</b></p>

<p align="center">
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/actions/workflows/ci.yml"><img src="https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <a href="https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest"><img src="https://img.shields.io/github/v/release/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch?color=8a0303&labelColor=131718" alt="Dernière release"></a>
  <img src="https://img.shields.io/badge/Bloodborne-PS4%201.09-8a0303?labelColor=131718" alt="Bloodborne PS4 1.09">
  <img src="https://img.shields.io/badge/runs%20on-bbport%20%C2%B7%20shadPS4-9c7c4a?labelColor=131718" alt="Tourne sous bbport et shadPS4">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-dbd9d5?labelColor=131718" alt="Licence : MIT"></a>
</p>

<p align="center"><img src="docs/images/banner.png" alt="Guidance Rune Fix — le Corbeau charognard des Laboratoires fait tomber la rune Soutien (1) une fois par sauvegarde" width="100%"></p>

<p align="center">
  Le Corbeau charognard des Laboratoires fait tomber la rune Soutien (1) une fois par sauvegarde.<br>
  <b>Aux cycles suivants, une Sagesse du Grand à la place.</b>
</p>

<p align="center"><img src="docs/images/how-it-works.png" alt="Nouvelle partie : le corbeau fait tomber la rune Soutien (1) ; NG+ sans le mod : la même rune de nouveau ; NG+ avec le mod : une Sagesse du Grand" width="100%"></p>

Dans le jeu, le Corbeau charognard des Laboratoires fait tomber la rune de Caryll Soutien (1) à chaque cycle, même
quand tu l'as déjà : son butin dépend d'un drapeau que le NG+ efface. Ailleurs, le jeu transforme une rune déjà obtenue
en lucidité (la rune Soutien (2) de Ludwig devient un Savoir de dément). Avec le mod, le corbeau fait tomber la rune
Soutien (1) **la première fois** que tu le tues dans une sauvegarde, comme dans le jeu ; à **chaque cycle suivant**, il
fait tomber **une Sagesse du Grand** à la place, qui se ramasse comme la rune. Tu as déjà la rune avant d'installer le
mod ? **Équipe-la** avant de tuer le corbeau : il fait tomber la Sagesse tout de suite.

Il change une ligne des params du jeu (le butin du corbeau, qui gagne la Sagesse) et ajoute un événement aux
Laboratoires : il reste actif en ligne sous bbport. L'outil le livre sous forme de paquet
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) : fusionné avec tes
autres mods bbmod dans `zz-bbmod`, par-dessus les fichiers que le jeu charge, au lieu de les remplacer.

> Vu en jeu sous bbport : la rune au premier kill, la Sagesse à un cycle suivant. Le reste de la recette est listé dans
> la [fiche technique](docs/TECHNICAL.fr.md#vérifié-en-jeu-vu-par-le-joueur).

## Installer

<p align="center"><img src="docs/images/install.png" alt="Deux façons d'installer : prêt à l'emploi depuis GitHub ou Nexus Mods, ou avec l'outil depuis GitHub" width="100%"></p>

Nécessite **bbport** ou **shadPS4** et Bloodborne PS4 (CUSA03173, version 1.09). Choisis **une seule cible par jeu** :
bbport charge aussi le dossier `<jeu>-mods` de shadPS4. Deux façons :

### 1. Prêt à l'emploi, depuis GitHub ou Nexus Mods

Le mod déjà construit pour la version 1.09 : `bb-guidance-rune-fix-<version>-ready-1.09.zip` dans la
[dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest), ou le même
fichier sur Nexus Mods. C'est une simple archive, sans exécutable : le fichier d'événements des Laboratoires et le
fichier des params du jeu, avec les changements du mod. **Les deux fichiers vont ensemble.**

- **bbport** : extrais-la dans le dossier `mods` de bbport pour obtenir `mods\GuidanceRuneFix\dvdroot_ps4`, puis
  relance le jeu : bbport active seul le nouveau dossier.
- **shadPS4** : copie `GuidanceRuneFix\dvdroot_ps4` dans `<jeu>-mods` pour obtenir `<jeu>-mods\dvdroot_ps4`, le
  dossier voisin du dossier du jeu (pour `D:\Jeux\CUSA03173` : `D:\Jeux\CUSA03173-mods`), puis relance le jeu.

Il remplace tout le fichier des params du jeu : un autre mod prêt à l'emploi qui remplace aussi
`gameparam.parambnd.dcx` (ou les événements des Laboratoires) l'écrase, ou est écrasé. Avec de tels mods, prends
l'outil.

### 2. Avec l'outil, depuis GitHub

L'outil construit le mod depuis **ton propre dump** et le fusionne avec tes autres mods
[bbmod](https://github.com/LINDECKER-Charles/bloodborne-formats/blob/main/docs/bbmod/STANDARD.md) dans `zz-bbmod`,
par-dessus les fichiers que le jeu charge. Windows seulement.

1. **Extrais** `bb-guidance-rune-fix-<version>-win-x64.zip` de la
   [dernière release](https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest) où tu
   veux — **pas** dans le dossier `mods` de bbport.
2. **Ferme le jeu**, puis **double-clique** le script de ta cible ; il affiche les dossiers retenus.
   - **bbport** : `install-bbport.cmd`. Il trouve bbport au-dessus du jeu que lance son launcher ; sinon, glisse ton
     dossier bbport (celui qui contient `Bloodborne.exe`) sur le script.
   - **shadPS4** : glisse le dossier du jeu lancé par shadPS4 (celui qui contient `eboot.bin`) sur
     `install-shadps4.cmd`.
3. **Lance le jeu.** Sous bbport, garde `zz-bbmod` en dernier dans « Mods & patches ».

L'outil refuse de s'installer par-dessus le fichier prêt à l'emploi : retire-le d'abord. Voir la
[ligne de commande](docs/TECHNICAL.fr.md#ligne-de-commande) pour toutes les options.

> Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis ce dépôt par GitHub
> Actions et ne se connecte jamais à internet. Autres systèmes :
> [compiler depuis les sources](docs/TECHNICAL.fr.md#développement). Pour vérifier le téléchargement :
> [vérifier une release](SECURITY.md#verify-a-release).

## Désinstaller

- **Prêt à l'emploi** : supprime `mods\GuidanceRuneFix` (bbport), ou les deux fichiers copiés dans
  `<jeu>-mods\dvdroot_ps4` (shadPS4), puis relance le jeu.
- **Avec l'outil** : ferme le jeu, puis double-clique `uninstall-bbport.cmd` ou `uninstall-shadps4.cmd` (ou lance
  `bb-guidance-rune-fix uninstall bbport|shadps4`) : le mod est retiré et tes autres mods bbmod refusionnés.
  `status-bbport.cmd` / `status-shadps4.cmd` montrent ce que contient la fusion.

Le comportement du jeu revient et ta sauvegarde reste valide.

## À savoir

<table>
  <tr>
    <td width="50%" valign="top"><b>Un cycle antérieur</b><br>Une rune Soutien (1) obtenue dans un cycle antérieur
    sans le mod ne laisse aucune trace que le mod puisse lire, sauf si tu la portes : équipée avant de tuer le corbeau,
    elle te vaut la Sagesse. Non équipée, le corbeau la fait retomber une dernière fois, puis le mod s'en souvient.
    Une rune prise dans le cycle en cours avant le mod est retenue.</td>
    <td width="50%" valign="top"><b>En ligne</b><br>Seuls des fichiers locaux du jeu changent, rien n'est envoyé au
    serveur. Aucun patch de l'exécutable. En co-op, le butin du corbeau revient à l'hôte, comme dans le jeu.</td>
  </tr>
  <tr>
    <td valign="top"><b>Autres mods</b><br>Avec l'outil, les mods bbmod sont fusionnés ensemble dans
    <code>zz-bbmod</code>. Un mod qui remplace les mêmes fichiers hors bbmod peut l'écraser : garde
    <code>zz-bbmod</code> en dernier.</td>
    <td valign="top"><b>Fichiers du jeu</b><br>Aucun dans ce dépôt : l'outil construit le mod depuis ton propre dump,
    et refuse d'écrire quoi que ce soit si ton jeu diffère de ce qu'il attend. Le fichier prêt à l'emploi est construit
    de la même façon, depuis la version 1.09.</td>
  </tr>
</table>

## Fiche technique

Fonctionnement, contrôles de sécurité et limites, recette en jeu, ligne de commande et développement :
**[docs/TECHNICAL.fr.md](docs/TECHNICAL.fr.md)**.

---

<sub>Projet de fan non officiel, ni affilié à FromSoftware ou Sony Interactive Entertainment, ni approuvé par eux.
Bloodborne est une marque de Sony Interactive Entertainment. Code sous [licence MIT](LICENSE). Les illustrations
montrent des images du jeu © FromSoftware / Sony Interactive Entertainment, via bloodborne-wiki.com, et le logo de
Bloodborne Legendary Run appartient à son projet : ni les unes ni l'autre ne sont couverts par la licence MIT
([crédits](docs/images/CREDITS.md)).</sub>
