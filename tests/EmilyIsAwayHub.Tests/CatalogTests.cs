using System.IO;
using EmilyIsAwayHub;
using Xunit;

public class CatalogTests
{
    [Theory]
    [InlineData("emily is away", "EmilyIsAway", "Emily is Away")]
    [InlineData("EMILY IS AWAY", "EmilyIsAway", "Emily is Away")]
    [InlineData("EmilyIsAwayToo", "EmilyIsAwayToo", "Emily is Away Too")]
    [InlineData("EmilyOnline", "EmilyOnline", "Emily Online")]
    [InlineData("Emily3", "EmilyIsAway3", "Emily is Away 3")]
    public void GameCatalog_FindsEveryExe(string exe, string id, string name)
    {
        GameInfo g = GameCatalog.Find(exe);
        Assert.NotNull(g);
        Assert.Equal(id, g.Id);
        Assert.Equal(name, g.Name);
    }

    [Fact]
    public void GameCatalog_UnknownExe_IsNull()
    {
        Assert.Null(GameCatalog.Find("MonsterProm"));
        Assert.Null(GameCatalog.Find(null));
    }

    [Theory]
    [InlineData("2.0.0", "2.0")]
    [InlineData("2.1.0", "2.1")]
    [InlineData("2.1.3", "2.1.3")]
    public void HubVersion_Spoken(string version, string spoken)
    {
        Assert.Equal(spoken, HubVersion.Spoken(version));
    }

    [Fact]
    public void HubVersion_Is200()
    {
        Assert.Equal("2.0.0", HubVersion.Version);
    }

    [Theory]
    [InlineData("EmilyIsAway", @"plugins\EmilyIsAwayAccess")]
    [InlineData("EmilyIsAwayToo", @"plugins\EmilyIsAwayTooAccess")]
    [InlineData("EmilyOnline", @"plugins\EmilyOnlineAccess")]
    [InlineData("EmilyIsAway3", @"plugins\EmilyIsAway3Access")]
    public void OldMods_FolderPerGame(string id, string folder)
    {
        Assert.Equal(new[] { folder }, OldMods.Folders(id));
    }

    [Theory]
    [InlineData("EmilyIsAway", "EmilyIsAwayAccess-settings.txt")]
    [InlineData("EmilyIsAwayToo", "EmilyIsAwayTooAccess-settings.txt")]
    [InlineData("EmilyOnline", "EmilyOnlineAccess-settings.txt")]
    [InlineData("EmilyIsAway3", "EmilyIsAway3Access-settings.txt")]
    public void OldMods_SettingsFilePerGame(string id, string file)
    {
        Assert.Equal(file, OldMods.SettingsFile(id));
    }

    // A leftover folder (a settings file, a licence) is not an installed mod: only the old DLL is.
    [Fact]
    public void OldMods_LeftoverFolderIsNotInstalled()
    {
        string root = Path.Combine(Path.GetTempPath(), "eiahub-test-" + Path.GetRandomFileName());
        Directory.CreateDirectory(Path.Combine(root, @"plugins\EmilyIsAway3Access\Prism"));
        File.WriteAllText(Path.Combine(root, @"plugins\EmilyIsAway3Access\Prism\NOTICE"), "x");
        try { Assert.Null(OldMods.Installed(root, "EmilyIsAway3")); }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void OldMods_OldDllIsInstalled()
    {
        string root = Path.Combine(Path.GetTempPath(), "eiahub-test-" + Path.GetRandomFileName());
        string dll = Path.Combine(root, @"plugins\EmilyOnlineAccess\EmilyOnlineAccess.dll");
        Directory.CreateDirectory(Path.GetDirectoryName(dll));
        File.WriteAllText(dll, "x");
        try { Assert.Equal(dll, OldMods.Installed(root, "EmilyOnline")); }
        finally { Directory.Delete(root, true); }
    }
}
