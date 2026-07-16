using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Battle
{
    public class FireStamp : MonoBehaviour
    {
        float stampTime;
        internal float damage;
        internal float waitTime;
        float damageCD;
        Health health;
        AsyncOperationHandle<GameObject> flameBurnhandle;
        void Start()
        {
            stampTime = 15f;
            waitTime = 0f;
            damageCD = 0f;
            health = GetComponent<Health>();
        }
        private void OnFlameBurnLoaded(AsyncOperationHandle<GameObject> flameBurnhandle)
        {
            if (flameBurnhandle.Status == AsyncOperationStatus.Succeeded && this != null)
            {
                GameObject flameBurn = flameBurnhandle.Result;
                if (transform.childCount < 1)
                    return;
                GameObject instantiate = Instantiate(flameBurn, transform.GetChild(0));
                instantiate.transform.position += Quaternion.Euler(60, 0, 0) * Vector3.up * health.height;
            }

        }

        void Update()
        {
            waitTime += Time.deltaTime;
            damageCD -= Time.deltaTime;
            if (waitTime > stampTime)
            {
                Destroy(this);
            }
            if (damageCD < 0)
            {
                damageCD = 1;
                health?.HealthReduction(damage, 0.2f);
                flameBurnhandle = Addressables.LoadAssetAsync<GameObject>("Prefabs/Battle/BattleShare/FlameBurn.prefab");
                flameBurnhandle.Completed += OnFlameBurnLoaded;
            }
        }
    }
}

