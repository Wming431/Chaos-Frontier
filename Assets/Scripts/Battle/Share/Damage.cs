using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class Damage : MonoBehaviour
    {
        private float damage;
        private float exposeArmor = 0;
        private GameObject causeGameObject;
        private ParticleSystem particle;
        private float determineDelay;
        private float waitTime;
        private Collider coll;
        private List<Collider> overCollider = new();
        [SerializeField] bool continued;
        private void Awake()
        {
            coll = GetComponent<Collider>();
            causeGameObject = null;
        }
        void Start()
        {
            particle = GetComponentInParent<ParticleSystem>();
            waitTime = 0;
        }

        void Update()
        {
            waitTime += Time.deltaTime;
            if (waitTime > determineDelay)
            {
                coll.enabled = true;
            }
        }
        void OnTriggerEnter(Collider coll)
        {
            foreach (Collider c in overCollider)
            {
                if (c == coll)
                {
                    //Debug.Log(coll.gameObject.name + "repeat");
                    return;
                }
            }
            overCollider.Add(coll);
            TakeDamage(coll);
            Pause();
        }
        /// <summary>
        /// 造成伤害，附加效果
        /// </summary>
        /// <param name="coll"></param>
        public void TakeDamage(Collider coll)
        {
            coll.GetComponent<Health>()?.TakeDamage(damage, exposeArmor, causeGameObject, transform.parent.position);
            GetComponent<ElementAspect>()?.Aspect(coll.gameObject);
        }
        /// <summary>
        /// 命中停顿效果
        /// </summary>
        public void Pause()
        {
            if (particle != null)
            {
                ParticleSystem.MainModule main = particle.main;
                main.simulationSpeed = 0.15f;
                Invoke("PauseOver", 0.15f);
            }
        }
        public void PauseOver()
        {
            ParticleSystem.MainModule main = particle.main;
            main.simulationSpeed = 1f;
            if (!continued) coll.enabled = false;
        }
        public void SetDamage(float damage)
        {
            this.damage = damage;
        }
        public void SetGameObject(GameObject causeGameObject)
        {
            this.causeGameObject = causeGameObject;
        }
        public void SetDetermineDelay(float delay)
        {
            this.determineDelay = delay;
        }
        public void SetExposeArmor(float exposeArmor)
        {
            this.exposeArmor = exposeArmor;
        }
    }

}
