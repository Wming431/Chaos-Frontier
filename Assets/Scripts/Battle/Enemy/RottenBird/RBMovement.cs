using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class RBMovement : EnemyMovement
    {
        protected override void Awake()
        {
            base.Awake();
            deathState = new RBDeathState();
        }
        public override void AwakenFellowMembers()
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, searchRadius, similarLayerMask);
            foreach (Collider collider in hitColliders)
            {
                if (collider.gameObject != gameObject)
                {
                    if (collider.TryGetComponent<RBMovement>(out var enemyMA) && enemyMA.currentState == enemyMA.idleState)
                    {
                        enemyMA.SwitchState(NPCState.Chase);
                        enemyMA.enrage = enrage;
                    }
                }
            }
        }
        public override void Skill(int a)
        {
            GameObject instantiate = Instantiate(attack[1], transform.position + new Vector3(0f, 5f, 8.33f), Quaternion.Euler(60, 0, 0));
            Damage damage = instantiate.GetComponentInChildren<Damage>();
            damage.SetDamage(baseDamage * magnification[1]);
            damage.SetExposeArmor(2f);
        }
    }
}