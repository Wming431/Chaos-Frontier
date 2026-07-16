using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Battle
{
    public class TrackingMissile : MonoBehaviour
    {
        private CharacterController controller;
        [Header("参数变量")]
        [SerializeField] float speed;//飞行速度
        [SerializeField] float angularSpeed;//角速度
        [SerializeField] float trackingDelay;//发射后初始硬直时间
        [SerializeField] float range;//飞弹追踪范围
        [SerializeField] Vector3 initialVector;//初始方向
        [SerializeField] LayerMask hostilityLayerMask;//追踪筛选
        [SerializeField] bool strengthen;//是否强化
        [SerializeField] float endTime;//飞行结束时间
        [SerializeField] float strengthenDamage;


        [SerializeField] GameObject[] attack;
        [SerializeField] GameObject flameBurn;
        [SerializeField] GameObject thermalOverload;
        [SerializeField] GameObject fireElementEnergy;

        [Header("状态")]
        [SerializeField] float waitTime;
        [SerializeField] Vector3 direction;//当前飞行方向

        Damage damage;
        int turn;
        Collider target;
        float rotationAngle;//旋转角度
        Quaternion planeRotation;//斜地板平面
        void Start()
        {
            damage = GetComponentInChildren<Damage>();
            controller = GetComponent<CharacterController>();
            planeRotation = Quaternion.Euler(-30, 0, 0);
            direction = planeRotation * initialVector;
            waitTime = 0;
            turn = Random.Range(0, 2) * 2 - 1;
            damage.SetDetermineDelay(trackingDelay);
        }

        void Update()
        {
            waitTime += Time.deltaTime;
            if (waitTime > trackingDelay)
            {
                Vector3 projection = new Vector3(transform.position.x, 0, transform.position.z - transform.position.y * 1.732f);
                Collider[] hitColliders = Physics.OverlapSphere(projection, range, hostilityLayerMask);
                Collider closestObject = null;
                float closestDistance = Mathf.Infinity;
                if (hitColliders.Length != 0 && waitTime > trackingDelay + 360 / angularSpeed)
                {
                    if (target == null)
                        foreach (Collider collider in hitColliders)
                        {
                            float distance = Vector3.Distance(projection, collider.transform.position);
                            if (distance < closestDistance)
                            {
                                closestDistance = distance;
                                closestObject = collider;
                            }
                            if (closestObject != null)
                            {
                                target = closestObject;
                            }
                        }
                    if (target.enabled == false)
                    {
                        waitTime = trackingDelay;
                        target = null;
                        turn = Random.Range(0, 2) * 2 - 1;
                        rotationAngle = -CalculateRotationAngle(direction);
                        return;
                    }
                    direction = Vector3.RotateTowards(direction, (target.transform.position + new Vector3(0, 5, 0) - transform.position).normalized, angularSpeed / 57 * Time.deltaTime, 0);
                    float angle = CalculateRotationAngle(direction);
                    transform.localRotation = Quaternion.Euler(60, 0, -angle);
                }
                else
                {
                    rotationAngle += turn * angularSpeed * Time.deltaTime;
                    Quaternion rotation = Quaternion.AngleAxis(rotationAngle, planeRotation * Vector3.up);
                    direction = rotation * (planeRotation * initialVector);
                    transform.localRotation = Quaternion.Euler(60, 0, -rotationAngle);
                    if (rotationAngle >= 360f) rotationAngle -= 360f;
                }
            }
            if (waitTime < endTime)
            {
                controller.Move(direction * speed * Time.deltaTime);
            }
            else
            {
                Invoke("Destroy", 0.5f);
            }

        }
        public void SetinitialVector(Vector3 vector3)
        {
            initialVector = vector3;
            transform.localRotation = Quaternion.Euler(60, 0, -CalculateRotationAngle(initialVector));
        }
        public void SetStrengthen(bool strengthen)
        {
            this.strengthen = strengthen;
        }
        float CalculateRotationAngle(Vector3 currentVector3)
        {
            Vector3 inverseRotated = Quaternion.Inverse(planeRotation) * currentVector3;
            inverseRotated.y = 0f;
            inverseRotated.Normalize();
            float angle = Vector3.SignedAngle(Vector3.right, inverseRotated, Vector3.up);
            if (angle < 0) angle += 360f;
            return angle;
        }
        void OnTriggerEnter(Collider coll)
        {
            if (target == coll && speed != 0f)
            {
                damage.TakeDamage(coll);
                if (!strengthen)
                {
                    Instantiate(attack[0], transform.position, transform.rotation);
                }
                else
                {
                    GameObject instantiate = Instantiate(attack[1], transform.position, Quaternion.Euler(60, 0, 0));
                    Damage damage = instantiate.GetComponentInChildren<Damage>();
                    damage.SetDamage(strengthenDamage);
                    damage.SetExposeArmor(0.5f);
                }
                speed = 0f;
                Invoke("Destroy", 0.5f);
            }
        }
        public void Destroy()
        {
            Destroy(gameObject);
        }
    }
}

