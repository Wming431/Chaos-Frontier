using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SerializableDictionary
{
    public List<string> keys = new();
    public List<string> values = new();
    public List<string> typeName = new();

    public SerializableDictionary(Dictionary<string, object> data)
    {
        foreach(var pair in data)
        {
            keys.Add(pair.Key);
            typeName.Add(pair.Value.GetType().AssemblyQualifiedName);
            if (pair.Value.GetType() == typeof(string))
            {
                values.Add((string)pair.Value);
            }
            else
            {
                values.Add(JsonUtility.ToJson(pair.Value));
            }
        }
    }

    public Dictionary<string, object> GetDictionary()
    {
        var dict = new Dictionary<string, object>();
        for (int i = 0; i < keys.Count; i++)
        {
            System.Type type = System.Type.GetType(typeName[i]);
            if (type == typeof(string))
            {
                dict[keys[i]] = values[i];
            }
            else
            {
                dict[keys[i]] = JsonUtility.FromJson(values[i], type);
            }

        }
        return dict;
    }
}
