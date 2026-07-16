using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Battle
{
    public class Health : MonoBehaviour
    {
        [Header("参数变量")]
        [SerializeField] internal float health;
        [SerializeField] internal float maxHealth;
        [SerializeField] internal float armor;
        [SerializeField] internal float maxArmor;
        [SerializeField] GameObject blood;
        [SerializeField] internal float height;
        [SerializeField] private bool skeletal;

        internal float struckTime;
        internal Vector3 damagePosition;
        Animator anim;
        Skeleton skeleton;
        bool death;
        float retardTime;
        [SerializeField] UnityEvent<Health> changeHealth;
        void Start()
        {
            if (skeletal)
            {
                anim = GetComponentInChildren<Animator>();
                skeleton = GetComponentInChildren<SkeletonRenderer>().Skeleton;
            }
            death = false;
            damagePosition = Vector3.zero;
            changeHealth?.Invoke(this);
        }
        void Update()
        {
            if (retardTime > 0)
            {
                retardTime -= Time.deltaTime;
            }
            else if (skeletal)
            {
                anim.speed = 1f;
                skeleton.G = 1;
                skeleton.B = 1;
            }
        }
        /// <summary>
        /// 直伤，未超出护甲的伤害按1/4计算
        /// </summary>
        /// <param name="damage"></param>
        /// <param name="exposeArmor"></param>
        /// <param name="causeGameObject"></param>
        /// <param name="damagePosition"></param>
        public void TakeDamage(float damage, float exposeArmor, GameObject causeGameObject, Vector3 damagePosition)
        {
            if (death) return;
            Pause();
            Red();
            armor = Mathf.Max(armor - exposeArmor, 0);
            if (causeGameObject != null) causeGameObject.GetComponent<Health>().Pause();
            if (damage > armor)
            {
                this.damagePosition = damagePosition;
                health = Mathf.Max(health - damage + armor * 3 / 4, 0);
                if (health == 0)
                {
                    gameObject.GetComponent<IMovement>()?.Hurt(1);
                    death = true;
                }
                else
                {
                    struckTime = ((damage - armor) / damage) / 2 + 0.3f;
                    gameObject.GetComponent<IMovement>()?.Hurt(0);
                }
                Quaternion r = Quaternion.Euler(60, 0, -90);
                if (blood != null)
                {
                    GameObject instantiate = Instantiate(blood, gameObject.transform.GetChild(0).position, r);
                    instantiate.transform.position += Quaternion.Euler(60, 0, 0) * Vector3.up * height;
                    int a;
                    if (transform.position.x - damagePosition.x > 0)
                    {
                        a = 1;
                    }
                    else
                    {
                        a = -1;
                    }
                    instantiate.transform.localScale = new Vector3(1, a, 1);
                }
            }
            else
            {
                health = Mathf.Max(health - damage * 1 / 4, 0);
                if (health == 0)
                {
                    gameObject.GetComponent<IMovement>()?.Hurt(1);
                    death = true;
                }
            }
            changeHealth?.Invoke(this);
        }
        /// <summary>
        /// 燃烧，中毒，流血等生命流失效果，无视护甲
        /// </summary>
        /// <param name="damage"></param>
        /// <param name="exposeArmor"></param>
        public void HealthReduction(float damage, float exposeArmor)
        {
            if (death) return;
            Red();
            armor = Mathf.Max(armor - exposeArmor, 0);
            health = Mathf.Max(health - damage, 0);
            damagePosition = Vector3.zero;
            changeHealth?.Invoke(this);
            if (!death && health == 0)
            {
                gameObject.GetComponent<IMovement>()?.Hurt(1);
                death = true;
            }
        }
        public void Pause()
        {
            retardTime = 0.15f;
            if (skeletal)
            anim.speed = 0.15f;
        }
        public void Red()
        {
            retardTime = 0.15f;
            if (skeletal)
            {
                skeleton.G = 0.25f;
                skeleton.B = 0.25f;
            }
        }
    }
}

