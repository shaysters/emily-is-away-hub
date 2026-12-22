# Developing Emily is Away Hub

## How it fits together

All three games are 32-bit Unity games on old Mono (.NET 3.5), loaded by BepInEx 5.4.23.5 x86:

| Game | Program | Unity | Module |
|---|---|---|---|
| Emily is Away (Steam) | `emily is away.exe` | 2017.4 | `EmilyIsAwayHub.EmilyIsAway.dll` |
| Emily is Away (itch.io 1.1) | `emily is away.exe` | 4.6 | the same |
| Emily is Away Too | `EmilyIsAwayToo.exe` | 2017.4 | `EmilyIsAwayHub.EmilyIsAwayToo.dll` |
| Emily Online (`EmilyIsAwayToo\EmilyOnline`) | `EmilyOnline.exe` | 5.6 | `EmilyIsAwayHub.EmilyOnline.dll` |
| Emily is Away <3 | `Emily3.exe` | 2018.4 | `EmilyIsAwayHub.EmilyIsAway3.dll` |

`EmilyIsAwayHub.dll` (`src/EmilyIsAwayHub`) is the only BepInEx plugin. On start it:

1. starts Prism (speech and braille; loaded with `LoadLibraryW`, because old Mono can't `DllImport` from the plugin folder),
2. picks the game from the program's name (`GameCatalog`),
3. stays quiet and says so if the old separate mod for that game is still installed (`OldMods`),
4. loads `Games/EmilyIsAwayHub.<Game>.dll` and its `IHubModule`,
5. loads the settings (`BepInEx/config/EmilyIsAwayHub-settings.txt`, one `<Game>.<Key>=<index>` or `Hub.<Key>=<index>` line each; the old mod's file is carried over the first time),
6. adds the hub's keys (r, h, m), the settings list and the update check, then lets the module start.

The hub is built against the itch.io copy's Unity 4.6 `UnityEngine.dll`, which the newer Unity versions forward to their modules, so the same DLL loads in every game. It references only `UnityEngine`, BepInEx, Harmony and the .NET 3.5 system libraries. The Emily is Away module is built the same way, so it runs on both copies of that game.

Emily is Away needs `game/BepInEx.cfg`: it sets BepInEx's entry point to `LoadingScreenBehavior`'s static constructor in `Assembly-CSharp.dll`, because the default entry point comes too late in that game.

Emily Online is its own program with its own BepInEx in the `EmilyOnline` folder, so the hub is installed twice in Emily is Away Too. Its module shares `Tell`, `Ui`, `Navigator` and `Icons` with the Too module (compiled in with `EMILY_ONLINE` defined).

### What a module gives the hub (`IHubModule`)

- `Initialize(GameObject host)`: patch the game (`Hub.Patch`) and add its components to the hub's hidden object.
- `Typing()`: true while a reply is being typed or a text box has the keyboard. Then the letter keys belong to the game and the mod's letter keys need Ctrl (`Hub.LetterKeysFree()`).
- `HelpText`: what h says.
- `Settings`: the game's own settings (`HubSetting`); the hub adds "Announce available updates" at the end when `AnnouncesUpdates`.
- `PauseInSettings`: stop the game's clock while the settings list is open (Too and <3, as their old mods did).
- `OnMainMenu()`: polled; the update announcement waits until this has been true for 2 seconds and speech has been quiet for 2 seconds.

Modules speak through `Hub.Speak` (each keeps its own small shim, `Say` or `Tell`, that strips the game's text tags first). Every spoken line is written to `BepInEx\LogOutput.log` as `SAY:` or, when it interrupted, `SAY!:`.

`Hub.UseKey()` marks this frame's key as used by the mod, so the game's key listeners (which the modules patch) skip it and no letter is typed. `Hub.SettingsOpening` and `Hub.SettingsClosing` let a module react to the settings list (Emily Online takes the keyboard away from its message box while the list is open).

## Building

You need the .NET SDK (8 or newer) and the games. Each module compiles against its own game's files.

- By default the build looks for the games in `..\EmilyIsAwayHub_TestGames` (made by `tools\setup-test-games.ps1` in the dev repo). Point it elsewhere with `-p:TestGames="C:\Program Files (x86)\Steam\steamapps\common"`, or set `EmilyIsAwayDir`, `EmilyIsAwayTooDir`, `EmilyOnlineDir` and `EmilyIsAway3Dir` one by one. BepInEx must be installed in Emily is Away (its `BepInEx\core` is referenced).
- The hub and the Emily is Away module need the itch.io copy's `UnityEngine.dll`, `UnityEngine.UI.dll` and `Assembly-CSharp.dll` in `lib\unity-4.6` (from `emily is away_Data\Managed` of the free itch.io download). They're the game's files, so they aren't in the repository.

```
dotnet build EmilyIsAwayHub.sln -c Release
```

The build goes to `bin\EmilyIsAwayHub`. `scripts\package-release.ps1` builds without the test tools and makes `dist\EmilyIsAwayHub.zip`.

## Testing (dev repo)

Tests never touch the real games: `tools\setup-test-games.ps1` copies the three Steam folders into `..\EmilyIsAwayHub_TestGames`, and `tools\run-game.ps1` refuses any folder under `steamapps\common`.

- `tools\run-game.ps1 -Game <EmilyIsAway|EmilyIsAwayToo|EmilyOnline|EmilyIsAway3>` installs the dev build into the copy (moving the old mod aside), starts the game minimized and silent, and returns when the hub has loaded. Too, Emily Online and <3 keep their saves in test sandboxes under `%LOCALAPPDATA%`; Emily is Away's registry saves are backed up and put back by `-Stop`.
- `-Scenario tests\scenarios\<game>-<name>.txt` sends a test-driver script and waits for its `flush` line; `-Baseline <file>` then compares the spoken lines with a recording, `-Save <file>` records one. `-OldMod` runs the old separate mod instead, which is how the baselines in `tests\baseline` were recorded.
- `tools\compare-say.ps1` compares the `SAY` lines. A baseline can have `.from` and `.to` files (regexes) to compare only part of a run; `tests\baseline\ignore.txt` lists lines left out everywhere (the game's own shuffles, timing echoes).
- The test drivers (`DevTools.cs`, `TestDriver.cs`, `OnlineTestDriver.cs`, `src\EmilyIsAwayHub\Dev`) are only in the dev repo and only in dev builds. `key <KeyCode> [ctrl] [shift]` presses a pretend key inside the game, which is how the typing-key tests run.
- `dotnet test tests\EmilyIsAwayHub.Tests` runs the unit tests (game detection, version, settings and their carry-over).

## Keys

The hub owns r, h and m in every game; each module keeps its own keys (c, i, b, t, w, l, Page Up and Page Down, Ctrl+Home and Ctrl+End). Checked in the games' code before 2.0.0:

- The games read h, r, m and the other letters only as typing keys (any key types the next letter of a reply), which the Ctrl rule covers.
- Emily is Away's text boxes (NGUI `UIInput`) use Home, End, Page Up, Page Down and Ctrl+C for their cursor, in the sign-in boxes only.
- Emily is Away <3's `DemoBuildManager` reads R, I and M, in demo builds only.
- None of the mod's keys is an F key.

## Releasing

1. Stamp the version (`src\EmilyIsAwayHub\HubVersion.cs`), write `changes-latest.md` and the `CHANGELOG.md` section, commit, push.
2. `powershell -ExecutionPolicy Bypass -File scripts\package-release.ps1`
3. `gh release create vX.Y.Z --draft --title "Emily is Away Hub X.Y.Z" --notes-file changes-latest.md dist\EmilyIsAwayHub.zip`
4. Run the Release workflow (Actions, Release, Run workflow) with the same tag. It adds the installer and `loadstone-release.json` to the draft; tick "publish" to publish.

The Loadstone packages are in `loadstone-packages`: `emily-is-away-games` (the three Steam apps), `emily-is-away-hub`, and the two BepInEx tools. The Emily Online BepInEx, the Emily Online copy of the hub and the Emily is Away `BepInEx.cfg` are installed only where `EmilyOnline\EmilyOnline.exe` or `emily is away.exe` exists.
