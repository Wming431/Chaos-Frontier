using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

namespace Battle
{
    public class BuildingMovement : MonoBehaviour, IMovement
    {
        [SerializeField]
        internal int ID;
        [SerializeField]
        private UnityEvent check;

        void Start()
        {
            Health health = GetComponent<Health>();
            health.health = health.maxHealth;
        }

        void IMovement.Hurt(int type)
        {
            if (type == 1)
            {
                transform.parent.parent.GetComponent<BuildingSystem.ObjectPlacer>()?.Remove(transform.position);
            }
            if (type == 0)
            {
                
            }
        }
        public void Check()
        {
            check.Invoke();
        }
    }
}