using UnityEngine;
using UnityEngine.Events;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/SceneLoadEventSO")]
    public class SceneLoadEventSO : ScriptableObject
    {
        public UnityAction<GameSceneSO> OnEventRaised;
        public void RaiseLoadRequestEvent(GameSceneSO locationToload)
        {
            OnEventRaised?.Invoke(locationToload);
        }
    }
}
