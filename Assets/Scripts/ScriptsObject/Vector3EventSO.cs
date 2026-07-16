using UnityEngine;
using UnityEngine.Events;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/Vector3EventSO")]
    public class Vector3EventSO : ScriptableObject
    {
        public UnityAction<Vector3> OnEventRaised;
        public void RaiseLoadRequestEvent(Vector3 vector3)
        {
            OnEventRaised?.Invoke(vector3);
        }
    }
}
