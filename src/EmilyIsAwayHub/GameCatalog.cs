using System;
using System.Collections.Generic;

namespace EmilyIsAwayHub
{
    // One game the hub knows: Id names its module (Games\EmilyIsAwayHub.<Id>.dll).
    public sealed class GameInfo
    {
        public string Id;
        public string Name;
    }

    // Which game is running, from the name of its .exe.
    public static class GameCatalog
    {
        private static readonly Dictionary<string, GameInfo> Games = new Dictionary<string, GameInfo>(StringComparer.OrdinalIgnoreCase)
        {
            // The Steam copy and the itch.io copy of the first game have the same .exe.
            { "emily is away", new GameInfo { Id = "EmilyIsAway", Name = "Emily is Away" } },
            { "EmilyIsAwayToo", new GameInfo { Id = "EmilyIsAwayToo", Name = "Emily is Away Too" } },
            // The messenger inside Emily is Away Too's EmilyOnline folder, a program of its own.
            { "EmilyOnline", new GameInfo { Id = "EmilyOnline", Name = "Emily Online" } },
            { "Emily3", new GameInfo { Id = "EmilyIsAway3", Name = "Emily is Away 3" } },
        };

        public static GameInfo Find(string processName)
        {
            GameInfo game;
            return processName != null && Games.TryGetValue(processName, out game) ? game : null;
        }
    }
}
