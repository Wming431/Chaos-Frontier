using Cinemachine;
using UnityEngine;

namespace CameraBehavior
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Battle.PlayerMovement playerMovement;
        private GameObject mouseCamera;
        float height;

        private void Start()
        {
            Transform camera = GameObject.FindGameObjectWithTag("Camera").transform;
            mouseCamera = camera.GetChild(1).gameObject;
            camera.GetChild(0).GetComponent<CinemachineVirtualCamera>().Follow = transform;
            mouseCamera.GetComponent<CinemachineVirtualCamera>().Follow = transform;
        }
        void Update()
        {
            Vector3 vector3 = new Vector3(playerMovement.mouseFace.x, height, playerMovement.mouseFace.y) / 6;
            transform.position += (playerMovement.transform.position + vector3 - transform.position) * Time.deltaTime;
            if (Vector3.Distance(Vector3.zero, vector3) > 8 && !mouseCamera.activeInHierarchy)
            {
                mouseCamera.SetActive(true);
            }
            if (Vector3.Distance(Vector3.zero, vector3) <= 8 && mouseCamera.activeInHierarchy)
            {
                mouseCamera.SetActive(false);
            }
        }

        public void SetHeight(float height)
        {
            this.height = height;
        }
    }
}
