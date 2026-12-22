using System.Collections.Generic;
using UnityEngine;

namespace EmilyIsAwayHub
{
    // One game's part of the mod: everything that reads that game's own screens. The hub loads
    // the one that matches the running game from Games\EmilyIsAwayHub.<Game>.dll and creates it
    // with its parameterless constructor.
    public interface IHubModule
    {
        // Install patches (Hub.Patch) and add components to host, a hidden object that lives as
        // long as the game.
        void Initialize(GameObject host);

        // Something is being typed (a reply, a text box): every key types then, so the mod's
        // letter keys only work with Ctrl.
        bool Typing();

        // What h says: this game's keys, in sentences.
        string HelpText { get; }

        // This game's settings, in the order the settings list reads them.
        IList<HubSetting> Settings { get; }

        // Stop the game's clock while the settings list is open (reply timers, typing).
        bool PauseInSettings { get; }

        // Whether this program says when an update is out (Emily Online doesn't), and where:
        // the hub announces it once OnMainMenu() has been true for a moment and speech is quiet.
        bool AnnouncesUpdates { get; }
        bool OnMainMenu();
    }
}
