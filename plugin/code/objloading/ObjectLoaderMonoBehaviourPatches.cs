using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace dev.gmeister.unsighted.modloader.code.objloading;

//[HarmonyPatch]
public class ObjectLoaderMonoBehaviourPatches
{

    public static IEnumerable<MethodBase> TargetMethods()
    {
        List<string> names = new() { "Awake", "Start", "OnEnable", "OnDisable", "OnDestroy" };
        IEnumerable<MethodBase> methods = AccessTools.GetDeclaredMethods(typeof(MonoBehaviour));//.Where(m => names.Contains(m.Name));
        Plugin.instance.GetLogger().LogDebug("Found methods:");
        foreach (MethodBase method in methods)
        {
            Plugin.instance.GetLogger().LogDebug(method.ToString());
        }
        return null;
    }

    [HarmonyPrefix, HarmonyPriority(Priority.High)]
    public static bool BeforeMonoBehaviourMethods()
    {
        if (Plugin.instance.objLoader.loading) return false;
        else return true;
    }

}
