using System.IO;

namespace EmilyIsAwayHub
{
    // The separate mods the hub replaces. If one is still installed it would talk over the hub.
    public static class OldMods
    {
        // Folders under BepInEx, per game.
        public static string[] Folders(string gameId)
        {
            return new[] { @"plugins\" + Name(gameId) };
        }

        // The old mod's DLL if it is still installed under this BepInEx folder, else null. A folder
        // the installer left behind (a licence, a settings file) doesn't count: only the DLL loads.
        public static string Installed(string bepInExRoot, string gameId)
        {
            foreach (string folder in Folders(gameId))
            {
                string dll = Path.Combine(Path.Combine(bepInExRoot, folder), Name(gameId) + ".dll");
                if (File.Exists(dll)) return dll;
            }
            return null;
        }

        // The old mod's settings file in BepInEx\config, read once when the hub first runs.
        public static string SettingsFile(string gameId)
        {
            return Name(gameId) + "-settings.txt";
        }

        private static string Name(string gameId)
        {
            switch (gameId)
            {
                case "EmilyIsAway": return "EmilyIsAwayAccess";
                case "EmilyIsAwayToo": return "EmilyIsAwayTooAccess";
                case "EmilyOnline": return "EmilyOnlineAccess";
                case "EmilyIsAway3": return "EmilyIsAway3Access";
                default: return gameId + "Access";
            }
        }
    }
}
