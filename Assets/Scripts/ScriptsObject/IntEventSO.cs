using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/IntEventSO")]
    public class IntEventSO : ScriptableObject
    {
        public UnityAction<int> OnEventRaised;
        public void RaiseLoadRequestEvent(int i)
        {
            OnEventRaised?.Invoke(i);
        }
    }
}
