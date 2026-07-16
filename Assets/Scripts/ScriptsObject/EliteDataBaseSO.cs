using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/EliteDataBaseSO")]
    public class EliteDataBaseSO : ScriptableObject
    {
        public List<EliteData> eliteData;
    }

    [Serializable]
    public class EliteData
    {
        [field: SerializeField]
        public string Name { get; private set; }
        [field: SerializeField]
        public int ID { get; private set; }
        [field: SerializeField]
        public GameObject Prefab { get; private set; }
        [field: SerializeField]
        public GameObject Icon { get; private set; }
        [field: SerializeField]
        public float MaxHealth { get; private set; }
        [field: SerializeField]
        public float MaxArmor { get; private set; }
        [field: SerializeField]
        public float MaxDimatter { get; private set; }
        [field: SerializeField]
        public float MaxStamina { get; private set; }

    }
}
