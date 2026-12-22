using System;
using System.Collections.Generic;
using System.IO;
using EmilyIsAwayTooAccess.Speech;
using HarmonyLib;
using UnityEngine;
using EmilyIsAwayHub;
using Setting = EmilyIsAwayHub.HubSetting;

namespace EmilyIsAwayTooAccess
{
    internal static class Settings
    {
        private static readonly string[] OffOn = { "off", "on" };

        public static readonly Setting OtherChats = new Setting("OtherChats", "Read messages from buddies whose chat isn't open", 1, OffOn);
        public static readonly Setting Statuses = new Setting("Statuses", "Read status changes", 1,
            "off", "only the buddy you're chatting with", "every buddy");
        public static readonly Setting BuddyTyping = new Setting("BuddyTyping", "Read when a buddy is typing", 1, OffOn);
        public static readonly Setting OwnSent = new Setting("OwnSent", "Read your own messages when sent", 0, OffOn);
        public static readonly Setting EchoLetters = new Setting("EchoLetters", "Read each letter as you type", 1, OffOn);

        public static readonly List<Setting> All = new List<Setting> { EchoLetters, OtherChats, Statuses, BuddyTyping, OwnSent };

        public static bool Muted { get { return Hub.Muted; } set { Hub.Muted = value; } }

    }

    // The chat's own key listener (Enter sends) skips its turn while the list is open.
    [HarmonyPatch]
    internal static class HoldGameKeys
    {
        private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ChatManagerBehavior), nameof(ChatManagerBehavior.WriteText)));
        }

        private static bool Prefix(ref bool __result)
        {
            if (!Hub.SettingsOpen && !Keys.ModUsedKeyThisFrame) return true;
            __result = true;
            return false;
        }
    }
}
