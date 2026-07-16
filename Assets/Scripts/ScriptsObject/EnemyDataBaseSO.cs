using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/EnemyDataBaseSO")]
    public class EnemyDataBaseSO : ScriptableObject
    {
        public List<EnemyData> enemyData = new();
    }

    [Serializable]
    public class EnemyData
    {
        [field: SerializeField]
        public string Name { get; private set; }
        [field: SerializeField]
        public int ID { get; private set; }
        [field: SerializeField]
        public GameObject Prefab { get; private set; }

    }
}
