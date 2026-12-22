using System;
using System.Collections.Generic;
using System.IO;
using EmilyIsAway3Access.Speech;
using UnityEngine;
using EmilyIsAwayHub;
using Setting = EmilyIsAwayHub.HubSetting;

namespace EmilyIsAway3Access
{
    internal static class Settings
    {
        private static readonly string[] OffOn = { "off", "on" };

        public static readonly Setting OtherChats = new Setting("OtherChats", "Read messages in chats you're not looking at", 1, OffOn);
        public static readonly Setting ReadWords = new Setting("ReadWords", "Read each word while typing a reply", 1, OffOn);
        public static readonly Setting ReadErased = new Setting("ReadErased", "Read erased text", 1, OffOn);
        public static readonly Setting ReadReady = new Setting("ReadReady", "Read the finished message before sending", 1, OffOn);
        public static readonly Setting BuddyTyping = new Setting("BuddyTyping", "Read when someone is typing", 1, OffOn);
        public static readonly Setting EchoLetters = new Setting("EchoLetters", "Read each letter you type in text boxes", 1, OffOn);
        public static readonly Setting ReadPages = new Setting("ReadPages", "Read each new page when it finishes loading", 1, OffOn);
        public static readonly Setting Statuses = new Setting("Statuses", "Read when friends come online or go offline", 1, OffOn);
        public static readonly Setting OwnSent = new Setting("OwnSent", "Read your own messages when sent", 0, OffOn);
        public static readonly Setting SecretHints = new Setting("SecretHints", "Secret hints, spoilers", 0, OffOn);


        public static readonly List<Setting> All = new List<Setting>
        {
            OtherChats, ReadWords, ReadErased, ReadReady, BuddyTyping, OwnSent, Statuses, EchoLetters, ReadPages, SecretHints,
        };

        // Speech off (test runs only; not a menu option).
        public static bool Muted { get { return Hub.Muted; } set { Hub.Muted = value; } }

    }

}
