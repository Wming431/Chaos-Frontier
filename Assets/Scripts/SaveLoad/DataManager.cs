using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[DefaultExecutionOrder(order: -100)]
public class DataManager : MonoBehaviour
{
    public static DataManager instance;
    public Dictionary<string, object> _data = new Dictionary<string, object>();
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
        {
            Destroy(this.gameObject);
            return;
        }
        LoadGame();
    }
    private void OnDestroy()
    {
        SaveGame();
    }
    private void LoadGame()
    {
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Saves");
        string filePath = Path.Combine(basePath, "Save " + SceneDataTransfer.Type);

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            _data = JsonUtility.FromJson<SerializableDictionary>(json).GetDictionary();
        }
    }
    private void SaveGame()
    {
        _data["saveTime"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Saves");
        string filePath = Path.Combine(basePath, "Save " + SceneDataTransfer.Type);
        string json = JsonUtility.ToJson(new SerializableDictionary(_data), true);
        File.WriteAllText(filePath, json);
    }

    public void Remove(string saveID)
    {
        _data.Remove(saveID);
    }

    public void Save(string saveID, object data)
    {
        _data[saveID] = data;
    }

    public object Load(string saveID)
    {
        if (_data.TryGetValue(saveID, out var data))
        {
            return data;
        }
        return null;
    }

    public List<TData> GetAllDataOfType<TData>()
    {
        List<TData> result = new();
        foreach (var pair in _data)
        {
            var data = pair.Value;
            if (data is TData typedData)
                result.Add(typedData);
        }
        return result;
    }
}