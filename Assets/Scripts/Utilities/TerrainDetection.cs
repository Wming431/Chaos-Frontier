using System.Collections.Generic;
using UnityEngine;

public class TerrainDetection : MonoBehaviour
{
    [Header("ºÏ≤‚…Ë÷√")]
    [SerializeField]
    private float cellSize = 8f;
    [SerializeField]
    private LayerMask detectionLayer;

    public List<Vector3Int> DetectOccupancy(float bound)
    {
        Vector3 boundsSize = new(2 * bound, 0, 2 * bound);
        Vector3Int gridSize = CalculateGridSize(boundsSize);
        List<Vector3Int> occupiedCells = new();
        Vector3 gridOrigin = transform.position - boundsSize * 0.5f;

        for (int x = 0; x < gridSize.x; x++)
        {
            for (int z = 0; z < gridSize.z; z++)
            {
                Vector3 worldPos = GetWorldPosition(gridOrigin, x, z);
                bool isOccupied = CheckCellOccupancy(worldPos);
                if (isOccupied)
                {
                    Vector3Int gridPos = WorldToGridPosition(worldPos);
                    occupiedCells.Add(gridPos);
                }
            }
        }

        return occupiedCells;
    }

    Vector3Int CalculateGridSize(Vector3 boundsSize)
    {
        return new Vector3Int(
            Mathf.RoundToInt(boundsSize.x / cellSize),
            1,
            Mathf.RoundToInt(boundsSize.z / cellSize)
        );
    }

    bool CheckCellOccupancy(Vector3 worldPosition)
    {
        Vector3 checkCenter = worldPosition + Vector3.up * 50f;
        Vector3 halfExtents = new Vector3(cellSize * 0.45f, 100f, cellSize * 0.45f);

        return Physics.CheckBox(checkCenter, halfExtents, Quaternion.identity, detectionLayer);
    }

    Vector3 GetWorldPosition(Vector3 origin, int x, int z)
    {
        return new Vector3(
            origin.x + x * cellSize + cellSize * 0.5f,
            origin.y,
            origin.z + z * cellSize + cellSize * 0.5f
        );
    }
    Vector3Int WorldToGridPosition(Vector3 worldPosition)
    {
        Vector3 localPos = worldPosition - transform.position;
        int gridX = Mathf.RoundToInt(localPos.x / cellSize);
        int gridZ = Mathf.RoundToInt(localPos.z / cellSize);

        return new Vector3Int(gridX, 0, gridZ);
    }
}