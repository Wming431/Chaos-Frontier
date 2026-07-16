using Basic;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BuildingSystem
{
    public class PlacementState : IBuildingState
    {
        private int selectedObjectIndex = -1;
        int ID;
        Grid grid;
        PreviewSystem previewSystem;
        ScriptsObject.ObjectDataBaseSO database;
        GridData buildingData;
        ObjectPlacer objectPlacer;
        SoundFeeback soundFeeback;

        public PlacementState(int iD,
                              Grid grid,
                              PreviewSystem previewSystem,
                              ScriptsObject.ObjectDataBaseSO database,
                              GridData buildingData,
                              ObjectPlacer objectPlacer,
                              SoundFeeback soundFeeback)
        {
            ID = iD;
            this.grid = grid;
            this.previewSystem = previewSystem;
            this.database = database;
            this.buildingData = buildingData;
            this.objectPlacer = objectPlacer;
            this.soundFeeback = soundFeeback;

            selectedObjectIndex = database.objectData.FindIndex(data => data.ID == ID);
            if (selectedObjectIndex > -1)
            {
                previewSystem.StartShowingPlacementPreview(
                    database.objectData[selectedObjectIndex].Prefab,
                    database.objectData[selectedObjectIndex].Size);
            }
            else
                throw new System.Exception($"Î´ÕÒµ½½¨ÖþË÷Òý:{iD}");
        }

        public void EndState()
        {
            previewSystem.StopShowingPreview();
        }

        public void OnAction(Vector3Int gridPosition)
        {
            bool placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex);
            if (!placementValidity || database.objectData.Count <= ID)
            {
                soundFeeback.PlaySound(SoundType.WrongPlacement);
                return;
            }

            soundFeeback.PlaySound(SoundType.Place);

            ProductionSystem productionSystem = ProductionSystem.instance;
            productionSystem.SetResourceValue(ResourceCost());
            productionSystem.CurrentUIUpdate();

            int index = objectPlacer.PlaceObject(database.objectData[selectedObjectIndex].Prefab, grid.CellToWorld(gridPosition), database.objectData[selectedObjectIndex].ID);

            buildingData.AddObjectAt(gridPosition,
                database.objectData[selectedObjectIndex].Size,
                database.objectData[selectedObjectIndex].ID,
                index);
            previewSystem.UpdatePosition(grid.CellToWorld(gridPosition), false);
        }
        private bool CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex)
        {
            bool a = true;
            foreach (ScriptsObject.ConstructionCost constructionCost in database.objectData[selectedObjectIndex].ConstructionCost)
            {
                if (!(ProductionSystem.instance.GetResourceValue()[constructionCost.type] >= constructionCost.cost))
                {
                    a = false;
                }
            }
            if (!buildingData.CanPlaceObjectAt(gridPosition, database.objectData[selectedObjectIndex].Size))
            {
                a = false;
            }
            return a;
        }

        private List<float> ResourceCost()
        {
            List<float> cost = new List<float>(new float[7]);
            foreach (ScriptsObject.ConstructionCost constructionCost in database.objectData[selectedObjectIndex].ConstructionCost)
            {
                cost[constructionCost.type] = -constructionCost.cost;
            }
            return cost;
        }

        public void UpdateState(Vector3Int gridPosition)
        {
            bool placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex);
            previewSystem.UpdatePosition(grid.CellToWorld(gridPosition), placementValidity);
        }
    }
}