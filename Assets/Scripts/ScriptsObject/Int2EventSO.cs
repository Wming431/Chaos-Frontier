using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/Int2EventSO")]
    public class Int2EventSO : ScriptableObject
    {
        public UnityAction<int, int> OnEventRaised;
        public void RaiseLoadRequestEvent(int i, int j)
        {
            OnEventRaised?.Invoke(i, j);
        }
    }
}

