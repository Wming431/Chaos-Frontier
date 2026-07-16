using ScriptsObject;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class EnemySystem : MonoBehaviour
    {
        [SerializeField]
        EnemyDataBaseSO enemyData;
        private List<EnemyInfo> enemies;
        [SerializeField]
        internal EnemiesDataBaseSO enemiesData;
        [SerializeField]
        private BuildingSystem.ObjectPlacer objectPlacer;
        private void OnEnable()
        {
            LoadData();
        }
        private void OnDisable()
        {
            SaveData();
        }

        private void Initialize()
        {
            EnemiesDataBaseSO.SettlementEnemiesData settlementEnemiesData = enemiesData.GetEnemiesData(gameObject.scene.name);
            if (settlementEnemiesData == null) return;
            enemies = new();
            foreach (EnemiesDataBaseSO.SettlementEnemiesData.EnemyInfo enemyInfo in settlementEnemiesData.enemies)
            {
                GameObject enemy = Instantiate(enemyData.enemyData[enemyInfo.enemyID].Prefab, enemyInfo.position, Quaternion.identity, transform);
                Health health = enemy.GetComponent<Health>();
                health.health = health.maxHealth;
                health.armor = health.maxArmor;
                EnemyInfo info = new()
                {
                    gameObject = enemy,
                    enemyID = enemyInfo.enemyID,
                    position = enemyInfo.position
                };
                enemies.Add(info);
            }
            SaveData();
        }

        private void LoadData()
        {
            EnemiesData data = (EnemiesData)DataManager.instance.Load(objectPlacer.GetSettlementName() + "Enemies");
            if (data == null)
            {
                Initialize();
                return;
            }
            enemies = new();
            for (int i = 0; i < data.EnemiesID.Count; i++)
            {
                GameObject enemy = Instantiate(enemyData.enemyData[data.EnemiesID[i]].Prefab, data.EnemiesPosition[i], Quaternion.identity, transform);
                Health health = enemy.GetComponent<Health>();
                health.health = health.maxHealth;
                health.armor = health.maxArmor;
                EnemyInfo enemyInfo = new()
                {
                    gameObject = enemy,
                    enemyID = data.EnemiesID[i],
                    position = data.EnemiesPosition[i]
                };
                enemies.Add(enemyInfo);
            }
        }

        private void SaveData()
        {
            if (enemies == null) return;
            EnemiesData data = new();
            foreach (EnemyInfo enemy in enemies)
            {
                if (enemy.gameObject == null) continue;
                data.EnemiesID.Add(enemy.enemyID);
                data.EnemiesPosition.Add(enemy.position);
            }
            DataManager.instance.Save(objectPlacer.GetSettlementName() + "Enemies", data);
        }
        public class EnemyInfo
        {
            public GameObject gameObject;
            public int enemyID;
            public Vector3 position;
        }
    }
}
