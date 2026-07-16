using ScriptsObject;
using UnityEngine;
using Battle;

namespace UI
{
    public class BattleUIManager : MonoBehaviour
    {
        [SerializeField]
        private PlayerStatBar playerStatBar;
        [Header("ÊÂ¼þ¼àÌý")]
        [SerializeField]
        private CharacterEventSO healthEvent;
        [SerializeField]
        private CharacterEventSO armorEvent;
        [SerializeField]
        private CharacterEventSO dimatterEvent;
        [SerializeField]
        private CharacterEventSO staminaEvent;

        private void OnEnable()
        {
            healthEvent.healthEventRaised += OnHealthEvent;
            armorEvent.healthEventRaised += OnArmorEvent;
            dimatterEvent.momentEventRaised += OnDimatterEvent;
        }
        private void OnDisable()
        {
            healthEvent.healthEventRaised -= OnHealthEvent;
            armorEvent.healthEventRaised -= OnArmorEvent;
            dimatterEvent.momentEventRaised -= OnDimatterEvent;
        }

        private void OnHealthEvent(Health health)
        {
            var percentage = health.health / health.maxHealth;
            playerStatBar.ChangeHealth(percentage);
        }
        private void OnArmorEvent(Health health)
        {
            var percentage = health.armor / health.maxArmor;
            playerStatBar.ChangeArmor(percentage);
        }
        private void OnDimatterEvent(PlayerMovement playerMovement)
        {
            var percentage = playerMovement.dimatter / playerMovement.maxDimatter;
            playerStatBar.ChangeDimatter(percentage);
        }

        public void ChangeStamina(PlayerMovement playerMovement)
        {
            var percentage = playerMovement.stamina / playerMovement.maxStamina;
            playerStatBar.ChangeStamina(percentage);
        }
        public void ChangeSkill(PlayerMovement playerMovement)
        {
            var percentage = playerMovement.skillCD[1] / playerMovement.maxSkillCD[1];
            playerStatBar.ChangeSkill1(percentage);
            var percentage2 = playerMovement.skillCD[2] / playerMovement.maxSkillCD[2];
            playerStatBar.ChangeSkill2(percentage2);
        }

        public void ChangeFireElementEnergy(PlayerMovement playerMovement)
        {
            var percentage = playerMovement.fireElementEnergy / playerMovement.maxFireElementEnergy;
            playerStatBar.ChangeFireElementEnergy(percentage);
        }
    }

}
