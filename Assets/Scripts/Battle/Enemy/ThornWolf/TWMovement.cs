using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Battle
{
    public class TWMovement : EnemyMovement
    {
        protected override void Awake()
        {
            base.Awake();
            skillState = new TWSkillState();
        }
        public override void AwakenFellowMembers()
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, searchRadius, similarLayerMask);
            foreach (Collider collider in hitColliders)
            {
                if (collider.gameObject != gameObject)
                {
                    if (collider.TryGetComponent<TWMovement>(out var enemyMA) && enemyMA.currentState == enemyMA.idleState)
                    {
                        enemyMA.SwitchState(NPCState.Chase);
                        enemyMA.enrage = enrage;
                    }
                }
            }
        }
    }
}