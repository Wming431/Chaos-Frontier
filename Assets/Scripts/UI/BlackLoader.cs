using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlackLoader : MonoBehaviour
{
    [SerializeField]
    Image image;
    [SerializeField]
    Image childImage;
    [SerializeField] private float animationDuration;
    [SerializeField]
    private AnimationCurve movementCurve =
        new(new Keyframe(0, 0), new Keyframe(1, 1));
    private Coroutine coroutine;
    [SerializeField]
    private ScriptsObject.IntEventSO sceneCut;

    void Start()
    {
        coroutine = StartCoroutine(BlackTo(true));
    }
    private void OnEnable()
    {
        sceneCut.OnEventRaised += SceneCut;
    }
    private void OnDisable()
    {
        sceneCut.OnEventRaised -= SceneCut;
    }

    private void SceneCut(int a)
    {
        image.enabled = true;
        childImage.enabled = true;
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
        bool b = false;
        if (a == 1)
        {
            b = true;
        }
        coroutine = StartCoroutine(BlackTo(b));
    }

    private IEnumerator BlackTo(bool a)
    {
        float elapsedTime = 0f;
        while (elapsedTime < animationDuration)
        {
            float t = movementCurve.Evaluate(elapsedTime / animationDuration);

            if (a)
            {
                t = 1 - t;
            }

            image.color = new Color(image.color.r, image.color.g, image.color.b, t);
            childImage.color = new Color(1, 1, 1, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        if (a)
        {
            image.color = Color.clear;
            childImage.color = Color.clear;
            image.enabled = false;
            childImage.enabled = false;
        }
        else
        {
            image.color = Color.black;
            childImage.color = Color.white;
        }
        coroutine = null;
    }
}
