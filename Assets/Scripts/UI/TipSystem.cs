using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TipSystem : MonoBehaviour
{
    [SerializeField]
    private ScriptsObject.VoidEventSO tipEvent;
    private RectTransform rectTransform;
    private readonly float boundary1 = -200;
    private readonly float boundary2 = 100;
    private int action = 0;
    private float time = 0;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    private void OnEnable()
    {
        tipEvent.OnEventRaised += TipMovement;
    }

    private void OnDisable()
    {
        tipEvent.OnEventRaised -= TipMovement;
    }

    private void TipMovement()
    {
        rectTransform.anchoredPosition = new Vector2(boundary1, rectTransform.anchoredPosition.y);
        action = 1;
    }

    void Update()
    {
        if (action == 1)
        {
            rectTransform.anchoredPosition += new Vector2(5000 * Time.deltaTime , 0);
            if (rectTransform.anchoredPosition.x >= boundary2)
            {
                rectTransform.anchoredPosition = new Vector2(boundary2, rectTransform.anchoredPosition.y);
                action = 2;
            }
        }
        if (action == 2)
        {
            time += Time.deltaTime;
            if (time > 1.5f)
            {
                rectTransform.anchoredPosition -= new Vector2(5000 * Time.deltaTime, 0);
                if (rectTransform.anchoredPosition.x <= boundary1)
                {
                    rectTransform.anchoredPosition = new Vector2(boundary1, rectTransform.anchoredPosition.y);
                    action = 0;
                    time = 0;
                }
            }
        }
    }
}
