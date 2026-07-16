using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Battle
{
    public class StruckState : BaseState
    {
        float waitTime;
        Vector3 vector3;
        public override void OnEnter(EnemyMovement enemyMA)
        {
            currentEnemy = enemyMA;
            currentEnemy.navMeshAgent.speed = 0;
            currentEnemy.navMeshAgent.velocity = new Vector3(0, 0, 0);
            vector3 = currentEnemy.transform.position - currentEnemy.gameObject.GetComponent<Health>().damagePosition;
            currentEnemy.navMeshAgent.destination = currentEnemy.transform.position + vector3.normalized * currentEnemy.speed * 10f;
            waitTime = currentEnemy.health.struckTime;
            if (!currentEnemy.struck)
            {
                currentEnemy.anim.SetTrigger("Struck");
                currentEnemy.struck = true;
            }
        }
        public override void StateUpdate()
        {

            waitTime -= Time.deltaTime;
            currentEnemy.navMeshAgent.velocity = vector3.normalized * currentEnemy.speed * waitTime * waitTime * 6f;
            if (waitTime <= 0)
            {
                currentEnemy.anim.SetTrigger("Recover");
                currentEnemy.struck = false;
                currentEnemy.SwitchState(NPCState.Chase);
            }
        }

        public override void OnExit()
        {

        }

    }
}
