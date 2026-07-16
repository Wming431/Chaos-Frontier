using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CommunicationPoint : MonoBehaviour
{
    [SerializeField]
    private GameObject interaction;
    [SerializeField]
    private ScriptsObject.VoidEventSO interactionEvent;
    [SerializeField]
    private Battle.BattleSystem battleSystem;
    private bool turn;

    private void OnEnable()
    {
        interactionEvent.OnEventRaised += TurnOnPoint;
    }
    private void OnDisable()
    {
        interactionEvent.OnEventRaised -= TurnOnPoint;
    }

    public void OnTriggerEnter(Collider coll)
    {
        if (coll.gameObject.tag == "Player")
        {
            interaction.SetActive(true);
            turn = true;
        }
    }
    public void OnTriggerExit(Collider coll)
    {
        if (coll.gameObject.tag == "Player")
        {
            interaction.SetActive(false);
            turn = false;
            battleSystem.InteractionCancel();
        }
    }

    private void TurnOnPoint()
    {
        if (turn)
        {
            battleSystem.Interaction();
        }
    }
}
