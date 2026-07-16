using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridData
{
    public Dictionary<Vector3Int, PlacementData> placedObject = new();
    public List<Vector3Int> terrainData = new();
    public void AddObjectAt(Vector3Int gridposition, Vector2Int objectSize, int ID, int placerObjectIndex)
    {
        List<Vector3Int> positionToOccupy = CalculatePosition(gridposition, objectSize);
        PlacementData data = new PlacementData(positionToOccupy, ID, placerObjectIndex);
        foreach (var pos in positionToOccupy)
        {
            if (placedObject.ContainsKey(pos))
            {
                throw new Exception($"该位置已占据{pos}");
            }
            placedObject[pos] = data;
        }
    }

    private List<Vector3Int> CalculatePosition(Vector3Int gridPosition, Vector2Int objectSize)
    {
        List<Vector3Int> returnVal = new();
        for (int x = 0; x < objectSize.x; x++)
        {
            for (int y = 0; y < objectSize.y; y++)
            {
                returnVal.Add(gridPosition + new Vector3Int(x, 0, y));
            }
        }
        return returnVal;
    }
    public bool CanPlaceObjectAt(Vector3Int gridPosetion, Vector2Int objectSize)
    {
        List<Vector3Int> positionToOccupy = CalculatePosition(gridPosetion, objectSize);
        foreach (var pos in positionToOccupy)
        {
            if (placedObject.ContainsKey(pos))
                return false;
            if (terrainData.Contains(pos))
                return false;
        }
        return true;
    }

    internal int GetRepresentationIndex(Vector3Int gridPosition)
    {
        if (placedObject.ContainsKey(gridPosition) == false)
            return -1;
        return placedObject[gridPosition].PlacedObjectIndex;
    }

    internal void RemoveObjectAt(Vector3Int gridPosition)
    {
        foreach (var pos in placedObject[gridPosition].occupiedPosition)
        {
            placedObject.Remove(pos);
        }
    }
}

[System.Serializable]
public class PlacementData
{
    public List<Vector3Int> occupiedPosition;
    public int ID { get; private set; }
    public int PlacedObjectIndex { get; private set; }
    public PlacementData(List<Vector3Int> occupiedPosition, int iD, int placedObjectIndex)
    {
        this.occupiedPosition = occupiedPosition;
        ID = iD;
        PlacedObjectIndex = placedObjectIndex;
    }
}