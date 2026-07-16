using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class BattleState : BaseState
    {
        float waitTime;
        float fullTime;
        EnemyAnim enemyAnim;

        public override void OnEnter(EnemyMovement enemyMA)
        {
            currentEnemy = enemyMA;
            currentEnemy.navMeshAgent.speed = 0;
            currentEnemy.navMeshAgent.velocity = new Vector3(0, 0, 0);
            enemyAnim = currentEnemy.GetComponentInChildren<EnemyAnim>();
            currentEnemy.anim.SetTrigger("Attack");
            currentEnemy.attackVector3 = (currentEnemy.target.position - currentEnemy.transform.position);
            fullTime = currentEnemy.AimTime[0];
            waitTime = 0;
        }
        public override void StateUpdate()
        {
            if (!currentEnemy.FindTarget()) return;
            if ((currentEnemy.target.position - currentEnemy.transform.position).x >= 0)
            {
                enemyAnim.transform.localScale = new Vector3(1, 1, 1);
            }
            else
            {
                enemyAnim.transform.localScale = new Vector3(-1, 1, 1);
            }
            waitTime += Time.deltaTime;
            if (waitTime > fullTime && !currentEnemy.inAttack)
            {
                currentEnemy.inAttack = true;
                currentEnemy.anim.SetTrigger("AttackAction");
            }
        }

        public override void OnExit()
        {
            currentEnemy.waitTime = 0;
            currentEnemy.inAttack = false;
        }
    }
}

