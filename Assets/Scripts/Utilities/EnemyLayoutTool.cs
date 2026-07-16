/*using Battle;
using ScriptsObject;
using UnityEditor;
using UnityEngine;

public class EnemyLayoutTool : EditorWindow
{
    [MenuItem("Tool/敌人布局工具")]
    static void ShowWindow() => GetWindow<EnemyLayoutTool>("敌人布局");

    private void OnGUI()
    {
        if (GUILayout.Button("扫描场景并储存到SO"))
        {
            ScanSceneAndSaveToSO();
        }
    }

    private void ScanSceneAndSaveToSO()
    {
        var enemies = FindAnyObjectByType<EnemySystem>();
        EnemiesDataBaseSO enemiesData = enemies.GetComponent<EnemySystem>().enemiesData;
        if (enemiesData.GetEnemiesData(enemies.gameObject.scene.name) == null)
        {
            EnemiesDataBaseSO.SettlementEnemiesData data = new()
            {
                sceneName = enemies.gameObject.scene.name
            };
            enemiesData.enemiesData.Add(data);
        }
        EnemiesDataBaseSO.SettlementEnemiesData settlementEnemiesData = enemiesData.GetEnemiesData(enemies.gameObject.scene.name);
        foreach (Transform child in enemies.transform)
        {
            int ID = child.GetComponent<EnemyMovement>().ID;
            Vector3 position = child.position;
            EnemiesDataBaseSO.SettlementEnemiesData.EnemyInfo enemyInfo = new()
            {
                enemyID = ID,
                position = position
            };
            settlementEnemiesData.enemies.Add(enemyInfo);
        }
        Debug.Log($"场景{enemies.gameObject.scene.name}敌人信息已保存");
    }
}*/
