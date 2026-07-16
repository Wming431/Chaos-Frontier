using UnityEngine;

public interface IBuildingState
{
    void OnAction(Vector3Int gridPosition);
    void EndState();
    void UpdateState(Vector3Int gridPosition);
}