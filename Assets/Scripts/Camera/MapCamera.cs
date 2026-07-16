using Battle;
using Cinemachine;
using MapSystem;
using System;
using System.Collections;
using UnityEngine;

namespace CameraBehavior
{
    public class MapCamera : MonoBehaviour
    {
        private CinemachineConfiner confiner;
        [SerializeField]
        private float moveSpeed;
        [SerializeField]
        private InputManager inputManager;
        private bool lockC = false;
        [SerializeField]
        private ScriptsObject.Vector3EventSO positionEvent;
        [SerializeField] private float animationDuration;
        [SerializeField] private float animationDuration2;
        [SerializeField]
        private AnimationCurve movementCurve =
            new(new Keyframe(0, 0), new Keyframe(1, 1));
        private Coroutine movementCoroutine;
        [SerializeField]
        private ScriptsObject.IntEventSO scrollScale;
        private Transform child;
        internal float targetScale;
        private Vector3 velocity;
        [SerializeField]
        private float maxScale;
        [SerializeField]
        private SquadDisplay squadDisplay;
        private static Vector3 initialPos;
        [SerializeField]
        private Vector3 boundary;
        private BuildingSystem.ObjectPlacer objectPlacer;

        private void OnEnable()
        {
            Load();
            positionEvent.OnEventRaised += MoveTo;
            scrollScale.OnEventRaised += ScrollScale;
        }

        private void OnDisable()
        {
            positionEvent.OnEventRaised -= MoveTo;
            scrollScale.OnEventRaised -= ScrollScale;
            if (!lockC)
            {
                Save();
            }
        }

        private void ScrollScale(int a)
        {
            if (lockC) return;
            targetScale -= a * 0.5f;
            if (targetScale < -maxScale)
            {
                targetScale = -maxScale;
            }
            if (targetScale > maxScale)
            {
                targetScale = maxScale;
            }
        }

        private void MoveTo(Vector3 position)
        {
            if (movementCoroutine != null)
            {
                StopCoroutine(movementCoroutine);
            }
            movementCoroutine = StartCoroutine(MoveCamera(position));
        }
        private IEnumerator MoveCamera(Vector3 endPos)
        {
            lockC = true;
            Vector3 startPos = transform.position;
            float elapsedTime = 0f;

            while (elapsedTime < animationDuration)
            {
                float t = movementCurve.Evaluate(elapsedTime / animationDuration);

                transform.position = Vector3.Lerp(startPos, endPos, t);

                elapsedTime += Time.deltaTime;
                yield return null;
            }
            transform.position = endPos;
            Save();


            Vector3 endPos2 = transform.position;
            Vector3 startPos2 = child.position;
            float elapsedTime2 = 0f;
            while (elapsedTime2 < animationDuration2)
            {
                float t = movementCurve.Evaluate(elapsedTime2 / animationDuration2);

                child.position = Vector3.Lerp(startPos2, endPos2, t);

                elapsedTime2 += Time.deltaTime;
                yield return null;
            }
            child.position = endPos2;
            movementCoroutine = null;
        }

        private void Awake()
        {
            confiner = GetComponent<CinemachineConfiner>();
            child = transform.GetChild(0);
            initialPos = new Vector3(child.position.x, child.position.y, child.position.z);
            objectPlacer = FindObjectOfType<BuildingSystem.ObjectPlacer>();
            if (objectPlacer != null)
            {
                float a = objectPlacer.GetSettlemmentSize();
                boundary = new Vector3(a, 0, a);
            }
        }

        void Update()
        {
            if (lockC) return;
            velocity = Vector3.MoveTowards(velocity, GetCameraMovement(), Time.deltaTime * 5);
            transform.position += 0.4f * Time.deltaTime * (child.position.y + 30) * velocity;
            float x = Mathf.Clamp(transform.position.x, -boundary.x, boundary.x);
            float z = Mathf.Clamp(transform.position.z, -boundary.z, boundary.z);
            transform.position = new Vector3(x,transform.position.y,z);
            Vector3 endPos = transform.position + initialPos + initialPos.normalized * targetScale;
            child.position = Vector3.MoveTowards(child.position, endPos, Time.deltaTime * 2 * (Vector3.Distance(endPos,child.position) + 30));
            squadDisplay?.UpdateProfileScale(child.position.y / initialPos.y);
        }

        private void Save()
        {
            CameraData data = new();
            data.targetScale = targetScale;
            data.position = transform.position;
            if (objectPlacer == null)
            {
                DataManager.instance.Save("MapCamera", data);
            }
            else
            {
                DataManager.instance.Save(objectPlacer.GetSettlementName() + "Camera", data);
            }
        }
        private void Load()
        {
            CameraData data = new();
            if (objectPlacer == null)
            {
                data = (CameraData)DataManager.instance.Load("MapCamera");
            }
            else
            {
                data = (CameraData)DataManager.instance.Load(objectPlacer.GetSettlementName() + "Camera");
            }
            if (data == null) return;
            targetScale = data.targetScale;
            child.position = transform.position + initialPos + initialPos.normalized * targetScale;
            transform.position = data.position;
        }

        private Vector3 GetCameraMovement()
        {
            Vector2 vector2 = inputManager.input.Share.Move.ReadValue<Vector2>();
            Vector3 vector3 = new(vector2.x, 0, vector2.y);
            if (vector3 == Vector3.zero)
            {
                Vector3 mousePosition = Input.mousePosition;
                if (mousePosition.x < Screen.width / 16f ||
                    mousePosition.x > Screen.width * 15f / 16f ||
                    mousePosition.y < Screen.height / 16f||
                    mousePosition.y > Screen.height * 15f / 16f)
                {
                    vector3 = new Vector3(mousePosition.x - Screen.width / 2f, 0, mousePosition.y - Screen.height / 2f);
                    vector3 = vector3.normalized * 1.2f;
                }
            }//这是鼠标控制镜头
            return vector3;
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