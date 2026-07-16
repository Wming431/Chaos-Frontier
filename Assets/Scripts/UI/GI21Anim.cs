using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GI21Anim : MonoBehaviour
{
    [SerializeField]
    private GameObject text;
    [SerializeField]
    private SkeletonGraphic skG;
    [SerializeField]
    private ScriptsObject.IntEventSO sceneCut;

    private void OnEnable()
    {
        sceneCut.OnEventRaised += SceneCut;
    }
    private void OnDisable()
    {
        sceneCut.OnEventRaised -= SceneCut;
    }
    private void Start()
    {
        skG.AnimationState.SetAnimation(0, "open", false);
        skG.AnimationState.AddAnimation(0, "default", false, 0);
        StartCoroutine(SetGameObjectActive(true));
    }

    private void SceneCut(int a)
    {
        if (a == 0)
        {
            skG.AnimationState.SetAnimation(0, "close", false);
            skG.AnimationState.AddAnimation(0, "default2", false, 0);
            text.SetActive(false);
        }
        if (a == 1)
        {
            skG.AnimationState.SetAnimation(0, "open", false);
            skG.AnimationState.AddAnimation(0, "default", false, 0);
            StartCoroutine(SetGameObjectActive(true));
        }
    }

    private IEnumerator SetGameObjectActive(bool a)
    {
        yield return new WaitForSeconds(0.6f);
        text.SetActive(a);
    }

    void Update()
    {
        
    }
}
