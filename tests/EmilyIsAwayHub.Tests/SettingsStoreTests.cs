using System;
using System.Collections.Generic;
using System.IO;
using EmilyIsAwayHub;
using Xunit;

public class SettingsStoreTests : IDisposable
{
    private static readonly string[] OffOn = { "off", "on" };
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "eiahub-tests-" + Guid.NewGuid().ToString("N"));
    private string HubFile => Path.Combine(_dir, "EmilyIsAwayHub-settings.txt");
    private string OldFile => Path.Combine(_dir, "EmilyIsAwayTooAccess-settings.txt");

    public SettingsStoreTests() { Directory.CreateDirectory(_dir); }
    public void Dispose() { try { Directory.Delete(_dir, true); } catch { } }

    private static List<HubSetting> TooSettings() => new List<HubSetting>
    {
        new HubSetting("ReplyTimer", "Reply timers", 2, "off, no time limit", "normal length", "twice as long", "three times as long"),
        new HubSetting("OwnSent", "Read your own messages when sent", 0, OffOn),
    };

    private static List<HubSetting> HubSettings() => new List<HubSetting>
    {
        new HubSetting("UpdateCheck", "Announce available updates", 1, OffOn),
    };

    private static HubSetting Get(List<HubSetting> list, string key) => list.Find(s => s.Key == key);

    [Fact]
    public void HubSetting_StepsAndWraps()
    {
        var s = new HubSetting("OwnSent", "Own", 0, OffOn);
        Assert.False(s.On);
        Assert.Equal("off", s.Value);
        s.Step(1);
        Assert.True(s.On);
        s.Step(1);
        Assert.Equal(0, s.Index);
        s.Step(-1);
        Assert.Equal(1, s.Index);
    }

    [Fact]
    public void SettingsStore_RoundTrip()
    {
        var game = TooSettings(); var hub = HubSettings();
        Get(game, "OwnSent").Index = 1;
        Get(game, "ReplyTimer").Index = 3;
        Get(hub, "UpdateCheck").Index = 0;
        SettingsStore.Save(HubFile, "EmilyIsAwayToo", game, hub);

        var game2 = TooSettings(); var hub2 = HubSettings();
        SettingsStore.Load(HubFile, "EmilyIsAwayToo", game2, hub2, OldFile);
        Assert.Equal(1, Get(game2, "OwnSent").Index);
        Assert.Equal(3, Get(game2, "ReplyTimer").Index);
        Assert.Equal(0, Get(hub2, "UpdateCheck").Index);
    }

    [Fact]
    public void SettingsStore_KeepsOtherGames()
    {
        File.WriteAllLines(HubFile, new[] { "EmilyIsAway3.OwnSent=1", "Hub.UpdateCheck=1" });
        SettingsStore.Save(HubFile, "EmilyIsAwayToo", TooSettings(), HubSettings());
        string[] lines = File.ReadAllLines(HubFile);
        Assert.Contains("EmilyIsAway3.OwnSent=1", lines);
        Assert.Contains("EmilyIsAwayToo.ReplyTimer=2", lines);
    }

    [Fact]
    public void SettingsStore_MigratesOldFile()
    {
        // The old mods wrote Key=<index>; Emily is Away wrote 1/0, which is the same thing.
        File.WriteAllLines(OldFile, new[] { "ReplyTimer=0", "OwnSent=1", "UpdateCheck=0" });
        var game = TooSettings(); var hub = HubSettings();
        SettingsStore.Load(HubFile, "EmilyIsAwayToo", game, hub, OldFile);
        Assert.Equal(0, Get(game, "ReplyTimer").Index);
        Assert.Equal(1, Get(game, "OwnSent").Index);
        Assert.Equal(0, Get(hub, "UpdateCheck").Index);
        Assert.True(File.Exists(HubFile));
        Assert.Contains("EmilyIsAwayToo.OwnSent=1", File.ReadAllLines(HubFile));
    }

    [Fact]
    public void SettingsStore_OldFileIgnoredOnceGameHasHubLines()
    {
        File.WriteAllLines(HubFile, new[] { "EmilyIsAwayToo.OwnSent=0" });
        File.WriteAllLines(OldFile, new[] { "OwnSent=1" });
        var game = TooSettings();
        SettingsStore.Load(HubFile, "EmilyIsAwayToo", game, HubSettings(), OldFile);
        Assert.Equal(0, Get(game, "OwnSent").Index);
    }

    [Fact]
    public void SettingsStore_MigratesEvenWhenOtherGamesHaveLines()
    {
        File.WriteAllLines(HubFile, new[] { "EmilyIsAway3.OwnSent=0", "Hub.UpdateCheck=1" });
        File.WriteAllLines(OldFile, new[] { "OwnSent=1", "UpdateCheck=0" });
        var game = TooSettings(); var hub = HubSettings();
        SettingsStore.Load(HubFile, "EmilyIsAwayToo", game, hub, OldFile);
        Assert.Equal(1, Get(game, "OwnSent").Index);
        // The hub's own line, already chosen in the hub, wins over an old game file.
        Assert.Equal(1, Get(hub, "UpdateCheck").Index);
    }

    [Fact]
    public void SettingsStore_IgnoresBadLines()
    {
        File.WriteAllLines(HubFile, new[] { "", "# note", "EmilyIsAwayToo.Nope=1", "EmilyIsAwayToo.OwnSent=maybe", "EmilyIsAwayToo.ReplyTimer=9", "garbage" });
        var game = TooSettings();
        SettingsStore.Load(HubFile, "EmilyIsAwayToo", game, HubSettings(), OldFile);
        Assert.Equal(0, Get(game, "OwnSent").Index);
        Assert.Equal(2, Get(game, "ReplyTimer").Index);
    }

    [Fact]
    public void SettingsStore_MissingFiles_KeepDefaults()
    {
        var game = TooSettings(); var hub = HubSettings();
        SettingsStore.Load(HubFile, "EmilyIsAwayToo", game, hub, OldFile);
        Assert.Equal(2, Get(game, "ReplyTimer").Index);
        Assert.Equal(1, Get(hub, "UpdateCheck").Index);
    }

    [Fact]
    public void SettingsStore_HubLevel_LoadsInEveryGame()
    {
        File.WriteAllLines(HubFile, new[] { "Hub.UpdateCheck=0" });
        var hub = HubSettings();
        SettingsStore.Load(HubFile, "EmilyIsAway3", new List<HubSetting>(), hub, Path.Combine(_dir, "none.txt"));
        Assert.Equal(0, Get(hub, "UpdateCheck").Index);
    }
}
