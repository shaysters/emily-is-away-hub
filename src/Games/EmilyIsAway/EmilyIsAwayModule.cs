using System.Collections.Generic;
using EmilyIsAwayHub;
using HarmonyLib;
using UnityEngine;

namespace EmilyIsAwayAccess
{
    // Emily is Away (Steam, Unity 2017.4, and the itch.io copy, Unity 4.6).
    public sealed class EmilyIsAwayModule : IHubModule
    {
        private static UIInput _savedInput;

        public void Initialize(GameObject host)
        {
            Hub.Patch(new Harmony("shaysters.emilyisawayhub.emilyisaway"), typeof(EmilyIsAwayModule).Assembly);
            host.AddComponent<Watcher>();
            host.AddComponent<Navigator>();
            host.AddComponent<Hotkeys>();
            // While the settings list is open, a sign-in box gives up the keyboard so the list's
            // keys (Space, Enter, Left, Right, m) don't type into it; it gets it back on closing.
            Hub.SettingsOpening = () => { _savedInput = UIInput.selection; if (_savedInput != null) _savedInput.isSelected = false; };
            Hub.SettingsClosing = () => { if (_savedInput != null) { _savedInput.isSelected = true; _savedInput = null; } };
#if DEV_TOOLS
            host.AddComponent<DevTools>();
#endif
        }

        public bool Typing() { return Keys.Typing(); }

        public string HelpText { get { return Hotkeys.Help; } }

        public IList<HubSetting> Settings { get { return EmilyIsAwayAccess.Settings.All; } }

        // Emily is Away's list never paused the game; its hooks hold the typing instead.
        public bool PauseInSettings { get { return false; } }

        public bool AnnouncesUpdates { get { return true; } }

        // The chapter menu.
        public bool OnMainMenu() { return Object.FindObjectOfType<MenuPanelBehavior>() != null; }
    }
}
