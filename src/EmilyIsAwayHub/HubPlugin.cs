using System;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using EmilyIsAwayHub.Settings;
using EmilyIsAwayHub.Speech;
using UnityEngine;

namespace EmilyIsAwayHub
{
    // The one BepInEx plugin. It works out which Emily game is running, starts speech, and loads
    // that game's module from the Games folder next to it.
    [BepInPlugin("shaysters.emilyisawayhub", HubVersion.Name, HubVersion.Version)]
    public sealed class HubPlugin : BaseUnityPlugin
    {
        private void Awake()
        {
            Hub.Log = Logger;
            try { StartUp(); }
            catch (Exception e) { Logger.LogError("Start-up failed: " + e); }
        }

        private void StartUp()
        {
            string folder = Path.GetDirectoryName(Info.Location);
            AppDomain.CurrentDomain.AssemblyResolve += ResolveHub;
#if DEV_TOOLS
            Dev.HubDev.Start();
#endif
            PrismOutput.Init(Logger);

            GameInfo game = GameCatalog.Find(Paths.ProcessName);
            if (game == null) { Logger.LogWarning("Not an Emily game: " + Paths.ProcessName); return; }
            Hub.GameId = game.Id;
            Hub.GameName = game.Name;
            Logger.LogInfo(Hub.Name + " " + Hub.Version + " in " + game.Name);

            string oldMod = OldMods.Installed(Paths.BepInExRootPath, game.Id);
            if (oldMod != null)
            {
                Logger.LogWarning("Old mod still installed: " + oldMod);
                Hub.Queue("The old accessibility mod for " + game.Name + " is still installed, so " + Hub.Name
                    + " is staying quiet. Run the " + Hub.Name + " installer again to remove it.");
                return;
            }

            IHubModule module = LoadModule(Path.Combine(Path.Combine(folder, "Games"), "EmilyIsAwayHub." + game.Id + ".dll"));
            if (module == null)
            {
                Hub.Queue(Hub.Name + " couldn't start its " + game.Name + " part. The log in BepInEx has the details.");
                return;
            }
            Hub.Module = module;
            HubSettings.Load(module.Settings);

            // A hidden object of the hub's own runs everything, apart from BepInEx's manager object.
            var host = new GameObject("EmilyIsAwayHub");
            host.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(host);
            host.AddComponent<SettingsMenu>();
            host.AddComponent<HubKeys>();
            host.AddComponent<UpdateCheck>();
#if DEV_TOOLS
            host.AddComponent<Dev.HubDev>();
#endif
            Logger.LogInfo(Hub.Name + " " + Hub.Version + " loaded.");
            Hub.Queue(Hub.Name + " " + Hub.SpokenVersion + " loaded.");
            module.Initialize(host);
            Logger.LogInfo(game.Name + " module started.");
        }

        private IHubModule LoadModule(string path)
        {
            if (!File.Exists(path)) { Logger.LogError("Game module missing: " + path); return null; }
            try
            {
                Assembly assembly = Assembly.LoadFrom(path);
                Type[] types;
                try { types = assembly.GetTypes(); }
                catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => (object)t != null).ToArray(); }
                Type moduleType = types.FirstOrDefault(t => typeof(IHubModule).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface);
                if ((object)moduleType == null) { Logger.LogError("No IHubModule in " + path); return null; }
                return (IHubModule)Activator.CreateInstance(moduleType);
            }
            catch (Exception e)
            {
                Logger.LogError("Loading " + path + " failed: " + e);
                return null;
            }
        }

        // Game modules refer to EmilyIsAwayHub.dll by name; hand them the copy already loaded.
        private static Assembly ResolveHub(object sender, ResolveEventArgs args)
        {
            Assembly hub = typeof(Hub).Assembly;
            return new AssemblyName(args.Name).Name == hub.GetName().Name ? hub : null;
        }
    }
}
