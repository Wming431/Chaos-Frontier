using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class FireElementEnergy : MonoBehaviour
    {
        Transform target;
        float speed;

        void Start()
        {
            speed = 0f;
        }

        void Update()
        {
            speed = Mathf.Min(speed + Time.deltaTime * 64f, 128f);
            if (target = GameObject.Find("Alioth")?.transform)
            {
                Vector3 vector3 = new Vector3(target.position.x, target.position.y + 5f, target.position.z);
                transform.position += (vector3 - transform.position).normalized * speed * Time.deltaTime;
            }
            else
            {
                Invoke("Destroy", 0.5f);
            }
        }

        void OnTriggerEnter(Collider coll)
        {
            if (coll.transform != target) return;
            target.gameObject.GetComponent<PlayerMovement>().fireElementEnergy += 2;
            GetComponent<Collider>().enabled = false;
            Invoke("Destroy", 0.5f);
        }
        public void Destroy()
        {
            Destroy(gameObject);
        }
    }
}

