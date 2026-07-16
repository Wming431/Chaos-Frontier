using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BuildingSystem
{
    public class RemovingState : IBuildingState
    {
        private int gameObjectIndex = -1;
        Grid grid;
        PreviewSystem previewSystem;
        GridData buildingData;
        ObjectPlacer objectPlacer;
        SoundFeeback soundFeeback;

        public RemovingState(Grid grid,
                             PreviewSystem previewSystem,
                             GridData buildingData,
                             ObjectPlacer objectPlacer,
                             SoundFeeback soundFeeback)
        {
            this.grid = grid;
            this.previewSystem = previewSystem;
            this.buildingData = buildingData;
            this.objectPlacer = objectPlacer;
            this.soundFeeback = soundFeeback;

            previewSystem.StartShowingRemovePreview();
        }

        public void EndState()
        {
            previewSystem.StopShowingPreview();
        }

        public void OnAction(Vector3Int gridPosition)
        {
            if (buildingData.CanPlaceObjectAt(gridPosition, Vector2Int.one))
            {
                soundFeeback.PlaySound(SoundType.WrongPlacement);
            }
            else
            {
                soundFeeback.PlaySound(SoundType.Remove);
                gameObjectIndex = buildingData.GetRepresentationIndex(gridPosition);
                if (gameObjectIndex == -1)
                    return;
                buildingData.RemoveObjectAt(gridPosition);
                objectPlacer.RemoveObjectAt(gameObjectIndex);
            }
            Vector3 cellPosition = grid.CellToWorld(gridPosition);
            previewSystem.UpdatePosition(cellPosition, false);
        }

        public void UpdateState(Vector3Int gridPosition)
        {
            previewSystem.UpdatePosition(grid.CellToWorld(gridPosition),
                !buildingData.CanPlaceObjectAt(gridPosition, Vector2Int.one));
        }
    }
}