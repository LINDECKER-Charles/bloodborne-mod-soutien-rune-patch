using Bloodborne.Formats;
using Bloodborne.Modding;
using Bloodborne.Tests;
using GuidanceRuneFix.Events;
using GuidanceRuneFix.Packaging;

namespace GuidanceRuneFix.Tests;

/// <summary>The manifest (no game needed), and the package built from the user's dumped game (skipped without one).</summary>
public sealed class PackageBuilderTests : IDisposable
{
    private readonly DirectoryInfo _out = Directory.CreateTempSubdirectory("bb-guidance-rune-fix-tests-");

    public void Dispose() => _out.Delete(recursive: true);

    [Fact]
    public void The_manifest_declares_the_mods_identifiers_and_exactly_two_changes()
    {
        var manifest = PackageBuilder.Manifest();

        Assert.Equal(1, manifest.Standard);
        Assert.Equal("guidance-rune-fix", manifest.Id);
        Assert.Equal(PackageBuilder.Name, manifest.Name);
        Assert.Equal(PackageBuilder.Version, manifest.Version);
        Assert.Equal([new IdRange(13509990, 13509999)], manifest.Reserves.Events);
        Assert.Equal([new IdRange(6730, 6739)], manifest.Reserves.EventFlags);
        Assert.Empty(manifest.Reserves.Texts);

        Assert.Equal(2, manifest.Patches.Count);
        var param = Assert.IsType<ParamPatch>(manifest.Patches[0]);
        Assert.Equal("ItemLotParam", param.Param);
        Assert.Equal(
            [
                new ParamFieldChange(11703510, "getItemFlagId01", ParamOperation.Set, 6730),
                new ParamFieldChange(11703510, "lotItemId02", ParamOperation.Set, 1501),
                new ParamFieldChange(11703510, "lotItemCategory02", ParamOperation.Set, 4),
                new ParamFieldChange(11703510, "lotItemBasePoint02", ParamOperation.Set, 1),
                new ParamFieldChange(11703510, "lotItemNum02", ParamOperation.Set, 1),
                new ParamFieldChange(11703510, "getItemFlagId02", ParamOperation.Set, 6731),
            ],
            param.Changes);
        Assert.DoesNotContain(param.Changes, c => c.Field == "getItemFlagId");
        var events = Assert.IsType<EmevdPatch>(manifest.Patches[1]);
        Assert.Equal("event/m35_00_00_00.emevd.dcx", events.GamePath);
        Assert.Equal(PackageBuilder.FragmentPath, events.Fragment);
    }

    [Fact]
    public void The_manifest_reads_back_as_the_merger_reads_it()
    {
        var manifest = PackageBuilder.Manifest();

        var read = ModManifest.Parse(manifest.ToJson());

        Assert.Equal(manifest.ToJson(), read.ToJson());
    }

    [Fact]
    public void The_start_line_starts_the_crows_event_and_ends_nothing()
    {
        Assert.True(PackageBuilder.StartLine.SameAs(EventCode.Start(0, ModIds.CrowEvent, 0)));
        Assert.DoesNotContain((PackageBuilder.StartLine.Bank, PackageBuilder.StartLine.Id), EventCode.Ends);
    }

    [Fact]
    public void The_package_loads_as_the_merger_reads_it()
    {
        var package = ModPackage.Load(PackageBuilder.Build(TestGame.Require(), _out.FullName));

        Assert.Equal(ModIds.PackageId, package.Id);
        Assert.Equal(PackageBuilder.Manifest().ToJson(), package.Manifest.ToJson());
        Assert.True(File.Exists(Path.Combine(package.Root, PackageBuilder.FragmentPath)));
    }

    [Fact]
    public void The_fragment_holds_the_start_line_and_the_crows_event_only()
    {
        var folder = PackageBuilder.Build(TestGame.Require(), _out.FullName);

        var fragment = Emevd.Read(File.ReadAllBytes(Path.Combine(folder, PackageBuilder.FragmentPath)));

        Assert.Equal([0L, ModIds.CrowEvent], fragment.Events.Select(e => e.Id));
        Assert.True(Assert.Single(fragment.Find(0)!.Instructions).SameAs(PackageBuilder.StartLine));
        Assert.Empty(fragment.Find(0)!.Parameters);
        EventAssert.Same(CrowEvent.Build(), fragment.Find(ModIds.CrowEvent)!);
    }

    [Fact]
    public void Rebuilding_replaces_the_package_but_never_a_foreign_folder()
    {
        var game = TestGame.Require();
        var folder = PackageBuilder.Build(game, _out.FullName);

        Assert.Equal(folder, PackageBuilder.Build(game, _out.FullName));

        Directory.Delete(folder, recursive: true);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "notes.txt"), "à l'utilisateur");
        Assert.Throws<ModException>(() => PackageBuilder.Build(game, _out.FullName));
        Assert.True(File.Exists(Path.Combine(folder, "notes.txt")));
    }
}
