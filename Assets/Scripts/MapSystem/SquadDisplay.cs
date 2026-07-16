using Basic;
using ScriptsObject;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace MapSystem
{
    public class SquadDisplay : MonoBehaviour
    {
        private SquadSystem squadSystem;
        private List<GameObject> profile = new();
        [SerializeField] private Transform connectionLine;
        [SerializeField] private EliteDataBaseSO eliteData;
        [SerializeField] private MapDataBaseSO mapData;
        [SerializeField] private VoidEventSO nextDay;

        private void Awake()
        {
            squadSystem = FindAnyObjectByType<SquadSystem>();
        }
        private void OnEnable()
        {
            nextDay.OnEventRaised += NextDay;
        }
        private void OnDisable()
        {
            nextDay.OnEventRaised -= NextDay;
        }
        private void Start()
        {
            NextDay();
        }

        private void NextDay()
        {
            foreach (Squad squad in squadSystem.squads)
            {
                if (squad == null) continue;
                UpdateProfile(squad.ID);
            }
        }
        private void UpdateProfile(int ID)
        {
            Squad currentSquad = squadSystem.squads.FirstOrDefault(x => x.eliteID == squadSystem.squads[ID].eliteID);
            Vector3 position = Vector3.Lerp(mapData.settlementData[currentSquad.starting].position,
                    mapData.settlementData[currentSquad.end].position,
                    currentSquad.progress / squadSystem.GetDistance(currentSquad));
            position.y += 4;
            if (profile.Count > ID && profile[ID] != null)
            {
                Destroy(profile[ID]);
            }
            GameObject instantiate = Instantiate(eliteData.eliteData[squadSystem.squads[ID].eliteID].Icon, position, Quaternion.identity, connectionLine);
            instantiate.GetComponentInChildren<SpriteRenderer>().sortingOrder = ID;
            if (!(profile.Count > ID))
            {
                profile.Add(instantiate);
            }
            else
            {
                profile[ID] = instantiate;
            }
        }
        public void UpdateProfileScale(float x)
        {
            foreach (GameObject profile in profile)
            {
                profile.transform.localScale = new Vector3(x, x, x);
            }
        }
    }
}