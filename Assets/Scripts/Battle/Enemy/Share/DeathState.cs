using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class DeathState : BaseState
    {
        float waitTime;
        Vector3 vector3;
        Skeleton skeleton;
        EnemyAnim enemyAnim;
        public override void OnEnter(EnemyMovement enemyMA)
        {
            currentEnemy = enemyMA;
            enemyAnim = currentEnemy.GetComponentInChildren<EnemyAnim>();
            currentEnemy.navMeshAgent.speed = 0;
            currentEnemy.navMeshAgent.velocity = new Vector3(0, 0, 0);
            skeleton = currentEnemy.gameObject.GetComponentInChildren<SkeletonRenderer>().Skeleton;
            if (currentEnemy.gameObject.GetComponentInChildren<Health>().damagePosition != Vector3.zero)
            {
                vector3 = currentEnemy.transform.position - currentEnemy.gameObject.GetComponentInChildren<Health>().damagePosition;
                currentEnemy.navMeshAgent.destination = currentEnemy.transform.position + 10f * currentEnemy.speed * vector3.normalized;
            }
            else
            {
                currentEnemy.navMeshAgent.destination = Vector3.zero;
            }
            currentEnemy.Skin_N(1);
            waitTime = 1.8f;
            currentEnemy.anim.SetTrigger("Death");
            currentEnemy.GetComponent<Collider>().enabled = false;
            currentEnemy.transform.Find("EnemyStatBar").gameObject.SetActive(false);
        }
        public override void StateUpdate()
        {
            waitTime -= Time.deltaTime;
            currentEnemy.navMeshAgent.velocity = vector3.normalized * currentEnemy.speed * waitTime;
            if (waitTime < 1)
            {
                skeleton.A = waitTime;
            }
            if (waitTime <= 0)
            {
                currentEnemy.Death();
            }
        }

        public override void OnExit()
        {

        }
    }
}
