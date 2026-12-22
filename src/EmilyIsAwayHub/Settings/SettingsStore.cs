using System;
using System.Collections.Generic;
using System.IO;

namespace EmilyIsAwayHub
{
    // The settings file, BepInEx\config\EmilyIsAwayHub-settings.txt. One line per setting:
    // "<game id>.<key>=<index>" for a game's own settings, "Hub.<key>=<index>" for the hub's.
    // Each copy of BepInEx has its own file; lines for other games are kept as they are.
    // The first time a game runs with the hub, its old mod's file (same "key=index" lines) is read.
    public static class SettingsStore
    {
        private const string HubPrefix = "Hub.";

        public static void Load(string file, string gameId, IList<HubSetting> game, IList<HubSetting> hub, string oldFile)
        {
            bool gameSeen = false;
            var hubSeen = new HashSet<string>();
            if (File.Exists(file))
            {
                foreach (string line in File.ReadAllLines(file))
                {
                    string key; int value;
                    if (!Parse(line, out key, out value)) continue;
                    if (key.StartsWith(gameId + ".", StringComparison.Ordinal))
                    {
                        gameSeen = true;
                        Apply(game, key.Substring(gameId.Length + 1), value);
                    }
                    else if (key.StartsWith(HubPrefix, StringComparison.Ordinal))
                    {
                        string k = key.Substring(HubPrefix.Length);
                        if (Apply(hub, k, value)) hubSeen.Add(k);
                    }
                }
            }

            if (gameSeen || oldFile == null || !File.Exists(oldFile)) return;
            foreach (string line in File.ReadAllLines(oldFile))
            {
                string key; int value;
                if (!Parse(line, out key, out value)) continue;
                if (!Apply(game, key, value) && !hubSeen.Contains(key)) Apply(hub, key, value);
            }
            Save(file, gameId, game, hub);
        }

        public static void Save(string file, string gameId, IList<HubSetting> game, IList<HubSetting> hub)
        {
            var lines = new List<string>();
            if (File.Exists(file))
            {
                foreach (string line in File.ReadAllLines(file))
                {
                    string t = line.Trim();
                    if (t.StartsWith(gameId + ".", StringComparison.Ordinal) || t.StartsWith(HubPrefix, StringComparison.Ordinal)) continue;
                    if (t.Length > 0) lines.Add(line);
                }
            }
            foreach (HubSetting s in hub) lines.Add(HubPrefix + s.Key + "=" + s.Index);
            foreach (HubSetting s in game) lines.Add(gameId + "." + s.Key + "=" + s.Index);
            string dir = Path.GetDirectoryName(file);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllLines(file, lines.ToArray());
        }

        private static bool Parse(string line, out string key, out int value)
        {
            key = null; value = 0;
            int eq = line.IndexOf('=');
            if (eq <= 0) return false;
            key = line.Substring(0, eq).Trim();
            return int.TryParse(line.Substring(eq + 1).Trim(), out value);
        }

        // True when the list has that setting (even if the value was out of range and ignored).
        private static bool Apply(IList<HubSetting> list, string key, int value)
        {
            foreach (HubSetting s in list)
            {
                if (s.Key != key) continue;
                if (value >= 0 && value < s.Values.Length) s.Index = value;
                return true;
            }
            return false;
        }
    }
}
