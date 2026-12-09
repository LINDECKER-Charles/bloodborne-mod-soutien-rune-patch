Bloodborne - Guidance Rune Fix (ready to use, game 1.09)
https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch

=== ENGLISH ===

The Carrion Crow of the Research Hall drops Guidance (1) once per save. On later playthroughs (NG+), it drops a Great
One's Wisdom instead, the way the game already turns a repeat of Ludwig's Guidance into insight.

This is the mod already built, for Bloodborne PS4 CUSA03173 at patch 1.09. It replaces two game files, which GO
TOGETHER: event\m35_00_00_00.emevd.dcx (Research Hall, the mod's event added) and
param\gameparam\gameparam.parambnd.dcx (the game's params, the flag of the crow's item lot changed). Never install one
without the other. No executable.

INSTALL
  bbport  : extract this archive into bbport's mods folder, so that you get mods\GuidanceRuneFix\dvdroot_ps4.
            Restart the game: bbport enables a new mod folder by itself ("Mods & patches").
  shadPS4 : copy GuidanceRuneFix\dvdroot_ps4 into the "-mods" folder next to the game folder, so that you get
            <game>-mods\dvdroot_ps4 (for a game in D:\Games\CUSA03173: D:\Games\CUSA03173-mods\dvdroot_ps4).
            Restart the game.
  Pick one target per game: bbport also loads shadPS4's "-mods" folder.

UNINSTALL
  bbport  : delete mods\GuidanceRuneFix.
  shadPS4 : delete the two files you copied into <game>-mods\dvdroot_ps4 (event and param\gameparam).
  Restart the game. The game's own behaviour comes back; your save stays valid.

LIMITS
  - A Guidance (1) taken on an EARLIER playthrough without the mod is seen only when worn: EQUIP it before you kill
    the crow and it drops a Great One's Wisdom. Not equipped, the crow drops the rune one last time, then the mod
    remembers it. One taken in the CURRENT playthrough before the mod is remembered.
  - It replaces the game's whole param file: it cannot be used with another ready-to-use mod that replaces
    gameparam.parambnd.dcx too (nor with one that replaces m35_00_00_00.emevd.dcx). The last one loaded wins and the
    other's changes are lost. To combine such mods, use the tool instead (bb-guidance-rune-fix, Windows, from GitHub:
    https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest). Remove this ready-to-use
    install first: the tool refuses to install over it.
  - Patch 1.09 only.

This file contains FromSoftware data: please do not re-upload it. Link the mod page instead.

=== FRANÇAIS ===

Le Corbeau charognard des Laboratoires fait tomber la rune Soutien (1) une fois par sauvegarde. Aux cycles suivants
(NG+), il fait tomber une Sagesse du Grand à la place, comme le jeu le fait déjà pour la rune Soutien de Ludwig déjà
obtenue.

C'est le mod déjà construit, pour Bloodborne PS4 CUSA03173 en version 1.09. Il remplace deux fichiers du jeu, qui
VONT ENSEMBLE : event\m35_00_00_00.emevd.dcx (Laboratoires, l'événement du mod ajouté) et
param\gameparam\gameparam.parambnd.dcx (les params du jeu, le drapeau du butin du corbeau changé). N'installe jamais
l'un sans l'autre. Aucun exécutable.

INSTALLER
  bbport  : extrais cette archive dans le dossier mods de bbport, pour obtenir mods\GuidanceRuneFix\dvdroot_ps4.
            Relance le jeu : bbport active seul un nouveau dossier de mod (« Mods & patches »).
  shadPS4 : copie GuidanceRuneFix\dvdroot_ps4 dans le dossier « -mods » voisin du dossier du jeu, pour obtenir
            <jeu>-mods\dvdroot_ps4 (pour un jeu dans D:\Jeux\CUSA03173 : D:\Jeux\CUSA03173-mods\dvdroot_ps4).
            Relance le jeu.
  Choisis une seule cible par jeu : bbport charge aussi le dossier « -mods » de shadPS4.

DÉSINSTALLER
  bbport  : supprime mods\GuidanceRuneFix.
  shadPS4 : supprime les deux fichiers copiés dans <jeu>-mods\dvdroot_ps4 (event et param\gameparam).
  Relance le jeu. Le comportement du jeu revient ; ta sauvegarde reste valide.

LIMITES
  - Une rune Soutien (1) obtenue dans un cycle ANTÉRIEUR sans le mod ne se voit que portée : ÉQUIPE-la avant de tuer
    le corbeau, il fait tomber une Sagesse du Grand. Non équipée, le corbeau la fait retomber une dernière fois, puis
    le mod s'en souvient. Une rune prise dans le cycle EN COURS avant le mod est retenue.
  - Il remplace tout le fichier des params du jeu : il ne s'utilise pas avec un autre mod prêt à l'emploi qui remplace
    aussi gameparam.parambnd.dcx (ni avec un qui remplace m35_00_00_00.emevd.dcx). Le dernier chargé gagne et les
    changements de l'autre sont perdus. Pour combiner de tels mods, prends plutôt l'outil (bb-guidance-rune-fix,
    Windows, sur GitHub : https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch/releases/latest).
    Retire d'abord cette installation prête à l'emploi : l'outil refuse de s'installer par-dessus.
  - Version 1.09 seulement.

Ce fichier contient des données de FromSoftware : merci de ne pas le réuploader. Partage plutôt la page du mod.
