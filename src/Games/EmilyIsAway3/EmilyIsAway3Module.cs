using System.Collections.Generic;
using EmilyIsAwayHub;
using HarmonyLib;
using UnityEngine;

namespace EmilyIsAway3Access
{
    // Emily is Away <3 (Unity 2018.4): Facenook, chats and the web pages.
    public sealed class EmilyIsAway3Module : IHubModule
    {
        public void Initialize(GameObject host)
        {
#if DEV_TOOLS
            // Before the game's own patches: the test sandbox must be in place first.
            if (host.AddComponent<TestDriver>() == null) Plugin.Log.LogError("TestDriver could not be added.");
#endif
            Hub.Patch(new Harmony("shaysters.emilyisawayhub.emilyisaway3"), typeof(EmilyIsAway3Module).Assembly);
            Hooks.TextEntryActiveFn = () => Reader.FocusedBox() != null;
            host.AddComponent<ChatState>();
            host.AddComponent<Posts>();
            host.AddComponent<Reader>();
            host.AddComponent<Screens>();
        }

        public bool Typing() { return Keys.Typing(); }

        public string HelpText { get { return Keys.Help; } }

        public IList<HubSetting> Settings { get { return EmilyIsAway3Access.Settings.All; } }

        public bool PauseInSettings { get { return true; } }

        public bool AnnouncesUpdates { get { return true; } }

        // The Facenook main menu, once its page has loaded.
        public bool OnMainMenu()
        {
            FFApplicationManager app = FFApplicationManager.Instance;
            return app != null && app.webpage != null && !app.webpage.IsLoading && app.webpage.CurrentWebType == WebpageType.FacebookMainMenu;
        }
    }
}
