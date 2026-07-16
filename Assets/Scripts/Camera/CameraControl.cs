using Cinemachine;
using UnityEngine;

namespace CameraBehavior
{
    public class CameraControl : MonoBehaviour
    {
        private CinemachineConfiner confiner;
        [SerializeField]
        private CinemachineImpulseSource ImpulseSource;
        [SerializeField]
        private ScriptsObject.VoidEventSO cameraShakeEvent;

        private void Awake()
        {
            confiner = GetComponent<CinemachineConfiner>();
        }
        private void OnEnable()
        {
            cameraShakeEvent.OnEventRaised += OnCameraShakeEvent;
        }

        private void OnDisable()
        {
            cameraShakeEvent.OnEventRaised -= OnCameraShakeEvent;
        }
        private void Start()
        {
            GetNewCameraBounds();
        }
        private void OnCameraShakeEvent()
        {
            ImpulseSource.GenerateImpulse();
        }

        public void GetNewCameraBounds()
        {
            var obj = GameObject.FindGameObjectWithTag("Bounds");
            if (obj != null)
            {
                confiner.m_BoundingVolume = obj.GetComponent<Collider>();
                confiner.InvalidatePathCache();
            }
        }
    }

}
