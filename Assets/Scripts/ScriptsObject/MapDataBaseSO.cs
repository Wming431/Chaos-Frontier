using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/MapDataBaseSO")]
    public class MapDataBaseSO : ScriptableObject
    {
        public List<SettlementData> settlementData;
        public List<ConnectionData> connectionData;
    }
    [Serializable]
    public class SettlementData
    {
        [field: SerializeField]
        public string Name { get; private set; }
        [field: SerializeField]
        public int ID { get; private set; }
        [field: SerializeField]
        public int Size { get; private set; }
        [field: SerializeField]
        public Vector3 position { get; private set; } = Vector3.one;
    }
    [Serializable]
    public class ConnectionData
    {
        [field: SerializeField]
        public Vector2Int bothEnds;
        [field: SerializeField]
        public float distance;
    }
}
