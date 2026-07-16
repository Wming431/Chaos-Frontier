using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class JsonSerializer
{
    // 序列化List<Vector3Int>到JSON
    public static string Serialize(List<Vector3Int> vectorList)
    {
        TerrainData data = new TerrainData();
        foreach (var vec in vectorList)
        {
            data.terrainData.Add(new SerializableVector3Int(vec));
        }
        return JsonUtility.ToJson(data);
    }

    // 从JSON反序列化到List<Vector3Int>
    public static List<Vector3Int> Deserialize(string json)
    {
        List<Vector3Int> result = new List<Vector3Int>();
        TerrainData data = JsonUtility.FromJson<TerrainData>(json);
        foreach (var serializableVec in data.terrainData)
        {
            result.Add(serializableVec.ToVector3Int());
        }
        return result;
    }

    // 保存到文件
    public static void SaveToFile(List<Vector3Int> vectorList, string filePath)
    {
        string json = Serialize(vectorList);
        File.WriteAllText(filePath, json);
    }

    // 从文件加载
    public static List<Vector3Int> LoadFromFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            return Deserialize(json);
        }
        return new List<Vector3Int>();
    }
}