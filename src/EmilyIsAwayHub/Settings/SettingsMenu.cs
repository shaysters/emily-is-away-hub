using System;
using System.Collections.Generic;
using UnityEngine;

namespace EmilyIsAwayHub.Settings
{
    // The settings list, opened with m (Ctrl+M while typing). Up/Down or Tab/Shift+Tab move,
    // Home/End jump, Left/Right/Enter/Space change the value, Escape or m closes. In games whose
    // module asks for it the game is paused while it's open (time stops), and the modules' hooks
    // keep the game's own keys quiet (Hub.SettingsOpen), so keys only go to the list.
    internal class SettingsMenu : MonoBehaviour
    {
        public static bool Open { get; private set; }
        private static int _closedOn = -1;
        private int _at;
        private float _timeScale = 1f;
        private bool _paused;

        public static bool HoldsKeys { get { return Open || _closedOn == Time.frameCount; } }

        public static SettingsMenu Instance;

        private void Awake() { Instance = this; }

        // The game's settings, then the hub's (where this program announces updates).
        private static List<HubSetting> Items()
        {
            var list = new List<HubSetting>(HubSettings.Game);
            if (Hub.Module == null || Hub.Module.AnnouncesUpdates) list.Add(Hub.UpdateCheckSetting);
            return list;
        }

        private void Update()
        {
            try
            {
                if (Hub.Module == null) return;
                if (!Open)
                {
                    if (Input.GetKeyDown(KeyCode.M) && Hub.LetterKeysFree() && !HoldsKeys) { Hub.UseKey(); Show(); }
                    return;
                }
                bool tab = Input.GetKeyDown(KeyCode.Tab);
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.M)) Close();
                else if (Input.GetKeyDown(KeyCode.DownArrow) || (tab && !Hub.Shift())) Move(1);
                else if (Input.GetKeyDown(KeyCode.UpArrow) || (tab && Hub.Shift())) Move(-1);
                else if (Input.GetKeyDown(KeyCode.Home)) { _at = 0; Read(); }
                else if (Input.GetKeyDown(KeyCode.End)) { _at = Items().Count; Read(); }
                else if (Input.GetKeyDown(KeyCode.LeftArrow)) Change(-1);
                else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.Return)
                         || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space)) Change(1);
            }
            catch (Exception e) { Hub.Log.LogError("SettingsMenu: " + e); }
        }

        public void Show()
        {
            Open = true;
            _at = 0;
            Run(Hub.SettingsOpening);
            _paused = Hub.Module.PauseInSettings;
            if (_paused)
            {
                _timeScale = Time.timeScale;
                Time.timeScale = 0f;
            }
            Hub.Now((_paused ? "Mod settings, game paused. " : "Mod settings. ") + Describe(0));
        }

        public void Close()
        {
            Open = false;
            _closedOn = Time.frameCount;
            if (_paused) Time.timeScale = _timeScale;
            Run(Hub.SettingsClosing);
            HubSettings.Save();
            Hub.Now("Settings closed.");
        }

        private static void Run(Action a)
        {
            if (a == null) return;
            try { a(); } catch (Exception e) { Hub.Log.LogError("Settings list: " + e); }
        }

        private void Move(int by)
        {
            int n = Items().Count + 1;   // the last item is "Close"
            _at = (_at + by + n) % n;
            Read();
        }

        public void Change(int by)
        {
            List<HubSetting> items = Items();
            if (_at >= items.Count) { Close(); return; }
            HubSetting s = items[_at];
            s.Step(by);
            HubSettings.Save();
            Hub.Now(s.Value);
        }

        private void Read() { Hub.Now(Describe(_at)); }

        private static string Describe(int i)
        {
            List<HubSetting> items = Items();
            if (i >= items.Count) return "Close";
            return items[i].Name + ", " + items[i].Value;
        }

        // For the test drivers: move to item i (0-based).
        public void Pick(int i) { _at = Mathf.Clamp(i, 0, Items().Count); Read(); }
    }
}
