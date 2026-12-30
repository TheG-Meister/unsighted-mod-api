using BepInEx;
using BepInEx.Logging;
using dev.gmeister.unsighted.modapi.code.objloading;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Console = dev.gmeister.unsighted.modloader.code.console.Console;

namespace dev.gmeister.unsighted.modloader.code;

[BepInPlugin(GUID, NAME, VERSION)]
public class Plugin : BaseUnityPlugin
{

    public const string GUID = "dev.gmeister.unsighted.modloader";
    public const string NAME = "Unsighted Mod API";
    public const string VERSION = "0.0.1";

    public static Plugin instance;

    public Console console;
    public ObjectLoader objLoader;

    public Plugin()
    {
        if (Plugin.instance != null) throw new ApplicationException("Cannot create another instance of Plugin as one already exists");
        Plugin.instance = this;

        this.console = new(Config);
        this.objLoader = new();

        new Harmony(GUID).PatchAll();
    }

    public void Update()
    {
        this.objLoader.Update();
    }

    public void OnGUI()
    {
        this.console.OnGUI();
    }

    public ManualLogSource GetLogger()
    {
        return this.Logger;
    }

}
