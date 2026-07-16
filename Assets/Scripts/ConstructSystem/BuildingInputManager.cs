using Battle;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace BuildingSystem
{
    public class BuildingInputManager : InputManager
    {
        public event Action OnClicked, OnExit;
        [SerializeField]
        PlacementSystem placementSystem;
        [SerializeField]
        private UnityEvent cancel;
        private void OnEnable()
        {
            Enable();
            input.Building.Enable();
            input.Building.Building.started += Building;
            input.Building.Construct.started += Construct;
            input.Building.Cancel.started += Cancel;
            input.Building.Removing.started += Removing;
        }
        private void OnDisable()
        {
            Disable();
            input.Building.Disable();
            input.Building.Building.started -= Building;
            input.Building.Construct.started -= Construct;
            input.Building.Cancel.started -= Cancel;
            input.Building.Removing.started -= Removing;
        }

        private void Cancel(InputAction.CallbackContext obj)
        {
            OnExit?.Invoke();
            cancel?.Invoke();
        }

        private void Construct(InputAction.CallbackContext obj)
        {
            if (placementSystem.buildingState == null)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit[] hits = Physics.RaycastAll(ray);
                foreach (RaycastHit hit in hits)
                {
                    if(hit.transform.tag == "Building")
                    {
                        hit.transform.gameObject.GetComponent<BuildingMovement>().Check();
                    }
                }
            }
            OnClicked?.Invoke();
        }

        private void Building(InputAction.CallbackContext obj)
        {
            placementSystem.StartPlacement((int)obj.ReadValue<float>());
        }
        private void Removing(InputAction.CallbackContext obj)
        {
            placementSystem.StartRemoving();
        }
        public bool IsPointerOverGameObject()
        {
            PointerEventData eventData = new(EventSystem.current)
            {
                pressPosition = Input.mousePosition,
                position = Input.mousePosition
            };
            List<RaycastResult> list = new();
            EventSystem.current.RaycastAll(eventData, list);
            return list.Count > 0;
        }
    }
}