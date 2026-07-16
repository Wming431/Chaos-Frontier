using UnityEngine;

namespace Effect
{
    public class OrbitAround : MonoBehaviour
    {
        private Vector3 pivotAxis = Quaternion.Euler(30, 0, 0) * Vector3.up;
        private float radius = 6f;
        private float speed = 256f;
        private float startAngle = 0f;
        private float heightOffset = 3.75f;
        private float forwardOffset = 6.5f;

        void Start()
        {
            UpdatePosition();
        }

        void Update()
        {
            UpdatePosition();
        }

        void UpdatePosition()
        {
            if (transform.parent == null) return;
            Vector3 orbitPosition = Quaternion.AngleAxis(Time.time * speed + startAngle, pivotAxis) * Vector3.forward * radius;
            orbitPosition += Vector3.up * heightOffset;
            orbitPosition += Vector3.forward * forwardOffset;
            transform.localPosition = orbitPosition;
        }
        public void SetStartAngle(float angle)
        {
            startAngle = angle;
        }
    }
}
