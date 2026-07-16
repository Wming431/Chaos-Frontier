using ScriptsObject;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BuildingSystem
{
    public class ObjectPlacer : MonoBehaviour
    {
        [SerializeField]
        private List<GameObject> placedGameObject = new();
        private List<int> placedObjectID = new();
        [SerializeField]
        private Grid grid;
        internal GridData gridData;
        [SerializeField]
        private MapDataBaseSO mapData;
        [SerializeField]
        internal int settlementID;
        [SerializeField]
        private ObjectDataBaseSO database;
        [SerializeField]
        private VoidEventSO nextDay;
        [SerializeField]
        private SoundFeeback soundFeeback;
        private void Awake()
        {
            gridData = new();
            gridData.terrainData = GetComponent<TerrainDetection>().DetectOccupancy(GetSettlemmentSize());
        }

        private void OnEnable()
        {
            LoadData();
            nextDay.OnEventRaised += SaveData;
        }
        private void OnDisable()
        {
            nextDay.OnEventRaised -= SaveData;
            SaveData();
        }


        void Update()
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                List<Vector3Int> terrainData = new List<Vector3Int>(gridData.placedObject.Keys);
                JsonFileHandler.SaveVector3IntList(terrainData, GetSettlementName());
            }
        }
        public int PlaceObject(GameObject prefab, Vector3 position, int iD)
        {
            GameObject gameObject = Instantiate(prefab,
                position,
                Quaternion.identity,
                transform);
            placedGameObject.Add(gameObject);
            placedObjectID.Add(iD);
            gameObject.transform.SetParent(transform, true);
            return placedGameObject.Count - 1;
        }

        internal void RemoveObjectAt(int gameObjectIndex)
        {
            if (placedGameObject.Count <= gameObjectIndex || placedGameObject[gameObjectIndex] == null)
                return;
            Destroy(placedGameObject[gameObjectIndex]);
            placedObjectID[gameObjectIndex] = -1;
            placedGameObject[gameObjectIndex] = null;
        }

        public void Remove(Vector3 position)
        {
            soundFeeback.PlaySound(SoundType.Remove);
            Vector3Int gridPosition = grid.WorldToCell(position);
            int gameObjectIndex = gridData.GetRepresentationIndex(gridPosition);
            if (gameObjectIndex == -1)
                return;
            gridData.RemoveObjectAt(gridPosition);
            RemoveObjectAt(gameObjectIndex);
        }

        public void SaveData()
        {
            ObjectPlacerData data = new();
            foreach (GameObject gameObject in placedGameObject)
            {
                if (gameObject == null)
                {
                    data.positionSaved.Add(new Vector3(float.NaN, float.NaN, float.NaN));
                }
                else
                {
                    data.positionSaved.Add(gameObject.transform.position);
                }
            }
            data.iDSaved = placedObjectID;
            data.vector3Saved = new List<Vector3Int>(gridData.placedObject.Keys);
            data.placementSaved = new List<PlacementData>(gridData.placedObject.Values);
            DataManager.instance.Save(GetSettlementName() + "Object", data);
        }

        public void LoadData()
        {
            ObjectPlacerData data = (ObjectPlacerData)DataManager.instance.Load(GetSettlementName() + "Object");
            if (data == null) return;
            for (int i = 0; i < data.iDSaved.Count; i++)
            {
                if (data.iDSaved[i] != -1)
                {
                    PlaceObject(database.objectData[data.iDSaved[i]].Prefab, data.positionSaved[i], data.iDSaved[i]);
                }
                else
                {
                    placedGameObject.Add(null);
                }
            }
            gridData.placedObject.Clear();
            for (int i = 0; i < data.vector3Saved.Count; i++)
            {
                gridData.placedObject.Add(data.vector3Saved[i], data.placementSaved[i]);
            }
            //gridData.terrainData = JsonFileHandler.LoadVector3IntList(GetSettlementName());
        }

        public string GetSettlementName()
        {
            return mapData.settlementData[settlementID].Name;
        }
        public float GetSettlemmentSize()
        {
            return 100 * (mapData.settlementData[settlementID].Size + 1);
        }
    }
}