using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Battle
{
    public class EnemyMovement : MonoBehaviour, IMovement
    {
        protected EnemyAnim enemyAnim;
        protected SkeletonMecanim skM;
        internal Animator anim;
        internal NavMeshAgent navMeshAgent;
        internal Health health;

        [Header("参数变量")]
        [SerializeField] internal int ID;
        [SerializeField] internal float attackRange;
        [SerializeField] internal float skillRange;
        [SerializeField] internal float speed;
        [SerializeField] internal float attackTime;
        [SerializeField] internal float skillTime;
        [SerializeField] internal float searchRadius;
        [SerializeField] internal LayerMask hostilityLayerMask;
        [SerializeField] internal LayerMask similarLayerMask;
        [SerializeField] internal float attackSpeed;
        [SerializeField] internal float baseDamage;
        [SerializeField] internal float[] magnification;
        [SerializeField] internal float[] determineDelay;
        [SerializeField] internal float[] AimTime;

        [Header("行为预制体")]
        [SerializeField] internal GameObject[] attack;
        [SerializeField] protected GameObject attackCollider;


        internal bool inAttack;
        internal Vector3 attackVector3;
        internal Transform target;
        internal bool struck = false;
        internal float waitTime;
        internal bool enrage = false;

        internal BaseState currentState;
        internal BaseState idleState;
        protected BaseState chaseState;
        protected BaseState battleState;
        protected BaseState skillState;
        protected BaseState struckState;
        protected BaseState deathState;



        protected virtual void Awake()
        {
            skM = GetComponentInChildren<SkeletonMecanim>();
            enemyAnim = GetComponentInChildren<EnemyAnim>();
            anim = GetComponentInChildren<Animator>();
            navMeshAgent = GetComponent<NavMeshAgent>();
            health = GetComponent<Health>();
            idleState = new IdleState();
            chaseState = new ChaseState();
            battleState = new BattleState();
            struckState = new StruckState();
            deathState = new DeathState();
        }


        void IMovement.Hurt(int type)
        {
            if (type == 1)
            {
                if (currentState != deathState) SwitchState(NPCState.Death);
            }
            else if (type == 0 && !inAttack)
            {
                enrage = true;
                SwitchState(NPCState.Struck);
            }
        }

        public void Update()
        {
            waitTime += Time.deltaTime;
            currentState.StateUpdate();
        }
        public bool FindTarget()
        {
            float closestDistance = Mathf.Infinity;
            Collider closestObject = null;
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, searchRadius, hostilityLayerMask);
            if (hitColliders.Length == 0)
            {
                if (enrage && target != null)
                    return true;
                SwitchState(NPCState.Idle);
                navMeshAgent.destination = transform.position;
                return false;
            }
            foreach (Collider collider in hitColliders)
            {
                float distance = Vector3.Distance(transform.position, collider.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestObject = collider;
                }
                if (closestObject != null)
                {
                    target = closestObject.transform;
                }
            }
            return true;
        }
        public void SetTarget(Transform target)
        {
            this.target = target;
            enrage = true;
            SwitchState(NPCState.Chase);
        }
        public virtual void AwakenFellowMembers()
        {

        }
        public virtual void Skill(int a)
        {

        }
        public void SwitchState(NPCState state)
        {
            var newState = state switch
            {
                NPCState.Idle => idleState,
                NPCState.Chase => chaseState,
                NPCState.Battle => battleState,
                NPCState.Skill => skillState,
                NPCState.Struck => struckState,
                NPCState.Death => deathState,
                _ => null
            };
            //Debug.Log(gameObject.name + newState);
            currentState.OnExit();
            currentState = newState;
            currentState.OnEnter(this);
        }
        public void Death()
        {
            Destroy(gameObject);
        }

        public void Attack(int a)
        {
            if (!FindTarget()) return;
            Vector3 attackVector3 = (target.position - transform.position).normalized;
            int b;
            if (attackVector3.x > 0)
            {
                b = 1;
            }
            else
            {
                b = -1;
            }
            Quaternion quaternion = Quaternion.Euler(-90, 180, Mathf.Atan2(attackVector3.x, attackVector3.z) * Mathf.Rad2Deg - 90);
            GameObject instantiate = Instantiate(attack[a], transform);
            instantiate.transform.localScale = new Vector3(b, instantiate.transform.localScale.y, instantiate.transform.localScale.z);
            GameObject ins = Instantiate(attackCollider, instantiate.transform.position, quaternion);
            ins.transform.SetParent(instantiate.transform);
            ins.layer = 9;
            Damage damage = ins.GetComponent<Damage>();
            damage.SetDamage(magnification[a] * baseDamage);
            damage.SetGameObject(gameObject);
            damage.SetDetermineDelay(determineDelay[a]);
            damage.SetExposeArmor(1);
        }
        public void MoveStart(float a)
        {
            navMeshAgent.destination = target.position + attackVector3.normalized * a * attackSpeed;
            navMeshAgent.speed = a * attackSpeed;
            navMeshAgent.velocity = attackVector3.normalized * a * attackSpeed;
        }
        public void MoveEnd(float a)
        {
            navMeshAgent.speed = a * attackSpeed;
        }
        public void AnimEnd(float a)
        {
            if (currentState != deathState) SwitchState(NPCState.Chase);
        }
        public void Skin_N(float a)
        {
            if (skM.skeleton?.Skin?.Name == "H")
            {
                skM.Skeleton.SetSkin("N");
                skM.Skeleton.SetSlotsToSetupPose();
            }
        }
        public void Skin_H(float a)
        {
            if (skM.skeleton?.Skin?.Name == "N")
            {
                skM.Skeleton.SetSkin("H");
                skM.Skeleton.SetSlotsToSetupPose();
            }
        }
        public void OnDisable()
        {
            currentState.OnExit();
        }
        public void OnEnable()
        {
            currentState = idleState;
            currentState.OnEnter(this);
        }
    }
}