using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class PlayerStatBar : MonoBehaviour
    {
        [SerializeField]
        private Image healthImage;
        [SerializeField]
        private Image healthDelayImage;
        [SerializeField]
        private Image armorImage;
        [SerializeField]
        private Image armorDelayImage;
        [SerializeField]
        private Image dimatterImage;
        [SerializeField]
        private Image staminaImage;
        [SerializeField]
        private Image FireElementImage;
        [SerializeField]
        private Image Skill1Image;
        [SerializeField]
        private Image Skill2Image;


        float healthWaitTime;
        float armorWaitTime;
        /// <summary>
        /// 血条甲条缓动效果
        /// </summary>
        private void Update()
        {
            if (healthWaitTime > 0) healthWaitTime -= Time.deltaTime;
            if (healthDelayImage.fillAmount > healthImage.fillAmount)
            {
                if (healthWaitTime < 0)
                {
                    healthDelayImage.fillAmount -= Time.deltaTime * 0.5f;
                }
            }
            if (healthDelayImage.fillAmount < healthImage.fillAmount)
            {
                healthDelayImage.fillAmount = healthImage.fillAmount;
            }
            if (armorWaitTime > 0) armorWaitTime -= Time.deltaTime;
            if (armorDelayImage.fillAmount > armorImage.fillAmount)
            {
                if (armorWaitTime < 0)
                {
                    armorDelayImage.fillAmount -= Time.deltaTime * 0.5f;
                }
            }
            if (armorDelayImage.fillAmount < armorImage.fillAmount)
            {
                armorDelayImage.fillAmount = armorImage.fillAmount;
            }
        }
        public void ChangeHealth(float percentage)
        {
            healthImage.fillAmount = percentage;
            healthWaitTime = 0.5f;
        }
        public void ChangeArmor(float percentage)
        {
            armorImage.fillAmount = percentage;
            armorWaitTime = 0.5f;
        }
        public void ChangeDimatter(float percentage)
        {
            dimatterImage.fillAmount = percentage;
        }
        public void ChangeStamina(float percentage)
        {
            staminaImage.fillAmount = percentage;
        }
        public void ChangeFireElementEnergy(float percentage)
        {
            FireElementImage.fillAmount = percentage;
        }
        public void ChangeSkill1(float percentage)
        {
            Skill1Image.fillAmount = percentage;
        }
        public void ChangeSkill2(float percentage)
        {
            Skill2Image.fillAmount = percentage;
        }
    }

}
