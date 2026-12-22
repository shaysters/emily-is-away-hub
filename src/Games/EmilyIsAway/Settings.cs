using System.Collections.Generic;
using EmilyIsAwayHub;
using HarmonyLib;

namespace EmilyIsAwayAccess
{
    // This game's settings. The hub keeps them in BepInEx\config\EmilyIsAwayHub-settings.txt and
    // reads them in its settings list (m), followed by its own "Announce available updates".
    internal static class Settings
    {
        private static readonly string[] OffOn = { "off", "on" };

        public static readonly HubSetting ReadWords = new HubSetting("ReadWords", "Read each word while typing", 1, OffOn);
        public static readonly HubSetting ReadReady = new HubSetting("ReadReady", "Read the finished message before sending", 1, OffOn);
        public static readonly HubSetting ReadErased = new HubSetting("ReadErased", "Read erased text", 1, OffOn);
        public static readonly HubSetting ReadBuddyTyping = new HubSetting("ReadBuddyTyping", "Read when your buddy is typing", 1, OffOn);
        public static readonly HubSetting SteamFriends = new HubSetting("SteamFriends", "Put your Steam friends in the chapter 1 buddy list", 0, OffOn);
        public static readonly HubSetting SecretHints = new HubSetting("SecretHints", "Secret icon hints, spoilers", 0, OffOn);

        public static readonly List<HubSetting> All = new List<HubSetting> { ReadWords, ReadReady, ReadErased, ReadBuddyTyping, SteamFriends, SecretHints };
    }

    // Pause the game's key-driven coroutines (typing a reply, the 1-3 choice keys)
    // while the settings list is open, by not stepping them that frame.
    [HarmonyPatch]
    internal static class PauseGameKeysPatch
    {
        private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(DisplayManagerBehavior), nameof(DisplayManagerBehavior.WriteText)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(TextButtonsBehavior), nameof(TextButtonsBehavior.KeyboardListener)));
        }

        private static bool Prefix(ref bool __result)
        {
            // Also skip the frame when the mod used the key (or Ctrl was pressed on its own),
            // so a mod key doesn't type a letter of the reply too.
            if (!Hub.SettingsOpen && !Keys.ModUsedKeyThisFrame && !Keys.CtrlDownAlone()) return true;
            __result = true;  // still running; try again next frame
            return false;
        }
    }

    // Escape opens the game's quit prompt; not while settings are open.
    [HarmonyPatch(typeof(AlertQuitGameBehavior), nameof(AlertQuitGameBehavior.Update))]
    internal static class QuitKeyPatch
    {
        private static bool Prefix() { return !Hub.SettingsOpen; }
    }
}

namespace EmilyIsAwayAccess
{
    // Chapter 1 copies up to two of your real Steam friends into the 2002 buddy list
    // with made-up profiles. Off unless the setting is on.
    [HarmonyPatch(typeof(Chapter1ScriptBehavior), "AddSteamFriendsIfAvailable")]
    internal static class NoSteamFriendsPatch
    {
        private static bool Prefix() { return Settings.SteamFriends.On; }
    }
}
