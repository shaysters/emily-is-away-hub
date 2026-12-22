using System;
using EmilyIsAwayAccess.Speech;
using EmilyIsAwayHub;
using UnityEngine;

namespace EmilyIsAwayAccess
{
    // When keys belong to typing, and which keys the mod used this frame.
    internal static class Keys
    {
        // The mod acted on a key this frame, so the game shouldn't also type a letter with it.
        public static void UseKey() { Hub.UseKey(); }
        public static bool ModUsedKeyThisFrame { get { return Hub.ModUsedKeyThisFrame; } }

        public static bool Ctrl() { return Hub.Ctrl(); }

        // A Ctrl key pressed on its own: the game would count it as a typing key press.
        public static bool CtrlDownAlone() { return Hub.CtrlDownAlone(); }

        // Typing in a sign-in box.
        public static bool TypingIntoBox() { return UIInput.selection != null; }

        // A chosen reply is being typed out, or is ready and waiting for Enter.
        public static bool TypingReply()
        {
            DisplayManagerBehavior dmb = Watcher.Dmb;
            if (dmb == null || !dmb.IsShowing) return false;
            ChatButtonsBehavior buttons = Watcher.Buttons;
            return dmb.textWriter.CanTapToType || (buttons != null && buttons.sendButton != null && buttons.sendButton.isEnabled);
        }

        // Anything being typed: every key belongs to the typing then.
        public static bool Typing() { return TypingIntoBox() || TypingReply(); }
    }

    // This game's own keys (r, h and m are the hub's). While something is being typed (a reply,
    // from picking it until it's sent, or a sign-in box), every key types and the letter keys
    // stay quiet; hold Ctrl to use them then. A key the mod uses doesn't also type a letter.
    //   Page Up / Page Down   read the previous / next chat line (always)
    //   Ctrl+Home / Ctrl+End  jump to the first / latest chat line (always)
    //   C                     repeat the three reply choices
    //   I                     open your buddy's profile (in the chat window)
    //   B                     describe your buddy icon and your buddy's icon
    internal class Hotkeys : MonoBehaviour
    {
        public const string Help =
            "Keys. Up and Down arrows, or Tab and Shift Tab: move between the controls of the open window. Home and End: first and last control. " +
            "Enter or Space: press the focused control. " +
            "1, 2, 3: pick a reply. Then any key types it, and Enter sends it. While a reply is being typed, use Ctrl with the mod's letter keys. " +
            "Page Up and Page Down: read the chat line by line. Ctrl Home and Ctrl End: first and latest line. " +
            "C: repeat the reply choices. I: open your buddy's profile. B: describe your buddy icon and your buddy's icon. " +
            "R: repeat the last thing said. M: mod settings. H: this help. Escape in a chat: the game's prompt to log off.";

        private void Update()
        {
            try
            {
                if (Hub.SettingsOpen) return;
                bool used = true;
                if (Input.GetKeyDown(KeyCode.PageUp)) Review(-1);
                else if (Input.GetKeyDown(KeyCode.PageDown)) Review(1);
                else if (Input.GetKeyDown(KeyCode.End) && Keys.Ctrl()) Review(int.MaxValue);
                else if (Input.GetKeyDown(KeyCode.Home) && Keys.Ctrl()) Review(int.MinValue);
                else used = false;
                if (used) { Keys.UseKey(); return; }

                // Letter keys: on their own only when nothing is being typed; with Ctrl always.
                if (!Hub.LetterKeysFree()) return;
                used = true;
                if (Input.GetKeyDown(KeyCode.C))
                    Say.Now(Chat.Choices.Length > 0 ? Chat.Choices : "No choices right now.");
                else if (Input.GetKeyDown(KeyCode.I) && Navigator.ChatHasFocus)
                {
                    ChatButtonsBehavior b = FindObjectOfType<ChatButtonsBehavior>();
                    if (b != null) b.DidPressInfoBButton();
                }
                else if (Input.GetKeyDown(KeyCode.B))
                    Say.Now(BuddyIconsPatch.Text.Length > 0 ? BuddyIconsPatch.Text : "No chat open yet.");
                else used = false;
                if (used) Keys.UseKey();
            }
            catch (Exception e) { Plugin.Log.LogError("Hotkeys: " + e); }
        }

        private static void Review(int step)
        {
            if (Chat.Log.Count == 0) { Say.Now("No chat yet."); return; }
            int i;
            if (step == int.MaxValue) i = Chat.Log.Count - 1;
            else if (step == int.MinValue) i = 0;
            else i = Chat.ReviewIndex + step;
            if (i < 0) { i = 0; Say.Now("Top. " + Chat.Log[i]); Chat.ReviewIndex = i; return; }
            if (i >= Chat.Log.Count) { i = Chat.Log.Count - 1; Say.Now("Bottom. " + Chat.Log[i]); Chat.ReviewIndex = i; return; }
            Chat.ReviewIndex = i;
            Say.Now(Chat.Log[i]);
        }
    }
}
