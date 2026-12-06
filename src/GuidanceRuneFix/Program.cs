using System.CommandLine;
using Bloodborne.Formats;
using Bloodborne.Modding;
using Bloodborne.Modding.Targets;
using GuidanceRuneFix;
using GuidanceRuneFix.Deployment;
using GuidanceRuneFix.Packaging;

var targetArgument = new Argument<InstallTarget>("cible") { Description = "bbport ou shadps4." };
var bbportOption = new Option<string?>("--bbport")
{
    Description = "bbport : son dossier (contient Bloodborne.exe). Défaut : bbportDir de local.settings.json, sinon cherché au-dessus du jeu de son launcher.",
};
var gameOption = new Option<string?>("--game")
{
    Description = "bbport : le jeu dumpé (défaut : gameDir de local.settings.json, sinon celui du launcher). " +
                  "shadPS4 : le jeu qu'il lance, contient eboot.bin (défaut : shadps4GameDir de local.settings.json).",
};
var modsOption = new Option<string?>("--mods")
{
    Description = "bbport : son dossier des mods (défaut : mods_dir de son launcher, sinon <bbport>\\mods).",
};

var install = new Command("install", "Installe le mod (jeu fermé) : le corbeau des Laboratoires donne la rune Soutien (1) une fois par sauvegarde, puis une Sagesse du Grand.")
{
    targetArgument, bbportOption, gameOption, modsOption,
};
install.SetAction(result => Run(() =>
{
    var (target, game) = Open(result);
    var staging = Directory.CreateTempSubdirectory("bb-guidance-rune-fix-");
    try
    {
        var report = target.Install(PackageBuilder.Build(game, staging.FullName));
        Console.WriteLine($"Installé : {report.OutputRoot}");
        foreach (var warning in report.Warnings)
        {
            Console.WriteLine($"Attention : {warning}");
        }
    }
    finally
    {
        staging.Delete(recursive: true);
    }
}));

var uninstall = new Command("uninstall", "Retire le mod et refusionne les autres mods bbmod.") { targetArgument, bbportOption, gameOption, modsOption };
uninstall.SetAction(result => Run(() =>
{
    var (target, _) = Open(result);
    var report = target.Remove(ModIds.PackageId);
    Console.WriteLine($"Retiré de : {report.OutputRoot}");
}));

var status = new Command("status", "Dit si la fusion bbmod est à jour et ce qu'elle contient.") { targetArgument, bbportOption, gameOption, modsOption };
status.SetAction(result => Run(() =>
{
    var (target, _) = Open(result, write: false);
    var state = target.Status();
    var packages = target.InstalledPackages();
    Console.WriteLine($"Fusion : {state.OutputRoot}");
    Console.WriteLine(packages.Count == 0
        ? "Aucun paquet installé."
        : $"Paquets : {string.Join(", ", packages.Select(p => $"{p.Id} {p.Manifest.Version}"))}");
    foreach (var problem in state.Problems)
    {
        Console.WriteLine($"Problème : {problem}");
    }

    if (packages.Count > 0 && state.IsCurrent)
    {
        Console.WriteLine("À jour.");
    }
}));

var buildGameOption = new Option<string>("--game") { Description = "Dossier du jeu dumpé (contient dvdroot_ps4).", Required = true };
var outOption = new Option<string>("--out") { Description = "Dossier où écrire le paquet : <out>\\guidance-rune-fix.", Required = true };
var build = new Command("build", "Écrit le paquet bbmod depuis le jeu seul, sans l'installer.") { buildGameOption, outOption };
build.SetAction(result => Run(() =>
{
    var folder = PackageBuilder.Build(GameInstall.Open(result.GetValue(buildGameOption)!), result.GetValue(outOption)!);
    Console.WriteLine($"Paquet écrit : {folder}");
}));

var root = new RootCommand(
    "Bloodborne — la rune Soutien (1) du corbeau des Laboratoires n'est donnée qu'une fois par sauvegarde, puis une Sagesse du Grand (bbport et shadPS4).")
{
    install, uninstall, status, build,
};
return root.Parse(args).Invoke();

// The command line wins over local.settings.json, which wins over detection.
(ModTarget Target, GameInstall Game) Open(ParseResult result, bool write = true)
{
    var settings = LocalSettings.Load();
    if (result.GetValue(targetArgument) == InstallTarget.Shadps4)
    {
        if (result.GetValue(bbportOption) is not null || result.GetValue(modsOption) is not null)
        {
            throw new ModException("--bbport et --mods ne servent qu'à bbport.");
        }

        var game = GameInstall.Open(result.GetValue(gameOption) ?? settings.Shadps4GameDir
                                    ?? throw new ModException("shadPS4 : indique --game, ou \"shadps4GameDir\" dans local.settings.json."));
        Console.WriteLine($"Jeu (shadPS4) : {game.Root}");
        return (new Shadps4Target(game), game);
    }

    var bbport = BbportInstall.Open(
        result.GetValue(bbportOption) ?? settings.BbportDir, result.GetValue(gameOption) ?? settings.GameDir, result.GetValue(modsOption));
    Console.WriteLine($"bbport : {bbport.Root}");
    Console.WriteLine($"Jeu : {bbport.Game.Root}");
    Console.WriteLine($"Mods : {bbport.ModsDir}");
    if (write && bbport.RunningProcesses() is { Count: > 0 } running)
    {
        throw new ModException($"bbport tourne ({string.Join(", ", running)}) : ferme le jeu, puis relance la commande.");
    }

    return (bbport.Target, bbport.Game);
}

static int Run(Action action)
{
    try
    {
        action();
        return 0;
    }
    catch (BbmodException e)
    {
        Console.Error.WriteLine("Erreur :");
        foreach (var problem in e.Problems)
        {
            Console.Error.WriteLine($"  {problem}");
        }

        return 1;
    }
    catch (Exception e) when (e is ModException or IOException or UnauthorizedAccessException or GameFileFormatException)
    {
        Console.Error.WriteLine($"Erreur : {e.Message}");
        return 1;
    }
}

internal enum InstallTarget
{
    Bbport,
    Shadps4,
}
