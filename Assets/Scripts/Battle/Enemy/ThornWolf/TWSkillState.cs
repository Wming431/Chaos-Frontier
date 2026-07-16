using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class TWSkillState : BaseState
    {
        float waitTime;
        float fullTime;
        EnemyAnim enemyAnim;
        AimBar aimBar;

        public override void OnEnter(EnemyMovement enemyMA)
        {
            currentEnemy = enemyMA;
            currentEnemy.navMeshAgent.speed = 0;
            currentEnemy.navMeshAgent.velocity = new Vector3(0, 0, 0);
            enemyAnim = currentEnemy.GetComponentInChildren<EnemyAnim>();
            aimBar = currentEnemy.transform.GetChild(1)?.GetComponent<AimBar>();
            currentEnemy.anim.SetTrigger("Skill");
            aimBar.gameObject.SetActive(true);
            currentEnemy.attackVector3 = (currentEnemy.target.position - currentEnemy.transform.position);
            fullTime = currentEnemy.AimTime[1];
            waitTime = 0;
            aimBar.transform.localRotation = Quaternion.Euler(0, 0, 0);
            float angle = Vector3.SignedAngle(Vector3.right, currentEnemy.attackVector3, Vector3.up);
            aimBar.transform.localRotation = Quaternion.Euler(0, angle, 0);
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
                aimBar.gameObject.SetActive(false);
                currentEnemy.anim.SetTrigger("AttackAction");
            }
            else
            {
                aimBar.ChangeAimBar(waitTime / fullTime);
            }
        }

        public override void OnExit()
        {
            currentEnemy.waitTime = 0;
            currentEnemy.inAttack = false;
            aimBar.gameObject.SetActive(false);
        }
    }
}