using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

namespace Battle
{
    public class ChaseState : BaseState
    {
        bool see;
        bool inRange;
        bool near;
        Ray ray;
        RaycastHit rayHit;
        EnemyAnim enemyAnim;
        public override void OnEnter(EnemyMovement enemyMA)
        {
            currentEnemy = enemyMA;
            currentEnemy.navMeshAgent.speed = currentEnemy.speed;
            enemyAnim = currentEnemy.GetComponentInChildren<EnemyAnim>();
            currentEnemy.anim.SetTrigger("Recover");
            currentEnemy.Skin_H(1);
            Collider[] hitColliders = Physics.OverlapSphere(currentEnemy.transform.position, currentEnemy.searchRadius, currentEnemy.hostilityLayerMask);
            GameObject closestObject = null;
            float closestDistance = Mathf.Infinity;
            foreach (Collider collider in hitColliders)
            {
                float distance = Vector3.Distance(currentEnemy.transform.position, collider.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestObject = collider.gameObject;
                }
                if (closestObject != null)
                {
                    currentEnemy.target = closestObject.transform;
                }
            }
            currentEnemy.AwakenFellowMembers();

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
            currentEnemy.navMeshAgent.destination = currentEnemy.target.position;
            currentEnemy.anim.SetFloat("MoveSpeed", currentEnemy.navMeshAgent.velocity.magnitude / currentEnemy.speed);

            inRange = Vector3.Distance(currentEnemy.transform.position, currentEnemy.target.position) < currentEnemy.skillRange;

            near = Vector3.Distance(currentEnemy.transform.position, currentEnemy.target.position) < currentEnemy.attackRange;

            ray = new Ray(new Vector3(currentEnemy.transform.position.x, currentEnemy.transform.position.y + 5, currentEnemy.transform.position.z), currentEnemy.target.position - currentEnemy.transform.position);
            see = Physics.Raycast(ray, out rayHit) && rayHit.collider.gameObject.layer == 3;

            if (near && currentEnemy.waitTime > currentEnemy.attackTime)
            {
                currentEnemy.SwitchState(NPCState.Battle);
            }
            else
            if (inRange && see && currentEnemy.waitTime > currentEnemy.skillTime)
            {
                currentEnemy.SwitchState(NPCState.Skill);
            }
        }

        public override void OnExit()
        {

        }
    }
}

