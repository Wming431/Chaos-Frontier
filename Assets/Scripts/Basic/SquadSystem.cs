using Battle;
using ScriptsObject;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Basic
{
    public class SquadSystem : MonoBehaviour
    {
        public static SquadSystem instance;
        internal List<Squad> squads = new();
        [SerializeField] private MapDataBaseSO mapData;
        [SerializeField] private Int2EventSO squadMove;
        [SerializeField] private VoidEventSO nextDay;
        [SerializeField] private SceneLoader sceneLoader;
        [SerializeField] internal List<bool> settlementOccupy;
        [SerializeField] private EliteDataBaseSO eliteData;
        private bool initialSquad;
        internal int currentSquad;
        private void Awake()
        {
            if (instance == null)
                instance = this;
            else
                Destroy(this.gameObject);
        }
        private void OnEnable()
        {
            InitializeSystem();
            squadMove.OnEventRaised += SquadMove;
            nextDay.OnEventRaised += NextDay;
        }
        private void OnDisable()
        {
            squadMove.OnEventRaised -= SquadMove;
            nextDay.OnEventRaised -= NextDay;
            Save();
        }
        private void Save()
        {
            GameData data = new();
            data.occupys = settlementOccupy;
            foreach(Squad squad in squads)
            {
                if (squad != null)
                {
                    data.squads.Add(squad.eliteID);
                }
                else
                {
                    data.squads.Add(-1);
                }
            }
            DataManager.instance.Save("Game", data);
        }

        private void InitializeSystem()
        {
            GameData data = (GameData)DataManager.instance.Load("Game");
            if (data == null)
            {
                data = new();
                data.occupys = settlementOccupy;
                data.squads.Add(1);
                InitializeSquad(1);
                DataManager.instance.Save("Game", data);
            }
            else
            {
                settlementOccupy = data.occupys;
                foreach(int eliteID in data.squads)
                {
                    if (eliteID != -1)
                    {
                        InitializeSquad(eliteID);
                    }
                    else
                    {
                        squads.Add(null);
                    }
                }
            }
        }
        public void InitializeSquad(int eliteID)
        {
            squads.Add(new Squad { ID = squads.Count, eliteID = eliteID, starting = 1, end = 1, previousStarting = 1, progress = 0, speed = 4 });
            GameObject player = eliteData.eliteData[eliteID].Prefab;
            SquadData data = (SquadData)DataManager.instance.Load(player.GetComponent<DataDefinition>().ID);
            if (data == null)
            {
                data = new();
                data.health = player.GetComponent<Health>().maxHealth;
                data.dimatter = player.GetComponent<PlayerMovement>().maxDimatter;
                data.armor = player.GetComponent<Health>().maxArmor;
                DataManager.instance.Save(player.GetComponent<DataDefinition>().ID, data);
            }  
        }

        public void EliminateSquad(int ID)
        {
            GameObject player = eliteData.eliteData[squads[ID].eliteID].Prefab;
            DataManager.instance.Remove(player.GetComponent<DataDefinition>().ID);
            squads[ID] = null;
        }

        private void NextDay()
        {
            foreach(var squad in squads)
            {
                if (squad == null) continue;
                if (squad.starting != squad.end)
                {
                    squad.progress += squad.speed;
                    if (squad.progress >= GetDistance(squad))
                    {
                        squad.previousStarting = squad.starting;
                        squad.starting = squad.end;
                        squad.progress = 0;
                    }
                }
            }
        }

        private void SquadMove(int a, int b)
        {
            Squad squad = squads[a];
            if (squad.starting == squad.end && squad.starting == b)
            {
                FightSettlement(a);
            }
            if (!MoveCheck(squad.starting, squad.end, b)) return;
            if (squad.starting == b)
            {
                squad.progress = GetDistance(squad) - squad.progress;
                squad.starting = squad.end;          
            }
            squad.end = b;
        }
        private bool MoveCheck(int a, int b, int c)
        {
            if (a == c || b == c) return true;
            if (a == b)
            foreach (ConnectionData connectionData in mapData.connectionData)
            {
                if ((connectionData.bothEnds.x == a && connectionData.bothEnds.y == c) || (connectionData.bothEnds.x == c && connectionData.bothEnds.y == a))
                    return true;
            }
            return false;
        }

        public float GetDistance(Squad squad)
        {
            if (squad.starting == squad.end) return 1;
            return mapData.connectionData.FirstOrDefault(x => x.bothEnds == new Vector2Int(squad.starting, squad.end) || x.bothEnds == new Vector2Int(squad.end, squad.starting)).distance;
        }
        public void FightSettlement(int a)
        {
            if (squads[a].starting == squads[a].end)
            {
                List<GameObject> settlements = new();
                foreach (Transform transform in GameObject.FindGameObjectWithTag("Settlements").transform)
                {
                    settlements.Add(transform.gameObject);
                }
                Vector3 direction = Vector3.zero;
                if (squads[a].starting != squads[a].previousStarting)
                {
                    direction = SquareNormalize(settlements[squads[a].previousStarting].transform.position - settlements[squads[a].starting].transform.position);
                }
                currentSquad = a;
                settlements[squads[a].starting].GetComponent<MapSystem.SettlementMovement>().FightCurrentSettlement(direction);
            } 
        }
        private Vector3 SquareNormalize(Vector3 vec)
        {
            return new Vector3(
                Mathf.Sign(vec.x),
                0,
                Mathf.Sign(vec.z)
            );
        }
    }
    

    [System.Serializable]
    public class Squad
    {
        public int ID;
        public int eliteID;
        public int starting;
        public int end;
        public int previousStarting;
        public float progress;
        public float speed;
    }
}

