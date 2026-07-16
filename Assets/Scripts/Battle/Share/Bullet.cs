using UnityEngine;

namespace Battle
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] float speed;
        Vector3 vector3 = Vector3.zero;
        void Update()
        {
            transform.position += vector3.normalized * speed * Time.deltaTime;
        }
        public void SetVector3(Vector3 vector3)
        {
            this.vector3 = vector3;
        }
    }

}
