using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using ScriptsObject;
using Basic;

namespace Battle
{
    public class BattleSystem : MonoBehaviour
    {
        [SerializeField]
        private Slider slider;
        [SerializeField]
        private Vector3EventSO initialPositionEvent;
        [SerializeField]
        private VoidEventSO interactionCancel;
        [SerializeField]
        private UnityEvent leaveSettlement;
        [SerializeField]
        private Transform enemies;
        [SerializeField]
        private BuildingSystem.ObjectPlacer objectPlacer;
        private GameObject player;
        [SerializeField]
        private EliteDataBaseSO eliteData;
        private bool interaction;
        private int squadID;


        private void OnEnable()
        {
            initialPositionEvent.OnEventRaised += SetinitialPosition;
            interactionCancel.OnEventRaised += InteractionCancel;
        }
        private void OnDisable()
        {
            initialPositionEvent.OnEventRaised -= SetinitialPosition;
            interactionCancel.OnEventRaised -= InteractionCancel;
            SaveData();
        }

        private void SetinitialPosition(Vector3 position)
        {
            SquadSystem squadSystem = SquadSystem.instance;
            squadID = squadSystem.currentSquad;
            player = Instantiate(eliteData.eliteData[squadSystem.squads[squadID].eliteID].Prefab, position, Quaternion.identity, transform);
            LoadData();
        }

        public void Interaction()
        {
            slider.gameObject.SetActive(true);
            interaction = true;
        }
        void Start()
        {
            slider.gameObject.SetActive(false);
            slider.value = 0;
            interaction = false;
        }
        public void InteractionCancel()
        {
            interaction = false;
        }

        void Update()
        {
            float a = slider.value;
            if (interaction)
            {
                slider.value += 0.02f * Time.deltaTime;
            }
            if (slider.value > 0.2f)
            {
                slider.value += 0.01f * Time.deltaTime;
                if (a < 0.2f)
                Activation();
            }
            if (a < 1 && slider.value == 1 && enemies.childCount == 0)
            {
                FindAnyObjectByType<Basic.SquadSystem>().settlementOccupy[objectPlacer.settlementID] = true;
                leaveSettlement.Invoke();
            }
        }

        private void LoadData()
        {
            SquadData data = (SquadData)DataManager.instance.Load(player.GetComponent<DataDefinition>().ID);
            if (data == null) return;
            player.GetComponent<Health>().health = data.health;
            player.GetComponent<Health>().armor = data.armor;
            player.GetComponent<PlayerMovement>().dimatter = data.dimatter;
        }

        private void SaveData()
        {
            SquadData data = new();
            data.health = player.GetComponent<Health>().health;
            data.armor = player.GetComponent<Health>().armor;
            data.dimatter = player.GetComponent<PlayerMovement>().dimatter;
            DataManager.instance.Save(player.GetComponent<DataDefinition>().ID, data);
        }

        private void Activation()
        {
            foreach(Transform child in enemies.transform)
            {
                child.gameObject.GetComponent<EnemyMovement>()?.SetTarget(player.transform);
            }
        }

        public void Defeat()
        {
            SquadSystem.instance.EliminateSquad(squadID);
            leaveSettlement.Invoke();
        }
    }

}
