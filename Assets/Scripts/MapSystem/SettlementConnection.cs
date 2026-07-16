using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettlementConnection : MonoBehaviour
{
    [SerializeField] private ScriptsObject.MapDataBaseSO mapDataBaseSO;
    [SerializeField] private GameObject connectionLine;
    [SerializeField] private Transform parent;
    void Start()
    {
        foreach(var database in mapDataBaseSO.connectionData)
        {
            Vector3 positionOne = mapDataBaseSO.settlementData[database.bothEnds.x].position;
            Vector3 positionTwo = mapDataBaseSO.settlementData[database.bothEnds.y].position;
            GameObject instantiate = Instantiate(connectionLine, (positionOne + positionTwo) / 2, Quaternion.identity, parent);
            float distance = Vector3.Distance(positionOne, positionTwo);
            instantiate.transform.localScale = new Vector3(distance - 20f, 5f, 5f);
            instantiate.transform.LookAt(positionTwo);
            instantiate.transform.rotation *= Quaternion.Euler(0f, 90f, 0f);
        }
    }
}
