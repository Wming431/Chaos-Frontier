using Battle;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptsObject
{
    [CreateAssetMenu(menuName = "Event/CharacterEventSO")]
    public class CharacterEventSO : ScriptableObject
    {
        public UnityAction<Health> healthEventRaised;
        public UnityAction<PlayerMovement> momentEventRaised;
        public void RaiseEvent(PlayerMovement playerMovement)
        {
            momentEventRaised?.Invoke(playerMovement);
        }
        public void RaiseEvent(Health health)
        {
            healthEventRaised?.Invoke(health);
        }
    }
}
