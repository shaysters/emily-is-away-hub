using System;
using System.Collections.Generic;
using System.IO;

namespace EmilyIsAwayHub.Settings
{
    // Loads and saves the running game's settings and the hub's own (see SettingsStore).
    internal static class HubSettings
    {
        private static string File_ { get { return Path.Combine(BepInEx.Paths.ConfigPath, "EmilyIsAwayHub-settings.txt"); } }

        public static IList<HubSetting> Game = new List<HubSetting>();
        public static readonly IList<HubSetting> HubOwn = new List<HubSetting> { Hub.UpdateCheckSetting };

        public static void Load(IList<HubSetting> game)
        {
            Game = game ?? new List<HubSetting>();
            try { SettingsStore.Load(File_, Hub.GameId, Game, HubOwn, Path.Combine(BepInEx.Paths.ConfigPath, OldMods.SettingsFile(Hub.GameId))); }
            catch (Exception e) { Hub.Log.LogWarning("Settings: can't read " + File_ + ": " + e.Message); }
        }

        public static void Save()
        {
            try { SettingsStore.Save(File_, Hub.GameId, Game, HubOwn); }
            catch (Exception e) { Hub.Log.LogWarning("Settings: can't write " + File_ + ": " + e.Message); }
        }
    }
}
