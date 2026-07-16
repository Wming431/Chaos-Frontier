using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/ObjectDataBaseSO")]
    public class ObjectDataBaseSO : ScriptableObject
    {
        public List<ObjectData> objectData;
    }

    [Serializable]
    public class ObjectData
    {
        [field: SerializeField]
        public string Name_C { get; private set; }
        [field: SerializeField]
        public string Name_E { get; private set; }
        [field: SerializeField]
        public int ID { get; private set; }
        [field: SerializeField]
        public Vector2Int Size { get; private set; } = Vector2Int.one;
        [field: SerializeField]
        public GameObject Prefab { get; private set; }
        [field: SerializeField]
        public List<ConstructionCost> ConstructionCost { get; private set; }
        [field: SerializeField]
        public List<ObjectCost> ObjectCost { get; private set; }
        [field: SerializeField]
        public List<ObjectProduction> ObjectProduction { get; private set; } 
    }
    [Serializable]
    public struct ConstructionCost
    {
        public int type;
        public float cost;
    }

    [Serializable]
    public struct ObjectCost
    {
        public int type;
        public float cost;
    }

    [Serializable]
    public struct ObjectProduction
    {
        public int type;
        public float production;
    }
}
