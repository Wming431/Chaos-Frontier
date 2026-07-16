using Battle;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/BuildingEventSO")]
    public class BuildingEventSO : ScriptableObject
    {
        public UnityAction<BuildingMovement> OnEventRaised;
        public void RaiseLoadRequestEvent(BuildingMovement obj)
        {
            OnEventRaised?.Invoke(obj);
        }
    }
}
