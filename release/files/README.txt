Bloodborne - Guidance Rune Fix
https://github.com/LINDECKER-Charles/bloodborne-mod-soutien-rune-patch

=== ENGLISH ===

The Carrion Crow of the Research Hall drops Guidance (1) once per save. On later playthroughs (NG+), it drops a Great
One's Wisdom instead, the way the game already turns a repeat of Ludwig's Guidance into insight.

This archive holds a tool, not game files. It builds the mod on your machine from YOUR OWN copy of Bloodborne
(PS4 CUSA03173, patch 1.09), for bbport or shadPS4. The mod is a bbmod package: the tool merges it with your other
bbmod mods into the zz-bbmod folder. It changes the crow's item lot in the game's params (it gains the Wisdom) and
adds one event to the Research Hall.

INSTALL
  If you installed the ready-to-use file (mods\GuidanceRuneFix, or its files in <game>-mods), remove it first: the
  tool refuses to install over it.
  Close the game. Double-click install-bbport.cmd (bbport) or install-shadps4.cmd (shadPS4), then start the game.
  bbport: the tool finds bbport above the game its launcher plays and shows the folders it uses. Not found? Drop your
  bbport folder (the one holding Bloodborne.exe) onto the .cmd file. Keep zz-bbmod last in "Mods & patches".
  shadPS4: drop the game folder shadPS4 runs (the one holding eboot.bin) onto the .cmd file.
  To keep a folder, copy local.settings.example.json to local.settings.json and fill it in.

UNINSTALL
  Same with uninstall-bbport.cmd or uninstall-shadps4.cmd. Your other bbmod mods are merged again. The game's own
  behaviour comes back; your save stays valid.

CHECK
  status-bbport.cmd or status-shadps4.cmd: what the bbmod merge holds, and whether it is current. Changes nothing.
  Run it after updating bbport or another mod: a merge that is no longer current needs install again.

LIMITS
  - A Guidance (1) taken on an EARLIER playthrough without the mod is seen only when worn: EQUIP it before you kill
    the crow and it drops a Great One's Wisdom. Not equipped, the crow drops the rune one last time, then the mod
    remembers it. One taken in the CURRENT playthrough before the mod is remembered.
  - Patch 1.09 only. The tool refuses any other game files, or files another mod changed where this one works.

NOTES
  - The console messages are in French. "Erreur" lines explain what is missing (usually a folder).
  - Windows may warn that the publisher is unknown: the executable is not code-signed. It is built from the public
    source by GitHub Actions, and never connects to the internet.
  - The files the tool generates contain FromSoftware data: do not share them.

Documentation, in-game checks and source code: see the GitHub page above.

=== FRANÇAIS ===

Le Corbeau charognard des Laboratoires fait tomber la rune Soutien (1) une fois par sauvegarde. Aux cycles suivants
(NG+), il fait tomber une Sagesse du Grand à la place, comme le jeu le fait déjà pour la rune Soutien de Ludwig déjà
obtenue.

Cette archive contient un outil, pas de fichier du jeu. Il construit le mod sur ta machine depuis TA PROPRE copie de
Bloodborne (PS4 CUSA03173, version 1.09), pour bbport ou shadPS4. Le mod est un paquet bbmod : l'outil le fusionne
avec tes autres mods bbmod dans le dossier zz-bbmod. Il change le butin du corbeau dans les params du jeu (il gagne
la Sagesse) et ajoute un événement aux Laboratoires.

INSTALLER
  Si tu as installé le fichier prêt à l'emploi (mods\GuidanceRuneFix, ou ses fichiers dans <jeu>-mods), retire-le
  d'abord : l'outil refuse de s'installer par-dessus.
  Ferme le jeu. Double-clique install-bbport.cmd (bbport) ou install-shadps4.cmd (shadPS4), puis lance le jeu.
  bbport : l'outil trouve bbport au-dessus du jeu que lance son launcher et affiche les dossiers retenus.
  Introuvable ? Glisse ton dossier bbport (celui qui contient Bloodborne.exe) sur le .cmd. Garde zz-bbmod en dernier
  dans « Mods & patches ».
  shadPS4 : glisse le dossier du jeu lancé par shadPS4 (celui qui contient eboot.bin) sur le .cmd.
  Pour retenir un dossier, copie local.settings.example.json en local.settings.json et renseigne-le.

DÉSINSTALLER
  Pareil avec uninstall-bbport.cmd ou uninstall-shadps4.cmd. Tes autres mods bbmod sont refusionnés. Le comportement
  du jeu revient ; ta sauvegarde reste valide.

VÉRIFIER
  status-bbport.cmd ou status-shadps4.cmd : ce que contient la fusion bbmod, et si elle est à jour. Ne modifie rien.
  À relancer après une mise à jour de bbport ou d'un autre mod : une fusion périmée demande de réinstaller.

LIMITES
  - Une rune Soutien (1) obtenue dans un cycle ANTÉRIEUR sans le mod ne se voit que portée : ÉQUIPE-la avant de tuer
    le corbeau, il fait tomber une Sagesse du Grand. Non équipée, le corbeau la fait retomber une dernière fois, puis
    le mod s'en souvient. Une rune prise dans le cycle EN COURS avant le mod est retenue.
  - Version 1.09 seulement. L'outil refuse d'autres fichiers du jeu, ou des fichiers qu'un autre mod a changés là où
    celui-ci travaille.

À SAVOIR
  - Windows peut signaler un éditeur inconnu : l'exécutable n'est pas signé. Il est compilé depuis le code public par
    GitHub Actions et ne se connecte jamais à internet.
  - Les fichiers générés contiennent des données de FromSoftware : ne les partage pas.

Documentation, vérifications en jeu et code source : page GitHub ci-dessus.
