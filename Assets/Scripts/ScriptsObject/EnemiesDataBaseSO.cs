using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/EnemiesDataBaseSO")]
    public class EnemiesDataBaseSO : ScriptableObject
    {
        public List<SettlementEnemiesData> enemiesData;
        [Serializable]
        public class SettlementEnemiesData
        {
            public string sceneName;
            public List<EnemyInfo> enemies = new();
            [Serializable]
            public class EnemyInfo
            {
                public int enemyID;
                public Vector3 position; 
            }
        }
        public SettlementEnemiesData GetEnemiesData(string sceneName)
        {
            return enemiesData.Find(x => x.sceneName == sceneName);
        }
    }
}

