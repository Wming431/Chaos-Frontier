using Spine.Unity;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using Effect;
using UI;

namespace Battle
{
    public class PlayerMovement : MonoBehaviour, IMovement
    {
        public Control input;
        internal BattleInputManager inputManager;
        internal CharacterController controller;
        internal Animator anim;
        private PlayerAnim playerAnim;
        private SkeletonMecanim skM;
        internal Health health;

        [Header("人物状态")]
        [SerializeField] internal float speed;//速度
        [SerializeField] internal float stamina;//耐力
        [SerializeField] internal float staminaChange;//耐力消耗
        [SerializeField] internal float dimatter;//暗体
        [SerializeField] internal float actionEnd;//动画打断，为0时不能控制，-1时只能进行闪避
        [SerializeField] internal Vector2 p_Vector2;//玩家控制移动方向
        [SerializeField] internal float[] skillCD;
        internal float isShift;//玩家疾跑
        internal int attackOrder;//下次是第几段攻击

        internal Vector2 mouseFace;//角色看向鼠标（屏幕位置）
        internal Vector3 mouseMove_Vector3;//位移时，锁定位移方向（用于技能和普攻的位移）
        internal Vector3 move_Vector3;//保留上次移动方向（用于闪避）

        [SerializeField] internal float fireElement;
        [SerializeField] internal float fireElementEnergy;
        [SerializeField] internal float maxFireElementEnergy;
        [SerializeField] internal bool strengthen;

        [Header("参数变量")]
        [Tooltip("加速度")]
        [SerializeField] internal float acSpeed;
        [Tooltip("行走速度")]
        [SerializeField] internal float minSpeed;
        [Tooltip("奔跑速度")]
        [SerializeField] internal float maxSpeed;
        [Tooltip("位移速度（包含闪避，攻击，受击等任何形式）")]
        [SerializeField] internal float dodgeSpeed;
        [Tooltip("基础攻击力")]
        [SerializeField] internal float baseDamage;
        [Tooltip("最大耐力")]
        [SerializeField] internal float maxStamina;
        [Tooltip("耐力恢复基础值")]
        [SerializeField] internal float staminaRecovery;
        [Tooltip("闪避耐力消耗")]
        [SerializeField] internal float dodgeStaminaConsumption;
        [Tooltip("最大暗体")]
        [SerializeField] internal float maxDimatter;
        [Tooltip("每段攻击耐力消耗")]
        [SerializeField] internal float[] attackStaminaConsumption;
        [Tooltip("每段攻击倍率")]
        [SerializeField] internal float[] magnification;
        [Tooltip("技能耐力消耗")]
        [SerializeField] internal float[] skillStaminaConsumption;
        [Tooltip("技能倍率")]
        [SerializeField] internal float[] skillMagnification;
        [Tooltip("技能暗体消耗")]
        [SerializeField] internal float[] skillDimatterConsumption;
        [Tooltip("技能冷却时间")]
        [SerializeField] internal float[] maxSkillCD;
        [Tooltip("技能蓄力时间")]
        [SerializeField] internal float[] skillAimTime;
        [Tooltip("每段攻击事件触发伤害延迟")]
        [SerializeField] internal float[] determineDelay;

        [Header("行为预制体")]
        [SerializeField] GameObject range;
        [SerializeField] GameObject[] attack;
        [SerializeField] GameObject shadowPrefab;
        [SerializeField] GameObject[] skill0;
        [SerializeField] GameObject[] skill1;
        [SerializeField] GameObject[] skill2;
        [SerializeField] GameObject fireElementPrefab;

        [Header("其他")]
        [SerializeField] UnityEvent<PlayerMovement> changeDimatter;
        [SerializeField] LayerMask enemy;
        [SerializeField] LayerMask player;

        //状态机
        internal PBaseState currentState;
        private PBaseState idleState;
        private PBaseState dodgeState;
        private PBaseState battleState;
        private PBaseState skillState;
        private PBaseState struckState;
        private PBaseState deathState;
        private PBaseState aimState;

        private void Awake()
        {
            idleState = new PIdleState();
            dodgeState = new PDodgeState();
            battleState = new PBattleState();
            skillState = new PSkillState();
            struckState = new PStruckState();
            deathState = new PDeathState();
            aimState = new PAimState();
            anim = GetComponentInChildren<Animator>();
            controller = GetComponent<CharacterController>();
            health = GetComponentInChildren<Health>();
            playerAnim = GetComponentInChildren<PlayerAnim>();
            skM = GetComponentInChildren<SkeletonMecanim>();
            inputManager = GameObject.Find("BattleInputManager").GetComponent<BattleInputManager>();
        }
        void Start()
        {
            input = inputManager.input;
            input.Player.Dodge.started += Dodge;
            input.Player.Skill.started += Skill;
            attackOrder = 1;
            actionEnd = 0;
            move_Vector3 = new Vector3(1, 0, 0);
            changeDimatter?.Invoke(this);
            stamina = maxStamina;
        }

        void Update()
        {
            //控制输入
            isShift = input.Player.Run.ReadValue<float>();
            p_Vector2 = input.Share.Move.ReadValue<Vector2>();

            //获取鼠标位置
            Vector3 vector3 = inputManager.GetSelectMapPosition() - transform.position;
            mouseFace = new Vector2(vector3.x, vector3.z);

            //角色眼神跟随鼠标
            skM.skeleton.FindBone("Mouse").SetLocalPosition((Input.mousePosition - new Vector3(Screen.width / 2f, Screen.height / 2f, 0)) / 100 * playerAnim.transform.localScale.x);

            //普攻触发/彩蛋动作
            if (input.Player.Attack.ReadValue<float>() == 1 && actionEnd > 0 && stamina >= attackStaminaConsumption[attackOrder])
            {
                if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit2, float.MaxValue) && hit2.transform.gameObject.name == "Head")
                {
                    anim.SetInteger("SkillType", -2);
                    SwitchState(PlayerState.Skill);
                }
                else
                {
                    SwitchState(PlayerState.Battle);
                }
                actionEnd = 0;
            }

            //移动打断后摇
            if (currentState != idleState && p_Vector2 != Vector2.zero && actionEnd > 0)
            {
                SwitchState(PlayerState.Idle);
            }

            //保留上次移动朝向来决定默认闪避方向
            if (p_Vector2 != new Vector2(0, 0))
            {
                move_Vector3 = new Vector3(p_Vector2.x, 0, p_Vector2.y);
            }

            //耐力自然变化
            if (actionEnd > 0)
            {
                stamina = Mathf.Max(Mathf.Min(stamina + (staminaChange + staminaRecovery) * Time.deltaTime, maxStamina), 0);
            }
            else
            {
                stamina = Mathf.Max(Mathf.Min(stamina + staminaChange * Time.deltaTime, maxStamina), 0);
            }
            GameObject.Find("UI Manager").GetComponent<BattleUIManager>().ChangeStamina(this);

            //技能冷却
            for (int i = 1; i < 3; i++)
            {
                skillCD[i] = Mathf.Max(skillCD[i] - Time.deltaTime, 0);
                GameObject.Find("UI Manager").GetComponent<BattleUIManager>().ChangeSkill(this);
            }

            if (fireElement < 3)
            {
                fireElementEnergy += Time.deltaTime;
                if (fireElementEnergy >= maxFireElementEnergy) AddFireElement();
            }
            GameObject.Find("UI Manager").GetComponent<BattleUIManager>().ChangeFireElementEnergy(this);

            currentState.StateUpdate();
        }

        private void Skill(InputAction.CallbackContext obj)
        {
            if (actionEnd > 0 && stamina > skillStaminaConsumption[(int)input.Player.Skill.ReadValue<float>() - 1] && skillCD[(int)input.Player.Skill.ReadValue<float>() - 1] == 0)
            {
                actionEnd = -1;
                SwitchState(PlayerState.Aim);
            }
        }
        public void Skill0Action()
        {
            stamina -= skillStaminaConsumption[0];
            changeDimatter?.Invoke(this);
            Vector3 attackVector3 = new Vector3(mouseFace.x, 0, mouseFace.y);
            if (attackVector3.x > 0)
            {
                playerAnim.transform.localScale = new Vector3(1, 1, 1);
            }
            if (attackVector3.x < 0)
            {
                playerAnim.transform.localScale = new Vector3(-1, 1, 1);
            }
            Quaternion q = Quaternion.Euler(60, 0, playerAnim.transform.localScale.x * (Vector3.Angle(attackVector3, Vector3.back) - 90));
            int a = 0;
            if (strengthen && dimatter >= skillDimatterConsumption[0])
            {
                dimatter -= skillDimatterConsumption[0];
                strengthen = false;
                RemoveFireElement();
                a = 1;
            }
            GameObject instantiate = Instantiate(skill0[a], transform.position, q);
            Damage damage = instantiate.GetComponentInChildren<Damage>();
            damage.SetDamage(skillMagnification[0] * baseDamage);
            damage.SetExposeArmor(1);
            instantiate.GetComponent<Bullet>().SetVector3(attackVector3);
            instantiate.transform.localScale = new Vector3(playerAnim.transform.localScale.x, instantiate.transform.localScale.y, instantiate.transform.localScale.z);
        }
        public void Skill1Action()
        {
            if (dimatter < skillDimatterConsumption[1]) return;
            stamina -= skillStaminaConsumption[1];
            dimatter -= skillDimatterConsumption[1];
            skillCD[1] = maxSkillCD[1];
            changeDimatter?.Invoke(this);
            for (int i = 0; i < 3; i++)
            {
                float a = playerAnim.transform.localScale.x;
                Vector3 skillPosition = new Vector3(a * 5 + transform.position.x, transform.position.y + 5.2f, transform.position.z + 8.5f);
                Vector3 vector = Quaternion.AngleAxis((i + 1) * -20 * a, Vector3.up) * new Vector3(a, 0, 0);
                GameObject instantiate = Instantiate(skill1[0], skillPosition, playerAnim.transform.rotation, transform.parent);
                instantiate.GetComponent<TrackingMissile>().SetinitialVector(vector);
                instantiate.GetComponent<TrackingMissile>().SetStrengthen(strengthen);
                Damage damage = instantiate.GetComponentInChildren<Damage>();
                damage.SetDamage(skillMagnification[1] * baseDamage);
                damage.SetExposeArmor(1);
            }
            if (strengthen)
            {
                strengthen = false;
                RemoveFireElement();
            }
        }
        public void Skill2Action()
        {
            if (dimatter < skillDimatterConsumption[2]) return;
            stamina -= skillStaminaConsumption[2];
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, 100, enemy);
            bool consumption = false;
            int a = 1;
            if (strengthen) a = 2;
            foreach (Collider collider in hitColliders)
            {
                if (collider.gameObject.TryGetComponent<FireStamp>(out var fireStamp))
                {
                    ThermalOverload(skillMagnification[2] * baseDamage * a, 2 * a, collider.transform.position);
                    consumption = true;
                }
            }
            if (consumption)
            {
                if (strengthen)
                {
                    strengthen = false;
                    RemoveFireElement();
                }
                dimatter -= skillDimatterConsumption[2];
                skillCD[2] = maxSkillCD[2];
                changeDimatter?.Invoke(this);
            }
        }
        private void ThermalOverload(float finalDamage, float exposeArmor, Vector3 position)
        {
            GameObject instantiate = Instantiate(skill2[0], position, Quaternion.Euler(60, 0, 0));
            Instantiate(skill2[1], position + Quaternion.Euler(60, 0, 0) * Vector3.up * health.height, Quaternion.Euler(60, 0, 0));
            Damage damage = instantiate.GetComponentInChildren<Damage>();
            damage.SetDamage(finalDamage);
            damage.SetExposeArmor(exposeArmor);
        }
        public void AddFireElement()
        {
            fireElementEnergy -= maxFireElementEnergy;
            GameObject instantiate = Instantiate(fireElementPrefab, transform);
            instantiate.GetComponent<OrbitAround>().SetStartAngle(fireElement * 120f);
            fireElement += 1;
        }
        public void RemoveFireElement()
        {
            OrbitAround[] children = GetComponentsInChildren<OrbitAround>();
            if (children.Length > 0)
            {
                fireElement -= 1;
                if (fireElement < children.Length)
                {
                    Destroy(children[(int)fireElement].gameObject);
                }
            }
        }

        void IMovement.Hurt(int type)
        {
            if (type == 1)
            {
                if (currentState != deathState) SwitchState(PlayerState.Death);
                transform.parent.gameObject.GetComponent<BattleSystem>().Defeat();
            }
            if (type == 0)
            {
                SwitchState(PlayerState.Struck);
            }
        }

        /// <summary>
        /// 生成攻击预制体
        /// </summary>
        /// <param name="a"></param>
        internal void Attack(int a)
        {
            stamina -= attackStaminaConsumption[a];
            Vector3 attackVector3 = new Vector3(mouseFace.x, 0, mouseFace.y);
            int b = 1;
            if (attackVector3.x > 0)
            {
                playerAnim.transform.localScale = new Vector3(1, 1, 1);
            }
            if (attackVector3.x < 0)
            {
                playerAnim.transform.localScale = new Vector3(-1, 1, 1);
                b = -1;
            }
            Quaternion quaternion = Quaternion.Euler(-90, 180, Mathf.Atan2(attackVector3.x, attackVector3.z) * Mathf.Rad2Deg - 90);
            GameObject instantiate = Instantiate(attack[a], transform);
            instantiate.transform.localScale = new Vector3(b, instantiate.transform.localScale.y, instantiate.transform.localScale.z);
            GameObject ins = Instantiate(range, instantiate.transform.position, quaternion);
            ins.transform.SetParent(instantiate.transform);
            ins.layer = 8;
            Damage damage = ins.GetComponent<Damage>();
            damage.SetDamage(magnification[a] * baseDamage);
            damage.SetGameObject(gameObject);
            damage.SetDetermineDelay(determineDelay[a]);
        }
        public void Death()
        {
            Destroy(gameObject);
        }
        private void Dodge(InputAction.CallbackContext obj)
        {
            if (actionEnd != 0 && stamina > dodgeStaminaConsumption)
            {
                actionEnd = 0;
                stamina -= dodgeStaminaConsumption;
                SwitchState(PlayerState.Dodge);
            }
        }
        internal void CreateShadow()
        {
            MeshFilter meshFilter;
            meshFilter = skM.GetComponent<MeshFilter>();
            if (meshFilter.sharedMesh != null)
            {
                GameObject instantiate = Instantiate(shadowPrefab, playerAnim.transform.position, playerAnim.transform.rotation, transform.parent);
                instantiate.transform.localScale = playerAnim.transform.localScale;
                Shadow shadow = instantiate.GetComponent<Shadow>();
                shadow.SetState(meshFilter.mesh);
            }
        }
        public void ActionEnd(int a)
        {
            if (a == -1) actionEnd = 1;
            if (actionEnd == -1) actionEnd = a;
        }
        public void AnimEnd(int a)
        {
            if (currentState != idleState && actionEnd > 0) SwitchState(PlayerState.Idle);
        }

        public void MouseDirection()
        {
            mouseMove_Vector3 = new Vector3(mouseFace.x, 0, mouseFace.y);
        }
        public void MoveStart(float a)
        {
            MouseDirection();
            if (mouseMove_Vector3.x > 0)
            {
                playerAnim.transform.localScale = new Vector3(1, 1, 1);
            }
            if (mouseMove_Vector3.x < 0)
            {
                playerAnim.transform.localScale = new Vector3(-1, 1, 1);
            }
        }

        /// <summary>
        /// 状态机转换
        /// </summary>
        /// <param name="state"></param>
        public void SwitchState(PlayerState state)
        {
            var newState = state switch
            {
                PlayerState.Idle => idleState,
                PlayerState.Dodge => dodgeState,
                PlayerState.Battle => battleState,
                PlayerState.Skill => skillState,
                PlayerState.Struck => struckState,
                PlayerState.Death => deathState,
                PlayerState.Aim => aimState,
                _ => null
            };
            playerAnim.moveStart = 0;
            //Debug.Log(gameObject.name + newState);
            currentState.OnExit();
            currentState = newState;
            currentState.OnEnter(this);
        }

        private void OnEnable()
        {
            currentState = skillState;
            currentState.OnEnter(this);
        }
        private void OnDisable()
        {
            currentState.OnExit();
        }
    }
}

