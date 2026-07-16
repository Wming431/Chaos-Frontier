using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BuildingSystem
{
    public class PlacementSystem : MonoBehaviour
    {
        [SerializeField]
        private BuildingInputManager inputManager;
        [SerializeField]
        private Grid grid;
        [SerializeField]
        private ScriptsObject.ObjectDataBaseSO database;
        [SerializeField]
        private GameObject gridVisualization;
        private GridData gridData;
        [SerializeField]
        private PreviewSystem preview;
        private Vector3Int lastDetectedPosition = Vector3Int.zero;
        [SerializeField]
        private ObjectPlacer objectPlacer;//放在对应地图场景的建筑放置器
        internal IBuildingState buildingState;
        [SerializeField]
        private SoundFeeback soundFeeback;
        [SerializeField]
        private ScriptsObject.IntEventSO placement;
        [SerializeField]
        private ScriptsObject.VoidEventSO removing;

        void Start()
        {
            gridData = objectPlacer.gridData;
            StopPlacement();
        }

        public void StartPlacement(int ID)
        {
            StopPlacement();
            gridVisualization.SetActive(true);
            buildingState = new PlacementState(ID,
                                               grid,
                                               preview,
                                               database,
                                               gridData,
                                               objectPlacer,
                                               soundFeeback);
            soundFeeback.PlaySound(SoundType.Click);
            inputManager.OnClicked += PlaceStructure;
            inputManager.OnExit += StopPlacement;
        }

        public void StartRemoving()
        {
            StopPlacement();
            gridVisualization.SetActive(true);
            buildingState = new RemovingState(grid,
                                              preview,
                                              gridData,
                                              objectPlacer,
                                              soundFeeback);
            soundFeeback.PlaySound(SoundType.Click);
            inputManager.OnClicked += PlaceStructure;
            inputManager.OnExit += StopPlacement;

        }

        private void PlaceStructure()
        {
            if (inputManager.IsPointerOverGameObject())
            {
                return;
            }
            Vector3 mousePosition = inputManager.GetSelectMapPosition();
            Vector3Int gridPosition = grid.WorldToCell(mousePosition);

            buildingState.OnAction(gridPosition);
        }

        private void StopPlacement()
        {
            if (buildingState == null) return;
            gridVisualization.SetActive(false);
            buildingState.EndState();
            soundFeeback.PlaySound(SoundType.Cancel);
            inputManager.OnClicked -= PlaceStructure;
            inputManager.OnExit -= StopPlacement;
            lastDetectedPosition = Vector3Int.zero;
            buildingState = null;
        }

        void Update()
        {
            if (buildingState == null) return;
            Vector3 mousePosition = inputManager.GetSelectMapPosition();
            Vector3Int gridPosition = grid.WorldToCell(mousePosition);
            if (lastDetectedPosition != gridPosition)
            {
                buildingState.UpdateState(gridPosition);
                lastDetectedPosition = gridPosition;
            }
        }

        private void OnEnable()
        {
            placement.OnEventRaised += StartPlacement;
            removing.OnEventRaised += StartRemoving;
        }

        private void OnDisable()
        {
            placement.OnEventRaised -= StartPlacement;
            removing.OnEventRaised -= StartRemoving;
        }
    }
}