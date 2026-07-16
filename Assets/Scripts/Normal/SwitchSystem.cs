using ScriptsObject;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

public class SwitchSystem : MonoBehaviour
{
    [SerializeField]
    private IntEventSO switchSystemEvent;

    private void OnEnable()
    {
        switchSystemEvent.OnEventRaised += SwitchingSystem;
    }
    private void OnDisable()
    {
        switchSystemEvent.OnEventRaised -= SwitchingSystem;
    }

    private void SwitchingSystem(int a)
    {
        transform.GetChild(a % 2)?.gameObject.SetActive(false);
        transform.GetChild(a - 1)?.gameObject.SetActive(true);
    }
}
