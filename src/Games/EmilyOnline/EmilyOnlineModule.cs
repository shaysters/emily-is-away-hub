using System.Collections.Generic;
using EmilyIsAwayHub;
using EmilyIsAwayTooAccess.Speech;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace EmilyIsAwayTooAccess
{
    // Emily Online, the messenger that comes with Emily is Away Too (Unity 5.6, its own program
    // in the EmilyOnline folder). The message box has the keyboard most of the time, so the
    // mod's letter keys go with Ctrl there.
    public sealed class EmilyOnlineModule : IHubModule
    {
        private Selectable _box;

        public void Initialize(GameObject host)
        {
            Tell.SpriteName = Emotes.Name;
            Hub.Patch(new Harmony("shaysters.emilyisawayhub.emilyonline"), typeof(EmilyOnlineModule).Assembly);
            // Take the keyboard away from the message box while the settings list is open.
            Hub.SettingsOpening = () => { _box = Navigator.FocusedBox(); if (_box != null) Ui.DeactivateBox(_box); };
            Hub.SettingsClosing = () => { if (_box != null) { Ui.ActivateBox(_box); _box = null; } };
            host.AddComponent<ScreenWatch>();
            host.AddComponent<Navigator>();
            host.AddComponent<Keys>();
#if DEV_TOOLS
            host.AddComponent<OnlineTestDriver>();
#endif
        }

        public bool Typing() { return Keys.TextEntryActive(); }

        public string HelpText
        {
            get
            {
                return "Keys. Up and Down arrows, Home and End: move through the buddy list and the window's controls. " +
                       "Enter on a buddy: open a chat. In the message box any key types, and Enter sends. " +
                       "In the message box, use Ctrl with the mod's letter keys. " +
                       "Page Up and Page Down: read the chat line by line. Ctrl Home and Ctrl End: first and latest line. " +
                       "W: who you're chatting with, their status, and what you've typed so far. I: open your buddy's profile. " +
                       "R: repeat the last thing said. M: mod settings. H: this help.";
            }
        }

        public IList<HubSetting> Settings { get { return EmilyIsAwayTooAccess.Settings.All; } }

        public bool PauseInSettings { get { return false; } }

        // No update announcements inside the messenger: Emily is Away Too announces them.
        public bool AnnouncesUpdates { get { return false; } }

        public bool OnMainMenu() { return false; }
    }
}
