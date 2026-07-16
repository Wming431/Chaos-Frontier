using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class EnemyStatBar : MonoBehaviour
    {
        [SerializeField] Renderer healthF;
        [SerializeField] Renderer healthM;
        [SerializeField] Renderer armorF;
        private Health health;
        [SerializeField] Color fullColor;
        [SerializeField] Color emptyColor;
        [SerializeField] Color healthBarM;
        [SerializeField] Color ArmorBarF;
        float a;

        void Start()
        {
            health = GetComponentInParent<Health>();
            a = health.health / health.maxHealth;
            healthM.material.SetColor("_Color", healthBarM);
            armorF.material.SetColor("_Color", ArmorBarF);
        }

        void Update()
        {
            healthF.material.SetFloat("_Progress", health.health / health.maxHealth);
            a = Mathf.MoveTowards(a, health.health / health.maxHealth, 0.5f * Time.deltaTime);
            healthM.material.SetFloat("_Progress", a);
            armorF.material.SetFloat("_Progress", health.armor / health.maxArmor);
            Color currentColor = Color.Lerp(emptyColor, fullColor, health.health / health.maxHealth);
            healthF.material.SetColor("_Color", currentColor);
        }
    }
}