using UnityEngine;
using UnityEngine.Events;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/StringEventSO")]
    public class StringEventSO : ScriptableObject
    {
        public UnityAction<string> OnEventRaised;
        public void RaiseEvent(string str)
        {
            OnEventRaised?.Invoke(str);
        }
    }
}
