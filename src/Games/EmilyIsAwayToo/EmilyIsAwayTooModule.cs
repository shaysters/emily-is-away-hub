using System.Collections.Generic;
using EmilyIsAwayHub;
using HarmonyLib;
using UnityEngine;

namespace EmilyIsAwayTooAccess
{
    // Emily is Away Too (Unity 2017.4). Emily Online, the messenger that comes with it, is its own
    // program with its own module.
    public sealed class EmilyIsAwayTooModule : IHubModule
    {
        public void Initialize(GameObject host)
        {
#if DEV_TOOLS
            // The test driver's sandbox has to be in place before the game reads its saves.
            if (host.AddComponent<TestDriver>() == null) Plugin.Log.LogError("TestDriver could not be added.");
#endif
            Hub.Patch(new Harmony("shaysters.emilyisawayhub.emilyisawaytoo"), typeof(EmilyIsAwayTooModule).Assembly);
            host.AddComponent<ChatWatch>();
            host.AddComponent<ScreenWatch>();
            host.AddComponent<Navigator>();
            host.AddComponent<Keys>();
        }

        public bool Typing() { return Keys.Typing(); }

        public string HelpText
        {
            get
            {
                return "Keys. Up and Down arrows: move between the controls on screen. Home and End: first and last control. " +
                       "Enter or Space: press the focused control. Left and Right: change a slider. " +
                       "1, 2, 3: pick a reply. Then any key types it, and Enter sends it. Tab: switch between the two chat windows. " +
                       "While something is being typed, use Ctrl with the mod's letter keys. " +
                       "Page Up and Page Down: read the chat line by line. Ctrl Home and Ctrl End: first and latest line. " +
                       "C: repeat the reply choices. T: time left on a reply timer. W: which window you're in, and what's waiting in each. " +
                       "L: open the newest link in this chat. Shift L: step back through older links. I: open your buddy's profile. " +
                       "R: repeat the last thing said. M: mod settings. H: this help.";
            }
        }

        public IList<HubSetting> Settings { get { return EmilyIsAwayTooAccess.Settings.All; } }

        public bool PauseInSettings { get { return true; } }

        public bool AnnouncesUpdates { get { return true; } }

        // The title menu (Chapter 1, 2, 3 ...).
        public bool OnMainMenu()
        {
            MainMenuManagerBehavior m = Object.FindObjectOfType<MainMenuManagerBehavior>();
            return m != null && m.playMenu != null && m.playMenu.alpha > 0.5f;
        }
    }
}
