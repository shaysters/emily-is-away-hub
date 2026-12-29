# Emily is Away Hub

Emily is Away Hub is one mod that makes all three Emily is Away games by Kyle Seeley playable with a screen reader: Emily is Away, Emily is Away Too (with Emily Online, the messenger that comes with it) and Emily is Away <3. It works out which game it's in, and the main keys are the same in every game.

It reads every chat message, the reply choices, what your character types (and erases), notifications, profiles and away messages, and the little captions like "emily will remember that". It makes the sign-in windows, buddy icons, buddy lists, menus, installers and every Facenook page work from the keyboard, and it describes the buddy icons, photos and pictures. It works with NVDA, JAWS and other Windows screen readers, and falls back to Windows' built-in voices if no screen reader is running. If your screen reader has a braille display connected, everything the mod reads goes to braille too.

Emily is Away Hub replaces the three separate mods: Emily is Away Access, Emily is Away Too Access (with Emily Online Access) and Emily is Away 3 Access.

- Join the Discord to chat, get help or report problems: <https://discord.gg/KNDXhztGGK>
- Support Shaysters on Patreon: <https://patreon.com/ShayMods626>

Version 2.0.0. See [CHANGELOG.md](CHANGELOG.md) for what has changed.

## Requirements

- Any of the games, for Windows:
  - Emily is Away, from Steam (<https://store.steampowered.com/app/417860/Emily_is_Away/>) or itch.io (<https://kyleseeley23.itch.io/emilyisaway>). Both are free.
  - Emily is Away Too, from Steam (<https://store.steampowered.com/app/523780/Emily_is_Away_Too/>). The itch.io purchase (<https://kyleseeley23.itch.io/emilyisawaytoo>) comes with a Steam key. Emily Online needs Steam, Steam chat allowed on your account, and friends who own the game to chat with.
  - Emily is Away <3, from Steam (<https://store.steampowered.com/app/978460/Emily_is_Away_3/>) or itch.io (<https://kyleseeley23.itch.io/emilyisaway3>).
- A screen reader such as NVDA or JAWS (optional; without one, the mod uses Windows' built-in speech).

## Installing

1. Close the game if it's running.
2. Download **EmilyIsAwayHubInstaller.exe** from the [latest release](https://github.com/shaysters/emily-is-away-hub/releases/latest).
3. Run it. It finds the three games by itself, from Steam, the itch app, Epic, GOG, the Xbox app or another store, and also if you unpacked them in your Downloads, Desktop or Documents folder or in a folder called Games. Choose the game to install into. If it can't find one, use the Browse button next to the game folder and choose the folder that contains the game's program: `emily is away.exe`, `EmilyIsAwayToo.exe` or `Emily3.exe`.
4. Choose **Install**. The installer also installs BepInEx, the mod loader the mod needs (in Emily is Away Too, a second time in its `EmilyOnline` folder for Emily Online). It removes the old mod for that game if it's there.
5. Start the game from Steam as usual. The mod says "Emily is Away Hub 2.0 loaded".

Install once for each game you have: the same installer does all three.

In Emily is Away, a small window called **Emily Is Away Configuration** opens first, with the screen resolution, a Windowed checkbox, Play! and Quit. It's a normal Windows dialog, so your screen reader reads it. Press **Enter** to choose Play!.

In Emily is Away Too, Steam asks whether to play Emily is Away Too or Emily Online. The mod works in both.

If the installer won't start and mentions `VCRUNTIME140.dll`, install the [Microsoft Visual C++ Redistributable (x64)](https://aka.ms/vs/17/release/vc_redist.x64.exe) and try again.

### Copies from itch.io

The installer finds copies from the itch app, and zips you unpacked in your Downloads, Desktop or Documents folder or in a folder called Games. For a copy anywhere else, use the Browse button and choose the folder you unzipped the game into. If you use the itch app, the game is usually in a folder named after it inside `%APPDATA%\itch\apps` (typing `%APPDATA%` in File Explorer's address bar takes you to your AppData\Roaming folder).

The itch.io copy of Emily is Away is version 1.1 of the game, from before the Steam version added the last twelve secret buddy icons and Steam achievements. Without Steam there are no achievements to announce; everything else is the same.

### Updating and uninstalling

Keep the installer. Run it again to update to the newest version, or to uninstall. Close the game first. The mod tells you on the main menu (in Emily is Away, the chapter menu) when an update is available.

### Installing by hand

If you'd rather not use the installer:

1. Install BepInEx 5.4.23.5 for **32-bit** Windows: download `BepInEx_win_x86_5.4.23.5.zip` from the [BepInEx releases](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5) and extract it into the game folder. For Emily Online, extract the same zip a second time into the `EmilyOnline` folder inside the Emily is Away Too folder.
2. Download **EmilyIsAwayHub.zip** from the same release as the installer. Copy its `BepInEx` folder and the two `EmilyIsAwayHub-` files into the game folder.
3. Emily is Away Too only: also copy the zip's `EmilyOnline` folder into the game folder.
4. Emily is Away only: also copy the `BepInEx` folder from the zip's `For Emily is Away only` folder into the game folder, and let it replace `BepInEx\config\BepInEx.cfg`. That file tells BepInEx to start from the game's loading screen; without it the mod never loads in this game. Don't put it in the other two games.

The game folder is the one that contains the game's program. On a default Steam install those are:

```
C:\Program Files (x86)\Steam\steamapps\common\Emily is Away
C:\Program Files (x86)\Steam\steamapps\common\Emily is Away Too
C:\Program Files (x86)\Steam\steamapps\common\Emily is Away 3
```

To uninstall a manual install, delete the `BepInEx\plugins\EmilyIsAwayHub` folder (and in Emily is Away Too, `EmilyOnline\BepInEx\plugins\EmilyIsAwayHub`) and the files `EmilyIsAwayHub-README.md` and `EmilyIsAwayHub-CHANGELOG.md` from the game folder. To remove BepInEx as well, also delete the `BepInEx` folder, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` and `changelog.txt` (in Emily is Away Too, in both the game folder and the `EmilyOnline` folder). The mod doesn't change any of the game's own files.

### Moving from the old Emily is Away mods

The installer removes the old mod for the game you install into: Emily is Away Access, Emily is Away Too Access with Emily Online Access, or Emily is Away 3 Access. Your old installers keep working too: they now install Emily is Away Hub.

Your settings from the old mods are carried over the first time the hub starts in each game.

If you hear "The old accessibility mod for this game is still installed", Emily is Away Hub has found one of the old mods and is staying quiet so the two don't talk over each other. Run the Emily is Away Hub installer again for that game, or delete the old mod's folder by hand:

- Emily is Away: `BepInEx\plugins\EmilyIsAwayAccess`
- Emily is Away Too: `BepInEx\plugins\EmilyIsAwayTooAccess`, and for Emily Online `EmilyOnline\BepInEx\plugins\EmilyOnlineAccess`
- Emily is Away <3: `BepInEx\plugins\EmilyIsAway3Access`

## Playing

### Emily is Away

The whole game is a chat with Emily on an old instant messenger, one chapter per year from 2002 to 2006.

- **Chat:** every message is read as it arrives ("emerly35: hi!"), along with sign-ons, away messages, "emerly35 is typing..." and the captions under the chat.
- **Replying:** you hear the three choices, for example "Reply with 1. hey. 2. hello. 3. howdy." Press 1, 2 or 3. Then press any keys to type the reply, one letter per key press, just like the game. Each word is read as it's typed. When your character erases something and writes something else, you hear "erased" and what was erased. When the message is finished you hear "Ready to send"; press **Enter**.
- **Sign-in (Chapter 1):** type your screen name and first name, or use the Random buttons. Each letter is read back as you type.
- **Buddy icons:** at the start of each chapter you pick a buddy icon. Each icon is read with its name and a short description of the picture. When the chat starts, you hear your icon and Emily's.
- **Secret icons:** Chapter 1's icon settings have a "?" tab of secret icons. You unlock them by signing in with special screen names. The game gives no hints, but the mod can: turn on **Secret icon hints** in the settings.
- **Buddy list and profiles:** in the chat window, when no reply is being typed, Up and Down move between the two taskbar buttons (buddy list and chat). Open the buddy list, then press Enter on a buddy to hear their profile and away message.
- **Pop-ups** read their message and start on Cancel, so pressing Enter by accident can't reset your progress. The chapter menu starts on your newest chapter; choosing an older one asks first.

### Emily is Away Too

The game is two chats at once, with Emily and with Evelyn, over the school year from 2006 to 2007.

- **First start:** the game opens with a fake installer. Each page is read, and you pick a desktop background; each background is described. The game really does save that picture to your Windows desktop.
- **Chat:** every message is read as it arrives ("punk4eva: yoooo sam!"), along with sign-ons, away messages, "is typing..." and the captions. Messages in the window you're not looking at are read too (you can turn that off).
- **Two windows:** press **Tab** to switch between Emily's and Evelyn's windows. When the chats start, Tab also opens the window that's waiting for you. Secret buddies' chats open from the buddy list; Tab takes you back.
- **Replying** works as in the first game: 1, 2 or 3, then any keys, then **Enter** when you hear "Ready to send".
- **Reply timers:** some replies have a time limit. You hear "timed reply" and how many seconds you have, and warnings at 10 and 5 seconds. By default the mod makes timers twice as long; you can change that or switch timers off in the settings.
- **Typing an answer:** a few times you type your own short answer, like a nickname. Each letter is read, Backspace erases, Enter sends.
- **Links:** when someone sends a link, press **L** to open the newest one in your web browser. The story notices whether you opened it.
- **Files:** when someone sends a file, Accept is selected; press Enter to accept, or Down to Decline. Accepted files really are saved to your desktop by the game.
- **Buddy icons and profile:** at the start of each chapter you pick an icon (each is described), then answer three profile questions with 1, 2 or 3.
- **Colours:** the Text colour and Background colour buttons open a colour picker; each colour is read by name.
- **End of a chapter:** when the chats are over, you hear that you can sign out. Find **Sign out** in the controls (End takes you near it) and press Enter.
- **The ending, the icon gallery and Export Log** are read too: the gallery lists every icon with its description or the game's hint, and Enter code takes secret codes.

### Emily Online

Emily Online is a real instant messenger for chatting with your Steam friends who also own Emily is Away Too.

- **Starting:** you hear "Emily Online", the welcome text, and how many of your Steam friends are in your buddy list and online.
- **Buddy list:** Up and Down move through your friends; each is read with their status and "new message" if they've written to you. Enter opens a chat.
- **Chatting:** the message box has the keyboard: just type. Each letter is read as you type, Backspace reads what it erased, and Enter sends. Messages are read as they arrive, with the buddy's name; "Sent." confirms yours.
- **Emotes, Warn and profiles:** the Emotes button opens the game's eight smileys, read by name (emotes in messages are read by name too). Warn warns your buddy. Buddy's profile and Your profile read the profile, and you can edit yours.

### Emily is Away <3

The game is a fake web browser showing Facenook, the game's 2008 Facebook. Chats happen in the chat bar at the bottom, like Facebook chat in 2008.

- **Pages:** when a page finishes loading you hear its name and then the page from the top.
  - Down: next item, the way a screen reader's browse mode works. Items are text, links, buttons, text boxes and described pictures.
  - Up: previous item.
  - Enter: press a link or button.
- **Signing up:** type a username, first and last name, or use the Randomize links. The birthday is two drop-down lists: press Enter on one, pick from the list. Then pick a profile picture; each one is described.
- **Pop-ups:** friend requests, photos, events and the other pop-ups are read when they open, and the arrow keys stay inside them. Escape closes one.
- **Photos and profile pictures:** every photo is described, with its caption and who's in it. In the photo viewer, Left and Right go to the previous and next photo.
- **Chat and posts:** messages are read as they arrive ("Mat: yooo abby!!!"). Replies, status updates, wall posts and comments work like the other games: pick 1, 2 or 3, type with any keys, press Enter when you hear "Ready to send" or "Ready to post".
- **Switching chats:** Tab switches between open chats. When no chat is open, Tab opens the one waiting for your reply. Press **L** to open a link someone sent.
- **Notes, quizzes, gifts, events, the 2020 home page, logging in as Mat, secret apps and the story's end** are all read and work from the keyboard.
- **Ending a chapter:** when the story is done, the Account list in the chat bar has a Log Out button that ends the chapter.

New Steam achievements are announced in every game, since Steam only shows them as a picture.

## Keys

| Key | Where | What it does |
|---|---|---|
| Up | Windows, menus and pages | Previous control, or previous item on a page. |
| Down | Windows, menus and pages | Next control, or next item on a page. |
| Shift+Tab | Windows, Emily is Away | Previous control, the same as Up. |
| Tab | Windows, Emily is Away | Next control, the same as Down. |
| Home | Windows, menus and pages | Jump to the first control, or the top of a page. |
| End | Windows, menus and pages | Jump to the last control, or the bottom of a page. |
| Enter or Space | Windows, menus and pages | Press the focused control or link. |
| Left | Sliders | Lower the value. In the <3 photo viewer, the previous photo. |
| Right | Sliders | Raise the value. In the <3 photo viewer, the next photo. |
| 1 | Chat | Pick the first reply (the game's own key). |
| 2 | Chat | Pick the second reply (the game's own key). |
| 3 | Chat | Pick the third reply (the game's own key). |
| Any key | Chat | Type your reply, one letter per key press (the game's own keys). |
| Enter | Chat | Send your reply when it's ready (the game's own key). |
| Tab | Chat, Too and <3 | Switch chats, or open the chat that's waiting. |
| Page Up | Chat | Read the previous chat line. |
| Page Down | Chat | Read the next chat line. |
| Ctrl+Home | Chat | Read the first chat line. |
| Ctrl+End | Chat | Read the latest chat line. |
| c | Chat | Repeat the reply choices. |
| i | Chat | Open your buddy's profile. |
| b | Chat, Emily is Away | Describe your buddy icon and your buddy's icon. |
| t | Chat, Too | Time left on a reply timer. |
| w | Chat, Too and <3 | Which window or chat you're in, and what's waiting. |
| l | Chat, Too and <3 | Open the newest link in the chat, or the one picked with Shift+l. |
| Shift+l | Chat, Too and <3 | Step back through older links. |
| Escape | Pop-ups, <3 | Close it (its close, Cancel or collapse button). In an Emily is Away chat, the game's own prompt to log off. |
| r | Everywhere | Repeat the last thing the mod said. |
| h | Everywhere | Hear the list of keys for this game. |
| m | Everywhere | Open or close the mod's settings. |

While a reply or post is being typed (from picking it until it's sent), or while you're in a text box, every key types and the mod's letter keys stay quiet. To use one then, hold Ctrl:

- Ctrl with any of the mod's letters, such as Ctrl+c or Ctrl+r: what that letter does in the table above.
- Ctrl+Up: what Up does.
- Ctrl+Down: what Down does.

These always read the chat, and don't type a letter:

- Page Up
- Page Down
- Ctrl+Home
- Ctrl+End

Keys that belong to your screen reader or Windows never type your reply: the NVDA key (Insert or Caps Lock), Shift, Ctrl, Alt, the Windows key, Escape, Tab and the F keys.

In Emily Online the message box has the keyboard, so the mod's letter keys go with Ctrl there:

| Key | Where | What it does |
|---|---|---|
| Up | Emily Online | Previous buddy in the list, or previous control in the window. |
| Down | Emily Online | Next buddy in the list, or next control in the window. |
| Home | Emily Online | First buddy or control. |
| End | Emily Online | Last buddy or control. |
| Enter | Buddy list | Open a chat with the buddy. |
| Any key | Message box | Type your message; each letter is read. |
| Enter | Message box | Send the message (the game's own key). |
| Page Up | Chat | Read the previous line of the chat. |
| Page Down | Chat | Read the next line of the chat. |
| Ctrl+Home | Chat | Read the first line. |
| Ctrl+End | Chat | Read the latest line. |
| Ctrl+w | Chat | Who you're chatting with, their status, and what you've typed so far. |
| Ctrl+i | Chat | Open your buddy's profile. |
| Ctrl+r | Emily Online | Repeat the last thing the mod said. |
| Ctrl+h | Emily Online | Hear the list of keys. |
| Ctrl+m | Emily Online | Open or close the mod's settings. |

Outside the message box, the same keys work without Ctrl.

## Settings

Press **m** anywhere in the game, or **Ctrl+m** while you're typing, to open the settings.

- Up: previous setting.
- Down: next setting.
- Enter, Space, Left or Right: change a setting.
- Escape or **m**: close the list.

While the list is open your keys don't type into your reply or pick a choice; in Emily is Away Too and <3 the game is paused too (reply timers stop). Changes are saved immediately.

Each game has its own list. The lists for Emily is Away, Emily is Away Too and <3 end with:

- **Announce available updates** (on): when a newer version of the mod is out, say so on the main menu. The mod asks GitHub for the latest version once each time the game starts; nothing else is sent. Emily Online leaves this to Emily is Away Too.

### Emily is Away

- **Read each word while typing** (on).
- **Read the finished message before sending** (on): say "Ready to send" and the whole message. With this off, your message is read when it's sent instead.
- **Read erased text** (on): including one-letter typo fixes.
- **Read when your buddy is typing** (on).
- **Put your Steam friends in the chapter 1 buddy list** (off): the game normally copies two of your real Steam friends into the 2002 buddy list with made-up profiles. The mod stops that unless you turn this on.
- **Secret icon hints, spoilers** (off): each locked secret icon says which icon it is, a word to put in your screen name to unlock it (spelled out), and whether it earns an achievement.

### Emily is Away Too

- **Reply timers** (twice as long): off (no time limit), normal length, twice as long, or three times as long.
- **Warn when a reply timer is running out** (on).
- **Read messages in the window you're not looking at** (on): with this off you only hear "New message from ..." once, until you switch to that window.
- **Read each word while typing** (on).
- **Read erased text** (on).
- **Read the finished message before sending** (on).
- **Read when a buddy is typing** (on).
- **Read each letter you type in text boxes and your own answers** (on): if your screen reader already says the keys you type, turn this off.

### Emily Online

- **Read each letter as you type** (on).
- **Read messages from buddies whose chat isn't open** (on).
- **Read status changes** (only the buddy you're chatting with): or every buddy, or off.
- **Read when a buddy is typing** (on).
- **Read your own messages when sent** (off): with this off you hear "Sent." instead.

### Emily is Away <3

- **Read messages in chats you're not looking at** (on).
- **Read each word while typing a reply** (on).
- **Read erased text** (on).
- **Read the finished message before sending** (on).
- **Read when someone is typing** (on).
- **Read your own messages when sent** (off).
- **Read when friends come online or go offline** (on).
- **Read each letter you type in text boxes** (on).
- **Read each new page when it finishes loading** (on): with this off you only hear the page's name.
- **Secret hints, spoilers** (off): the Secrets page in the main menu also lists every secret you haven't found yet, with the codes that unlock it.

The games' own settings are on their menus: Emily is Away's in the configuration window before it starts, Emily is Away Too's on the main menu's Settings button, Emily Online's at the bottom of the buddy list, and <3's behind the Settings button in the browser bar. Type assist, in Too and <3, makes your character type replies by themself.

## Troubleshooting

The mod's settings are in `BepInEx\config\EmilyIsAwayHub-settings.txt` in the game folder (Emily Online: `EmilyOnline\BepInEx\config\EmilyIsAwayHub-settings.txt`), and its log is `BepInEx\LogOutput.log` (Emily Online: `EmilyOnline\BepInEx\LogOutput.log`). Everything the mod says is in the log on lines starting with `SAY`. If something goes wrong, include the log when you report it.

- **No speech at all:** if `BepInEx\LogOutput.log` doesn't exist, BepInEx didn't start: check that `winhttp.dll` is in the game folder (or in `EmilyOnline` for Emily Online) and that you installed the 32-bit BepInEx. In Emily is Away, also make sure you pressed Play! in the configuration window, and that `BepInEx\config\BepInEx.cfg` is the one from the mod. Running the installer again fixes all of these.
- **"The old accessibility mod for this game is still installed":** see [Moving from the old Emily is Away mods](#moving-from-the-old-emily-is-away-mods).
- **Emily Online says it can't start:** it needs Steam running, and Steam chat allowed on your account.

To report a problem or suggest something, open an issue on the [GitHub page](https://github.com/shaysters/emily-is-away-hub/issues) or ask on the Discord.

## Credits

This project was developed by [Shaysters](https://github.com/shaysters). A lot of the code, and the descriptions of the icons and pictures, were written with Claude Code, Anthropic's AI coding assistant.

- Speech and braille through [Prism](https://github.com/ethindp/prism) by Ethin Probst, MPL-2.0.
- The installer is built with [Loadstone](https://github.com/bradjrenshaw/loadstone) by [Bradley Renshaw](https://github.com/bradjrenshaw).
- Mods are loaded by [BepInEx](https://github.com/BepInEx/BepInEx).

Emily is Away, Emily is Away Too and Emily is Away <3 are made by Kyle Seeley. This mod isn't affiliated with or endorsed by Kyle Seeley.

The mod is under the [MIT license](https://github.com/shaysters/emily-is-away-hub/blob/main/LICENSE): you may use, change and share it, as long as the copyright notice and the license stay with it. Parts made by other people, such as Prism, keep their own licenses.

## For developers

Build instructions and how the mod works are in [DEVELOPING.md](https://github.com/shaysters/emily-is-away-hub/blob/main/DEVELOPING.md).
