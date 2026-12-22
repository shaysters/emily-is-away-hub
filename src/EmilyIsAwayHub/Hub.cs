using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using EmilyIsAwayHub.Speech;
using HarmonyLib;
using UnityEngine;

namespace EmilyIsAwayHub
{
    // What the game modules use from the hub.
    public static class Hub
    {
        public const string Name = HubVersion.Name;
        public const string Version = HubVersion.Version;
        public static string SpokenVersion { get { return HubVersion.Spoken(Version); } }

        public static ManualLogSource Log;
        public static string GameId, GameName;
        public static IHubModule Module;

        // ---- Speech ----

        // Test runs: lines are logged but not spoken.
        public static bool Muted;

        public static string Last { get; private set; }
        public static float LastTime { get; private set; }
        public static int SpokenCount { get; private set; }
        public static readonly List<string> History = new List<string>();

        static Hub() { Last = ""; }

        // interrupt = true cuts off whatever is being read (for what the player just did);
        // false waits its turn (messages, things that happen by themselves). Every line is logged
        // as "SAY: ..." or "SAY!: ..." in BepInEx\LogOutput.log, which the test runs read.
        public static void Speak(string text, bool interrupt)
        {
            text = Squash(text);
            if (text.Length == 0) return;
            Last = text;
            LastTime = Time.realtimeSinceStartup;
            SpokenCount++;
            History.Add(text);
            if (History.Count > 500) History.RemoveAt(0);
            if (Log != null) Log.LogInfo((interrupt ? "SAY!: " : "SAY: ") + text);
            if (!Muted) PrismOutput.Speak(text, interrupt);
        }

        public static void Now(string text) { Speak(text, true); }
        public static void Queue(string text) { Speak(text, false); }

        private static string Squash(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var sb = new System.Text.StringBuilder(text.Length);
            bool space = false;
            foreach (char c in text)
            {
                if (char.IsWhiteSpace(c)) { space = sb.Length > 0; continue; }
                if (space) { sb.Append(' '); space = false; }
                sb.Append(c);
            }
            return sb.ToString();
        }

        // ---- Keys ----

        private static int _usedFrame = -1;

        // The mod acted on this frame's key press, so the game's key listeners skip the frame
        // (it mustn't also type a letter with it).
        public static void UseKey() { _usedFrame = Time.frameCount; }
        public static bool ModUsedKeyThisFrame { get { return _usedFrame == Time.frameCount; } }

        public static bool Ctrl() { return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl); }
        public static bool Shift() { return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift); }

        // A Ctrl key pressed on its own: these games would count it as a typing key press.
        public static bool CtrlDownAlone() { return Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl); }

        // The mod's letter keys work on their own when nothing is being typed, and with Ctrl always.
        public static bool LetterKeysFree()
        {
            return Ctrl() || Module == null || !SafeTyping();
        }

        private static bool SafeTyping()
        {
            try { return Module.Typing(); }
            catch (Exception e) { Log.LogError("Typing check: " + e); return false; }
        }

        // The settings list has the keys: open, or closed this very frame (so the closing key
        // does nothing else).
        public static bool SettingsOpen { get { return Settings.SettingsMenu.HoldsKeys; } }

        // Run when the settings list opens or closes, for a game that has to move the keyboard
        // out of a text box while the list is open (Emily Online).
        public static Action SettingsOpening, SettingsClosing;

        // ---- Settings ----

        public static readonly HubSetting UpdateCheckSetting = new HubSetting("UpdateCheck", "Announce available updates", 1, "off", "on");

        public static void SaveSettings() { Settings.HubSettings.Save(); }

        // ---- Hooks ----

        // Applies the game hooks in assembly one class at a time (see SafePatch).
        public static void Patch(Harmony harmony, Assembly assembly) { SafePatch.All(harmony, assembly, Log); }

#if DEV_TOOLS
        // Test drivers pass commands they don't know to the hub: "key", "flush", "mark".
        public static bool DevCommand(string line) { return Dev.HubDev.Run(line); }
#endif
    }
}
