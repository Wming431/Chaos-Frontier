using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections.Generic;

public class ButtonSetting : MonoBehaviour
{
    [SerializeField]
    private List<Button> buttonList = new List<Button>();
    [SerializeField]
    private ScriptsObject.IntEventSO event1;
    [SerializeField]
    private int id;

    private void OnEnable()
    {
        event1.OnEventRaised += EventRaised;
    }

    private void OnDisable()
    {
        event1.OnEventRaised -= EventRaised;
    }

    private void EventRaised(int id)
    {
        if (id == this.id)
        {
            GetComponent<Button>().interactable = false;
            foreach (Button button in buttonList)
            {
                button.interactable = true;
            }
        }
    }

    void Start()
    {
        Image image = GetComponent<Image>();
        image.alphaHitTestMinimumThreshold = 0.1f;
    }

}
