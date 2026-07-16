using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class SerializableVector3Int
{
    public int x, y, z;

    public SerializableVector3Int(Vector3Int v)
    {
        x = v.x;
        y = v.y;
        z = v.z;
    }

    public Vector3Int ToVector3Int()
    {
        return new Vector3Int(x, y, z);
    }
}

[System.Serializable]
public class TerrainData
{
    public List<SerializableVector3Int> terrainData = new List<SerializableVector3Int>();
}

public static class JsonFileHandler
{
    // 保存List<Vector3Int>到文件
    public static void SaveVector3IntList(List<Vector3Int> list, string fileName = "vectorData.json")
    {
        string filePath = Path.Combine(Application.persistentDataPath, fileName);

        List<SerializableVector3Int> serializableList = new List<SerializableVector3Int>();
        foreach (var vec in list)
        {
            serializableList.Add(new SerializableVector3Int(vec));
        }

        string json = JsonUtility.ToJson(new Wrapper<SerializableVector3Int> { items = serializableList }, true);

        File.WriteAllText(filePath, json);

        Debug.Log($"数据已保存到: {filePath}");
    }

    // 从文件加载List<Vector3Int>
    public static List<Vector3Int> LoadVector3IntList(string fileName = "vectorData.json")
    {
        string filePath = Path.Combine(Application.persistentDataPath, fileName);

        if (!File.Exists(filePath))
        {
            Debug.LogWarning($"未读取到地形数据: {filePath}");
            return new List<Vector3Int>();
        }

        try
        {
            string json = File.ReadAllText(filePath);

            Wrapper<SerializableVector3Int> wrapper = JsonUtility.FromJson<Wrapper<SerializableVector3Int>>(json);

            List<Vector3Int> result = new List<Vector3Int>();
            foreach (var item in wrapper.items)
            {
                result.Add(item.ToVector3Int());
            }

            return result;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"加载文件时出错: {e.Message}");
            return new List<Vector3Int>();
        }
    }

    // 检查文件是否存在
    public static bool FileExists(string fileName = "vectorData.json")
    {
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        return File.Exists(filePath);
    }

    // 删除文件
    public static void DeleteFile(string fileName = "vectorData.json")
    {
        string filePath = Path.Combine(Application.persistentDataPath, fileName);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            Debug.Log($"已删除文件: {filePath}");
        }
    }
}

// 包装器类用于序列化列表
[System.Serializable]
public class Wrapper<T>
{
    public List<T> items;
}