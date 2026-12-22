using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace EmilyIsAwayTooAccess.Speech
{
    // The one way this game's part speaks: game tags are removed, then the hub speaks it and
    // writes it to BepInEx\LogOutput.log as "SAY:" (or "SAY!:" when it interrupted).
    internal static class Tell
    {
        public static string Last { get { return EmilyIsAwayHub.Hub.Last; } }
        public static int Count { get { return EmilyIsAwayHub.Hub.SpokenCount; } }
        public static List<string> Recent { get { return EmilyIsAwayHub.Hub.History; } }

        // Cuts off whatever the screen reader is saying. For things the player just did.
        public static void Now(string text) { Out(text, true); }

        // Waits its turn. For things that happen by themselves (messages, statuses).
        public static void Queue(string text) { Out(text, false); }

        private static void Out(string text, bool interrupt) { EmilyIsAwayHub.Hub.Speak(Plain(text), interrupt); }

        // TextMesh Pro tags the game uses (<color=#..>, <link>, <u>, ...). Listed by name so
        // chat text like "i <3 you" is left alone.
        private static readonly Regex Tags = new Regex(
            @"</?(color|link|u|b|i|s|size|sprite|font|mark|sup|sub|alpha|align|nobr|noparse|indent|line-height|voffset|cspace|mspace|pos|style|lowercase|uppercase|smallcaps|width|margin|rotate|br)(=[^<>]*)?\s*/?>",
            RegexOptions.IgnoreCase);
        private static readonly Regex Space = new Regex(@"\s+");

        // Emotes in TextMesh Pro text (<sprite=3>): the game that uses them names them here.
        public static Func<int, string> SpriteName;
        private static readonly Regex Sprite = new Regex(@"<sprite=(\d+)\s*/?>", RegexOptions.IgnoreCase);

        public static string Plain(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (SpriteName != null)
                text = Sprite.Replace(text, m => " " + SpriteName(int.Parse(m.Groups[1].Value)) + " ");
            text = Tags.Replace(text, "");
            return Space.Replace(text, " ").Trim();
        }

        // "hello" -> "hello.", leaves "hello?" alone.
        public static string Stop(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return ".!?:;)".IndexOf(text[text.Length - 1]) >= 0 ? text : text + ".";
        }
    }
}
