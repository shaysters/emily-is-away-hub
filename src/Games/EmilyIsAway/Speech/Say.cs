using System.Collections.Generic;
using System.Text.RegularExpressions;
using EmilyIsAwayHub;

namespace EmilyIsAwayAccess.Speech
{
    // Everything this game's part says goes through here: NGUI's colour and format codes are
    // removed, then the hub speaks and logs it ("SAY:" lines in BepInEx\LogOutput.log).
    internal static class Say
    {
        public static List<string> History { get { return Hub.History; } }
        public static string Last { get { return Hub.Last; } }
        public static float LastTime { get { return Hub.LastTime; } }
        public static int Count { get { return Hub.SpokenCount; } }

        // Test runs only: log, don't speak.
        public static bool Muted { get { return Hub.Muted; } set { Hub.Muted = value; } }

        // interrupt = true cuts off whatever is being read (use for focus moves);
        // false queues behind it (chat lines, announcements).
        public static void Now(string text) { Speak(text, true); }
        public static void Queue(string text) { Speak(text, false); }
        public static void Speak(string text, bool interrupt) { Hub.Speak(Clean(text), interrupt); }

        // Ends text with a full stop unless it already ends in . ! ? or similar.
        public static string Sentence(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            char last = text[text.Length - 1];
            return ".!?:;)".IndexOf(last) >= 0 ? text : text + ".";
        }

        private static readonly Regex Spaces = new Regex(@"\s+");

        // Strips NGUI colour/format codes ([F20000] ... [-]) and squashes whitespace.
        public static string Clean(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            text = NGUIText.StripSymbols(text);
            return Spaces.Replace(text, " ").Trim();
        }
    }
}
