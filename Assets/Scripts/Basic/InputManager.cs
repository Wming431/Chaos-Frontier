using ScriptsObject;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class InputManager : MonoBehaviour
{
    public static InputManager instance;
    public Control input;
    [SerializeField]
    UnityEvent cutConstruct;
    [SerializeField]
    UnityEvent cutBattle;
    [SerializeField]
    UnityEvent cutMap;
    [SerializeField]
    UnityEvent interaction;
    [SerializeField]
    UnityEvent interactionCancel;
    [SerializeField]
    UnityEvent<int> scroll;
    [SerializeField]
    LayerMask floor;
    RaycastHit hit;
    Ray ray;
    Vector3 lastPosition;
    private void Awake()
    {
        input = new Control();
        lastPosition = Vector3.zero;
    }
    private void OnEnable()
    {
        Enable();
    }
    private void OnDisable()
    {
        Disable();
    }
    public Vector3 GetSelectMapPosition()
    {
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit, float.MaxValue, floor))
        {
            lastPosition = hit.point;
            lastPosition.y = 0;
        }
        else
        {
            lastPosition = Vector3.zero;
        }
        return lastPosition;
    }
    public Transform GetSelectTransform()
    {
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, float.MaxValue))
        {
            return hit.transform;
        }else
        {
            return null;
        }

    }
    protected void Enable()
    {
        input.Share.Enable(); 
        input.Share.Construct.started += CutConstruct;
        input.Share.Battle.started += CutBattle;
        input.Share.Map.started += CutMap;
        input.Share.Interaction.started += Interaction;
        input.Share.Interaction.canceled += InteractionCancel;
        input.Share.Scroll.started += Scroll;
    }

    protected void Disable()
    {
        input.Share.Disable();
        input.Share.Construct.started -= CutConstruct;
        input.Share.Battle.started -= CutBattle;
        input.Share.Map.started -= CutMap;
        input.Share.Interaction.started -= Interaction;
        input.Share.Interaction.canceled -= InteractionCancel;
        input.Share.Scroll.started -= Scroll;
    }

    private void Scroll(InputAction.CallbackContext obj)
    {
        scroll.Invoke((int)obj.ReadValue<float>());
    }

    private void InteractionCancel(InputAction.CallbackContext obj)
    {
        interactionCancel.Invoke();
    }

    private void Interaction(InputAction.CallbackContext obj)
    {
        interaction.Invoke();
    }

    private void CutBattle(InputAction.CallbackContext obj)
    {
        cutBattle.Invoke();
    }

    private void CutConstruct(InputAction.CallbackContext obj)
    {
        cutConstruct.Invoke();
    }

    private void CutMap(InputAction.CallbackContext obj)
    {
        cutMap.Invoke();
    }
}
