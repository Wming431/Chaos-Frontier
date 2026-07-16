using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class IdleState : BaseState
    {
        public override void OnEnter(EnemyMovement enemyMA)
        {
            currentEnemy = enemyMA;
            currentEnemy.anim.SetFloat("MoveSpeed", 0);
            currentEnemy.navMeshAgent.destination = currentEnemy.transform.position;
            currentEnemy.Skin_N(1);
        }
        public override void StateUpdate()
        {
            Collider[] hitColliders = Physics.OverlapSphere(currentEnemy.transform.position, currentEnemy.searchRadius / 4, currentEnemy.hostilityLayerMask);
            if (hitColliders.Length != 0)
            {
                currentEnemy.SwitchState(NPCState.Chase);
            }
        }

        public override void OnExit()
        {

        }
    }
}