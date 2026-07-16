using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

public class StateSwitching : MonoBehaviour
{
    private SkeletonGraphic skeletonGraphic;
    void Start()
    {
        skeletonGraphic = GetComponent<SkeletonGraphic>();
    }

    public void PlayTransition(int from, int to)
    {
        string animName = $"{from}_{to}";
        string endName = $"{to}_default";
        skeletonGraphic.AnimationState.SetAnimation(0, animName, false);
        skeletonGraphic.AnimationState.AddAnimation(0, endName, false, 0);
    }
}
