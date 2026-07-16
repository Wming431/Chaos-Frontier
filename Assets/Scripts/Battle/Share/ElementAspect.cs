using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class ElementAspect : MonoBehaviour
    {
        [SerializeField] int type;

        public void Aspect(GameObject gameObject)
        {
            if (type == 1)
            {
                FireAspect(gameObject);
            }
        }
        void FireAspect(GameObject gameObject)
        {
            var fireStamp = gameObject.GetComponent<FireStamp>() ?? gameObject.AddComponent<FireStamp>();
            fireStamp.waitTime = 0f;
            fireStamp.damage = 5f;
        }
    }
}
