using ScriptsObject;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class InitialSystem : MonoBehaviour
{
    [SerializeField]
    private AssetReference persistentScene;
    [SerializeField]
    private IntEventSO saveLoadEvent;
    [SerializeField]
    private TMP_Text timeInfoText;
    [SerializeField]
    private TMP_Text saveInfoText;
    [SerializeField]
    private TMP_Text InfoText;
    private int currentType = 0;
    private bool lockI = false;

    private void OnEnable()
    {
        saveLoadEvent.OnEventRaised += SavesLoad;
    }
    private void OnDisable()
    {
        saveLoadEvent.OnEventRaised -= SavesLoad;
    }

    private void SavesLoad(int type)
    {
        if (lockI) return;
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Saves");
        if (currentType != type)
        {
            currentType = type;
            string filePath = Path.Combine(basePath, "Save " + type);
            saveInfoText.text = "存档 " + type;
            InfoText.text = "进度：暂无";
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                var data = JsonUtility.FromJson<SerializableDictionary>(json).GetDictionary();
                string time = data["saveTime"] as string;
                timeInfoText.text =  "上次存档时间" + time;
            }
            else
            {
                timeInfoText.text = "再次点击创建新存档开始游戏";
            }
            return;
        }
        lockI = true;
        LoadScene(type);
    }
    public void LoadScene(int type)
    {
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Saves");
        if (!Directory.Exists(basePath))
        {
            Directory.CreateDirectory(basePath);
        }
        string filePath2 = Path.Combine(basePath, "Setting");
        string json2 = "" + type;
        File.WriteAllText(filePath2, json2);
        SceneDataTransfer.Type = type;
        Addressables.LoadSceneAsync(persistentScene);
    }
}

public static class SceneDataTransfer
{
    public static int Type { get; set; }
}
