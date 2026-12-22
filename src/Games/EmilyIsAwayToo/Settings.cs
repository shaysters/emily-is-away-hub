using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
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

        // Reply timers (Chapters 2 and 3). Index = how many times longer, 0 = no timer.
        public static readonly Setting ReplyTimer = new Setting("ReplyTimer", "Reply timers", 2,
            "off, no time limit", "normal length", "twice as long", "three times as long");
        public static readonly Setting TimerWarnings = new Setting("TimerWarnings", "Warn when a reply timer is running out", 1, OffOn);
        public static readonly Setting OtherWindow = new Setting("OtherWindow", "Read messages in the window you're not looking at", 1, OffOn);
        public static readonly Setting ReadWords = new Setting("ReadWords", "Read each word while typing", 1, OffOn);
        public static readonly Setting ReadErased = new Setting("ReadErased", "Read erased text", 1, OffOn);
        public static readonly Setting ReadReady = new Setting("ReadReady", "Read the finished message before sending", 1, OffOn);
        public static readonly Setting BuddyTyping = new Setting("BuddyTyping", "Read when a buddy is typing", 1, OffOn);
        public static readonly Setting EchoLetters = new Setting("EchoLetters", "Read each letter you type in text boxes and your own answers", 1, OffOn);

        public static readonly List<Setting> All = new List<Setting>
        {
            ReplyTimer, TimerWarnings, OtherWindow, ReadWords, ReadErased, ReadReady, BuddyTyping, EchoLetters,
        };

        // Speech off (test runs only; not a menu option).
        public static bool Muted { get { return Hub.Muted; } set { Hub.Muted = value; } }

        // Multiplier for the game's reply timers; 0 means no timer.
        public static float TimerScale => ReplyTimer.Index;

    }

    // While the settings list is open, the game's key-reading coroutines skip their turn:
    // typing a reply, the 1-3 choice keys, free typing, sign-in and the profile editor keys.
    [HarmonyPatch]
    internal static class HoldGameKeys
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ChatManagerBehavior), nameof(ChatManagerBehavior.WriteText)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(ChatManagerBehavior), nameof(ChatManagerBehavior.FreeWriteText)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(TextButtonsBehavior), nameof(TextButtonsBehavior.KeyboardListener)));
            yield return AccessTools.EnumeratorMoveNext(AccessTools.Method(typeof(SignInManagerBehavior), "KeyboardListener"));
            MethodInfo info = AccessTools.Method(typeof(BuddyInfoManagerBehavior), "KeyboardListener");
            if (info != null) yield return AccessTools.EnumeratorMoveNext(info);
        }

        private static bool Prefix(ref bool __result)
        {
            if (!Hub.SettingsOpen && !Keys.ModUsedKeyThisFrame && !Keys.CtrlDownAlone()) return true;
            __result = true;   // still running; it tries again next frame
            return false;
        }
    }

    // Tab switches between the two chat windows, but in the game only once one of them
    // has been clicked open. With the mod, Tab also opens a chat when none is open yet, or
    // from a secret buddy's chat: the one waiting for a reply, or else the first.
    // Not while the settings list is open.
    [HarmonyPatch(typeof(BuddyListManagerBehavior), nameof(BuddyListManagerBehavior.Update))]
    internal static class TabKey
    {
        private static bool Prefix(BuddyListManagerBehavior __instance)
        {
            if (Hub.SettingsOpen) return false;
            if (!Input.GetKeyDown(KeyCode.Tab) || Keys.TextEntryActive()) return true;
            var rows = __instance.buddyRows;
            if (rows.Count < 2 || rows[0].IsFocused || rows[1].IsFocused || rows[0].IsHidden) return true;
            ApplicationManagerBehavior app = ApplicationManagerBehavior.Instance;
            Chat on = ChatState.Showing();
            bool inSecret = on != null && app != null && on.Window == app.chatManager3;   // a secret buddy's chat
            if ((on != null && !inSecret) || BaseMasterScriptBehavior.Instance == null) return true;
            int pick = 0;
            if (app != null && ChatState.For(app.chatManager2).ChoicesUp && !ChatState.For(app.chatManager1).ChoicesUp) pick = 1;
            rows[pick].DidPressRow();
            return false;
        }
    }
}
