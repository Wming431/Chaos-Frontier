using System;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/SettlementFightEventSO")]
    public class SettlementFightEventSO : ScriptableObject
    {
        public UnityAction<GameSceneSO, Vector3> onEventRaised;
        public void RaiseLoadRequestEvent(GameSceneSO gameSceneSO,Vector3 vector3)
        {
            onEventRaised?.Invoke(gameSceneSO,vector3);
        }
    }
}
