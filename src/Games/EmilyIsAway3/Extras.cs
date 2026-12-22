using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using EmilyIsAway3Access.Speech;
using HarmonyLib;
using Steamworks;
using Version = System.Version;
using UnityEngine;
using UnityEngine.Networking;

namespace EmilyIsAway3Access
{
    // Steam shows a new achievement only as a picture: say it.
    [HarmonyPatch(typeof(SteamManager), nameof(SteamManager.SetAchievement))]
    internal static class AchievementSaid
    {
        private static void Prefix(SteamManager __instance, CheevoEnum cheevo, out string __state)
        {
            __state = null;
            try
            {
                if (!SteamManager.Initialized) return;
                string id = Traverse.Create(__instance).Method("NameForAchievement", cheevo).GetValue<string>();
                bool had;
                if (string.IsNullOrEmpty(id) || !SteamUserStats.GetAchievement(id, out had) || had) return;
                __state = id;
            }
            catch (Exception e) { Plugin.Log.LogDebug("Achievement check: " + e.Message); }
        }

        private static void Postfix(string __state)
        {
            if (__state == null) return;
            string name = null;
            try { name = SteamUserStats.GetAchievementDisplayAttribute(__state, "name"); } catch { }
            Tell.Queue("Achievement unlocked: " + (string.IsNullOrEmpty(name) ? __state : name));
        }
    }

    // "Secret hints, spoilers": the Secrets page also lists the secrets you haven't found,
    // with the code that unlocks each one.
    internal static class SecretHints
    {
        public static string For(FBMainMenuSecrets page)
        {
            if (!Settings.SecretHints.On || page == null) return null;
            var objects = Traverse.Create(page).Field("secretObjects").GetValue<List<FBSecretObject>>();
            if (objects == null) return null;
            List<FBSecretsType> unlocked = PlayerValues.UnlockedSecrets ?? new List<FBSecretsType>();
            var parts = new List<string>();
            foreach (FBSecretObject o in objects.OrderBy(x => (int)x.secretsType))
            {
                if (o == null || unlocked.Contains(o.secretsType) || o.codes == null || o.codes.Length == 0) continue;
                parts.Add(Tell.Plain(o.secretName) + " (" + Tell.Plain(o.secretCaption) + "): type " + string.Join(" or ", o.codes));
            }
            if (!PlayerValues.MustacheModeUnlocked)
            {
                string code = Traverse.Create(page).Field("supersecretCode").GetValue<string>();
                if (!string.IsNullOrEmpty(code)) parts.Add("Moustache mode: type the letters " + string.Join(" ", code.ToCharArray().Select(ch => ch.ToString()).ToArray()) + " (they're hidden in the game's adverts)");
            }
            return parts.Count == 0 ? "Secret hints: you've found every secret that has a code." : "Secret hints, spoilers. Not found yet: " + string.Join(". ", parts.ToArray()) + ".";
        }
    }
}
