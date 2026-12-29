using BepInEx;
using BepInEx.Logging;
using dev.gmeister.unsighted.modloader.code;
using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace dev.gmeister.unsighted.modapi.code.objloading;

[Harmony]
public class ObjectLoader
{

    public GameObject spiderOriginal = null;
    public GameObject spiderClone = null;
    public bool loading;
    public Harmony harmony;

    public ObjectLoader()
    {
        this.loading = false;
        this.harmony = new(Plugin.GUID);
    }

    public void Update()
    {
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.L))
        {
            Plugin.instance.StartCoroutine(LoadAssetBundle());
        }
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.O))
        {
            this.CreateSpiderClone(this.spiderOriginal);
        }
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.P))
        {
            this.CreateSpiderClone(this.spiderClone);
        }
    }

    public void CreateSpiderClone(GameObject obj)
    {
        PlayerInfo firstAlivePlayer = PseudoSingleton<PlayersManager>.instance.GetFirstAlivePlayer();
        if (firstAlivePlayer != null)
        {
            GameObject clone = Object.Instantiate(obj);
            clone.SetActive(true);
            clone.transform.position = firstAlivePlayer.transform.position;
        }
    }

    public IEnumerator LoadAssetBundle()
    {
        this.loading = true;
        ManualLogSource logger = Plugin.instance.GetLogger();

        logger.LogDebug($"Plugin path: {Paths.PluginPath}");
        string enemiesAssetBundlePath = Path.Combine(Paths.PluginPath, "Unsighted Randomeister/enemies-asset-bundle-test");
        logger.LogDebug($"Full path: {enemiesAssetBundlePath}");
        bool fileExists = File.Exists(enemiesAssetBundlePath);
        logger.LogDebug($"File exists: {fileExists}");

        if (fileExists)
        {
            AssetBundleCreateRequest createRequest = AssetBundle.LoadFromFileAsync(enemiesAssetBundlePath);
            while (!createRequest.isDone) yield return null;
            logger.LogDebug($"Bundle loaded");

            AssetBundleRequest loadRequest = createRequest.assetBundle.LoadAllAssetsAsync();
            while (!loadRequest.isDone) yield return null;
            logger.LogDebug("Assets loaded");

            this.spiderClone = (GameObject) loadRequest.allAssets.FirstOrDefault(o => o.name == "Spider");
        }

        this.loading = false;
        yield break;
    }

    public IEnumerator LoadScene()
    {
        this.loading = true;
        ManualLogSource logger = Plugin.instance.GetLogger();
        logger.LogDebug($"Started scene load...");
        Stopwatch stopwatch = new();
        stopwatch.Start();
        string scene = "DowntownCliff";
        AsyncOperation sceneLoadOperation = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
        sceneLoadOperation.allowSceneActivation = false;
        while (sceneLoadOperation.progress < 0.9f) yield return null;
        logger.LogDebug($"{scene} reached 85% loaded in {stopwatch.ElapsedMilliseconds} ms");
        stopwatch.Restart();

        sceneLoadOperation.allowSceneActivation = true;
        while (!sceneLoadOperation.isDone) yield return null;
        logger.LogDebug($"{scene} activated in {stopwatch.ElapsedMilliseconds} ms");
        stopwatch.Restart();

        /*GameObject[] spiders = { };
        for (int count = 1; spiders.Length == 0 ; count++)
        {
            SpiderEnemy[] spiderArray = Object.FindObjectsOfType<SpiderEnemy>();
            if (spiderArray.Length > 0)
            {

            }
        }*/
        
        GameObject spider = Resources.FindObjectsOfTypeAll<SpiderEnemy>().Where(s => s.gameObject.scene.name == scene).OrderBy(s => s.GetInstanceID()).First().gameObject;
        GameObject clone = Object.Instantiate(spider);
        clone.SetActive(false);
        Object.DontDestroyOnLoad(clone);
        this.spiderOriginal = spider;
        this.spiderClone = clone;
        logger.LogDebug($"Found and created spider clones in {stopwatch.ElapsedMilliseconds} ms");
        stopwatch.Restart();
        //foreach (GameObject obj in SceneManager.GetSceneByName(scene).GetRootGameObjects()) obj.SetActive(false);

        /*
        AsyncOperation sceneUnloadOperation = SceneManager.UnloadSceneAsync(scene);
        while (!sceneUnloadOperation.isDone) yield return null;
        logger.LogDebug($"{scene} unloaded in {stopwatch.ElapsedMilliseconds} ms");
        */

        this.loading = false;
    }

}
