using System;
using UnityEngine;

namespace EmilyIsAwayHub
{
    // The keys every game shares: r repeats the last thing the mod said, h says the keys.
    // m (the settings list) is in SettingsMenu. While something is being typed they need Ctrl.
    internal class HubKeys : MonoBehaviour
    {
        private void Update()
        {
            try
            {
                if (Hub.Module == null || Hub.SettingsOpen || !Hub.LetterKeysFree()) return;
                if (Input.GetKeyDown(KeyCode.R)) { Hub.Now(Hub.Last); Hub.UseKey(); }
                else if (Input.GetKeyDown(KeyCode.H)) { Hub.Now(Hub.Module.HelpText); Hub.UseKey(); }
            }
            catch (Exception e) { Hub.Log.LogError("HubKeys: " + e); }
        }
    }
}
