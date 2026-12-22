using BepInEx.Logging;
using EmilyIsAwayHub;

namespace EmilyIsAwayAccess
{
    // What this game's code used from its own BepInEx plugin before it joined the hub.
    internal static class Plugin
    {
        public static ManualLogSource Log { get { return Hub.Log; } }
    }
}
