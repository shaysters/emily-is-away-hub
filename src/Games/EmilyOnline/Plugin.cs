using BepInEx.Logging;
using EmilyIsAwayHub;

namespace EmilyIsAwayTooAccess
{
    // What this game's code used from its own BepInEx plugin before it joined the hub.
    internal static class Plugin
    {
        public const string Id = "shaysters.emilyisawayhub";
        public static ManualLogSource Log { get { return Hub.Log; } }
    }
}
